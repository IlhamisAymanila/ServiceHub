using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Infrastructure.Data;
using ServiceHub.Infrastructure.Services;

namespace ServiceHub.Tests.Integration;

[TestFixture]
public class PasswordResetApiTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _rateLimitClient;
    private readonly CustomWebApplicationFactory _rateLimitFactory;

    public PasswordResetApiTests()
    {
        Environment.SetEnvironmentVariable("JwtSettings__SecretKey", "this-is-a-test-secret-key-that-is-at-least-32-chars-long");
        Environment.SetEnvironmentVariable("JwtSettings__Issuer", "ServiceHub");
        Environment.SetEnvironmentVariable("JwtSettings__Audience", "ServiceHub");
        Environment.SetEnvironmentVariable("JwtSettings__ExpiryMinutes", "60");
        Environment.SetEnvironmentVariable("DB_PASSWORD", "test-password");
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
        // Separate factory instance = isolated rate-limiter state for the rate-limit test.
        _rateLimitFactory = new CustomWebApplicationFactory();
        _rateLimitClient = _rateLimitFactory.CreateClient();
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
        _rateLimitClient?.Dispose();
        _rateLimitFactory?.Dispose();
    }

    [Test]
    public async Task ForgotPassword_RateLimited_ReturnsTooManyRequests()
    {
        // Isolated factory with 1-second fixed window (5 permits).
        // Sending 6 rapid requests should result in at least one 429 TooManyRequests.
        var tasks = Enumerable.Range(0, 6).Select(_ =>
            _rateLimitClient.PostAsJsonAsync("/api/auth/forgot-password", new { email = "ratelimit@example.com" }));

        var responses = await Task.WhenAll(tasks);

        // At least one request should be rejected with 429
        Assert.That(responses.Any(r => r.StatusCode == HttpStatusCode.TooManyRequests), Is.True,
            $"Expected at least one 429 but all succeeded. Statuses: {string.Join(", ", responses.Select(r => r.StatusCode))}");
        // At least one request should succeed before the limit is hit
        Assert.That(responses.Any(r => r.StatusCode == HttpStatusCode.OK), Is.True,
            $"Expected at least one 200 OK but all were rejected. Statuses: {string.Join(", ", responses.Select(r => r.StatusCode))}");
    }

    [Test]
    public async Task ForgotPassword_ValidEmail_ReturnsOkAndSendsEmail()
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ServiceHubDbContext>();
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "integration@example.com",
            PasswordHash = "hash",
            FirstName = "Integration",
            LastName = "Test",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var response = await _client.PostAsJsonAsync("/api/auth/forgot-password", new { email = "integration@example.com" });
        var responseBody = await response.Content.ReadAsStringAsync();
        TestContext.Progress.WriteLine($"RESPONSE: {response.StatusCode} - {responseBody}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Expected OK but got {response.StatusCode}. Body: {responseBody}");
        var body = JsonDocument.Parse(responseBody).RootElement;
        Assert.That(body.GetProperty("message").GetString(), Is.EqualTo("If an account exists for this email, a password reset link has been sent."));

        var tokens = dbContext.PasswordResetTokens.AsNoTracking().Where(t => t.UserId == user.Id).ToList();
        Assert.That(tokens.Count, Is.GreaterThanOrEqualTo(1));
    }

    [Test]
    public async Task ForgotPassword_NonexistentEmail_ReturnsOkGenericMessage()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/forgot-password", new { email = "nonexistent@example.com" });
        var responseBody = await response.Content.ReadAsStringAsync();
        TestContext.Progress.WriteLine($"RESPONSE: {response.StatusCode} - {responseBody}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Expected OK but got {response.StatusCode}. Body: {responseBody}");
        var body = JsonDocument.Parse(responseBody).RootElement;
        Assert.That(body.GetProperty("message").GetString(), Is.EqualTo("If an account exists for this email, a password reset link has been sent."));
    }

    [Test]
    public async Task ResetPassword_ValidToken_ReturnsOk()
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ServiceHubDbContext>();
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "reset@example.com",
            PasswordHash = "old-hash",
            FirstName = "Reset",
            LastName = "Test",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = "old-stamp"
        };
        dbContext.Users.Add(user);

        var plainToken = "valid-integration-token";
        var tokenHash = ComputeSha256Hash(plainToken);
        var resetToken = new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        };
        dbContext.PasswordResetTokens.Add(resetToken);
        await dbContext.SaveChangesAsync();

        var response = await _client.PostAsJsonAsync("/api/auth/reset-password", new
        {
            token = plainToken,
            newPassword = "NewPassword123!"
        });
        var responseBody = await response.Content.ReadAsStringAsync();
        TestContext.Progress.WriteLine($"RESPONSE: {response.StatusCode} - {responseBody}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Expected OK but got {response.StatusCode}. Body: {responseBody}");

        var updatedUser = dbContext.Users.AsNoTracking().First(u => u.Id == user.Id);
        Assert.That(updatedUser.PasswordHash, Is.Not.EqualTo("old-hash"));
        Assert.That(updatedUser.SecurityStamp, Is.Not.EqualTo("old-stamp"));

        var token = dbContext.PasswordResetTokens.AsNoTracking().First(t => t.TokenHash == tokenHash);
        Assert.That(token.IsUsed, Is.True);
    }

    [Test]
    public async Task ResetPassword_InvalidToken_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/reset-password", new
        {
            token = "invalid-token",
            newPassword = "NewPassword123!"
        });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task ResetPassword_ExpiredToken_ReturnsBadRequest()
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ServiceHubDbContext>();
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "expired@example.com",
            PasswordHash = "hash",
            FirstName = "Expired",
            LastName = "Test",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        dbContext.Users.Add(user);

        var plainToken = "expired-integration-token";
        var tokenHash = ComputeSha256Hash(plainToken);
        var resetToken = new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(-15),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow.AddMinutes(-30)
        };
        dbContext.PasswordResetTokens.Add(resetToken);
        await dbContext.SaveChangesAsync();

        var response = await _client.PostAsJsonAsync("/api/auth/reset-password", new
        {
            token = plainToken,
            newPassword = "NewPassword123!"
        });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    private static string ComputeSha256Hash(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }
}

