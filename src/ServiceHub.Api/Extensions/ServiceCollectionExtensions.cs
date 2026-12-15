using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Extensions;
using ServiceHub.Domain.Entities;
using ServiceHub.Infrastructure.Authentication;
using ServiceHub.Infrastructure.Data;
using ServiceHub.Infrastructure.Extensions;
using ServiceHub.Infrastructure.Services;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace ServiceHub.Api.Extensions;

/// <summary>
/// Extension methods for configuring API services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all API services including authentication, CORS, Swagger, etc.
    /// </summary>
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Controllers
        services.AddControllers();
        
        // API Explorer and Swagger
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        
        // Application layer (MediatR, AutoMapper, Validators)
        services.AddApplicationServices();
        
        // Infrastructure layer (EF Core, Repositories, Auth)
        services.AddInfrastructureServices(configuration);
        
        // JWT Settings validation
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
        services.Configure<LockoutSettings>(configuration.GetSection("Lockout"));

        // Problem details for consistent error responses
        services.AddProblemDetails();

        // Email Settings - always register as singleton (needed by handlers), validate SMTP only in non-Development
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        var env = configuration.GetSection("ASPNETCORE_ENVIRONMENT").Value ?? "Development";
        services.AddSingleton(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<EmailSettings>>().Value;
            if (!string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase))
            {
                settings.Validate();
            }
            return settings;
        });

        // Email service - Mock in Development, SMTP in Production/Staging
        if (string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IEmailService, MockEmailService>();
        }
        else
        {
            services.AddScoped<IEmailService, EmailService>();
        }

        var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();
        if (string.IsNullOrWhiteSpace(jwtSettings?.SecretKey) || jwtSettings.SecretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "JWT SecretKey must be configured via JWT_SECRET_KEY environment variable and must be at least 32 characters long.");
        }

        // Validate DB_PASSWORD - the API connects as servicehub_app, not sa
        var dbPassword = configuration["DB_PASSWORD"] ?? configuration["ConnectionStrings:DefaultConnection"];
        if (string.IsNullOrWhiteSpace(dbPassword))
        {
            throw new InvalidOperationException(
                "DB_PASSWORD must be configured via environment variable for the servicehub_app database user.");
        }

        // Forwarded headers - trust only configured proxies (Nginx reverse proxy)
        // Configuration keys: ForwardedHeaders:KnownProxies, ForwardedHeaders:KnownNetworks
        // Environment variables: ForwardedHeaders__KnownProxies, ForwardedHeaders__KnownNetworks
        // Never trust the entire 172.16.0.0/12 private range; only specific proxy IPs/networks.
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.AllowedHosts = configuration.GetSection("AllowedHosts").Get<string[]>() ?? Array.Empty<string>();
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            // Always trust loopback for local development
            options.KnownIPNetworks.Add(new System.Net.IPNetwork(IPAddress.Parse("127.0.0.1"), 8));
            options.KnownIPNetworks.Add(new System.Net.IPNetwork(IPAddress.Parse("::1"), 128));
            options.KnownProxies.Add(IPAddress.Parse("127.0.0.1"));

            // Read additional trusted proxies from configuration
            var knownProxies = configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? Array.Empty<string>();
            var knownNetworks = configuration.GetSection("ForwardedHeaders:KnownNetworks").Get<string[]>() ?? Array.Empty<string>();

            foreach (var proxy in knownProxies)
            {
                if (IPAddress.TryParse(proxy, out var ip))
                {
                    options.KnownProxies.Add(ip);
                }
            }

            foreach (var network in knownNetworks)
            {
                if (System.Net.IPNetwork.TryParse(network, out var ipNetwork))
                {
                    options.KnownIPNetworks.Add(ipNetwork);
                }
            }
        });

        // JWT Authentication with SecurityStamp validation
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings?.Issuer,
                    ValidAudience = jwtSettings?.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.SecretKey ?? ""))
                };

                // Validate SecurityStamp on each authenticated request for token revocation
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var securityStampClaim = context.Principal?.FindFirst("securityStamp")?.Value;
                        var userIdClaim = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                        if (string.IsNullOrEmpty(securityStampClaim) || string.IsNullOrEmpty(userIdClaim))
                        {
                            context.Fail("Invalid token");
                            return;
                        }

                        // Use request-scoped service resolution for DbContext
                        var scopeFactory = context.HttpContext.RequestServices.GetRequiredService<IServiceScopeFactory>();
                        using var scope = scopeFactory.CreateScope();
                        var dbContext = scope.ServiceProvider.GetRequiredService<ServiceHubDbContext>();

                        if (!Guid.TryParse(userIdClaim, out var userId))
                        {
                            context.Fail("Invalid token");
                            return;
                        }

                        var user = await dbContext.Users
                            .FirstOrDefaultAsync(u => u.Id == userId, context.HttpContext.RequestAborted);

                        if (user == null || user.IsDeleted || !user.IsActive || user.SecurityStamp != securityStampClaim)
                        {
                            context.Fail("Invalid token");
                        }
                    }
                };
            });

        services.AddAuthorization();

        // Rate limiting for auth endpoints
        services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter("AuthRateLimit", config =>
            {
                config.PermitLimit = 5;
                config.Window = TimeSpan.FromMinutes(1);
                config.QueueLimit = 0;
            });
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });
        // Health checks
        services.AddHealthChecks();

        // SignalR for real-time notifications
        services.AddSignalR();
        
        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });
        
        return services;
    }
}