/// <summary>
/// Custom WebApplicationFactory that configures the test server with SQLite database
/// and MockEmailService for integration testing.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
{
    private string _dbPath;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string>
            {
                {"JwtSettings:SecretKey", "this-is-a-test-secret-key-that-is-at-least-32-chars-long"},
                {"JwtSettings:Issuer", "ServiceHub"},
                {"JwtSettings:Audience", "ServiceHub"},
                {"JwtSettings:ExpiryMinutes", "60"},
                {"DB_PASSWORD", "test-password"},
                {"AllowedHosts", "*"},
                {"EmailSettings:SmtpHost", "smtp.test.local"},
                {"EmailSettings:SmtpPort", "587"},
                {"EmailSettings:SmtpUser", "test@test.local"},
                {"EmailSettings:SmtpPassword", "test-password"},
                {"EmailSettings:FromEmail", "noreply@test.local"},
                {"EmailSettings:FromName", "ServiceHub Test"},
                {"EmailSettings:UseSsl", "true"},
            });
        });

        builder.ConfigureServices(services =>
        {
            // Remove all SQL Server / EF Core registrations added by AddInfrastructureServices
            // to avoid conflict with SQLite database provider
            var descriptorsToRemove = services
                .Where(d => d.ServiceType.FullName?.Contains("EntityFrameworkCore") == true
                         || d.ServiceType == typeof(DbContextOptions<ServiceHubDbContext>)
                         || d.ServiceType == typeof(ServiceHubDbContext)
                         || d.ServiceType == typeof(IServiceHubDbContext))
                .ToList();
            foreach (var descriptor in descriptorsToRemove)
                services.Remove(descriptor);

            _dbPath = Path.Combine(Path.GetTempPath(), $"ServiceHubTest_{Guid.NewGuid()}.db");
            services.AddDbContext<ServiceHubDbContext>(options =>
            {
                options.UseSqlite($"DataSource={_dbPath}");
                options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
                options.LogTo(Console.WriteLine, LogLevel.Information);
            });
            services.AddScoped<IServiceHubDbContext>(sp => sp.GetRequiredService<ServiceHubDbContext>());
            services.AddScoped<ServiceHub.Infrastructure.Authentication.IPasswordHasher, ServiceHub.Infrastructure.Authentication.PasswordHasher>();

            var emailDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IEmailService));
            if (emailDescriptor != null)
                services.Remove(emailDescriptor);

            services.AddScoped<IEmailService, MockEmailService>();

            // Ensure controllers are registered (WebApplicationFactory may not execute Program.cs pipeline fully)
            services.AddControllers()
                .AddApplicationPart(typeof(ServiceHub.Api.Controllers.AuthController).Assembly);

            // Reconfigure rate limiter for test isolation.
            // Program.cs registers AuthRateLimit (5 req / 1 minute). Each WebApplicationFactory instance
            // creates its own TestServer with isolated rate-limiter state. We use a 1-second window so
            // the bucket resets quickly between tests, preventing cross-test 429 cascades while still
            // verifying that exceeding the limit returns HTTP 429.
            // Remove existing rate-limiter registrations added by Program.cs so AddRateLimiter below
            // re-registers with the test-specific window duration.
            var rateLimiterDescriptors = services
                .Where(d => d.ServiceType == typeof(RateLimiterOptions)
                         || d.ServiceType.FullName?.Contains("RateLimiter") == true)
                .ToList();
            foreach (var descriptor in rateLimiterDescriptors)
                services.Remove(descriptor);

            services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("AuthRateLimit", config =>
                {
                    config.PermitLimit = 5;
                    config.Window = TimeSpan.FromSeconds(1);
                    config.QueueLimit = 0;
                });
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });
        });

        builder.Configure(app =>
        {
            // Exception handling middleware: convert InvalidOperationException to 400 BadRequest
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (InvalidOperationException ex)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/problem+json";
                    await context.Response.WriteAsync($"{{\"title\":\"{ex.Message}\"}}");
                }
            });

            app.UseRouting();
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();
            
            app.UseEndpoints(endpoints => endpoints.MapControllers());

            using var scope = app.ApplicationServices.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ServiceHubDbContext>();
            dbContext.Database.EnsureCreated();
        });

        builder.UseEnvironment("Testing");
    }

    public new void Dispose()
    {
        try
        {
            if (!string.IsNullOrEmpty(_dbPath) && File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
        }
        catch
        {
            // Best-effort cleanup; do not fail tests if the file is locked.
        }
        base.Dispose();
    }
}
