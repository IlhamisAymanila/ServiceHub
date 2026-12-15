using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Tests.Integration;

[TestFixture]
public class AuthLifecycleApiTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AuthLifecycleApiTests()
    {
        Environment.SetEnvironmentVariable("JwtSettings__SecretKey", "this-is-a-test-secret-key-that-is-at-least-32-chars-long");
        Environment.SetEnvironmentVariable("JwtSettings__Issuer", "ServiceHub");
        Environment.SetEnvironmentVariable("JwtSettings__Audience", "ServiceHub");
        Environment.SetEnvironmentVariable("JwtSettings__ExpiryMinutes", "60");
        Environment.SetEnvironmentVariable("DB_PASSWORD", "test-password");
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    private static async Task<string> RegisterAndLoginAsync(HttpClient client, string email, string password, string role)
    {
        // Register
        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            password,
            firstName = "Test",
            lastName = "User",
            role
        });
        Assert.That(registerResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created),
            $"Register failed: {registerResponse.StatusCode}");

        // Login
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"Login failed: {loginResponse.StatusCode}");

        var loginBody = JsonDocument.Parse(await loginResponse.Content.ReadAsStringAsync());
        return loginBody.RootElement.GetProperty("accessToken").GetString()!;
    }

    private static void SetAuthHeader(HttpClient client, string? token)
    {
        if (token == null)
            client.DefaultRequestHeaders.Authorization = null;
        else
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    [Test]
    public async Task Register_Login_GetCurrentUser_Success()
    {
        var token = await RegisterAndLoginAsync(_client, "lifecycle@example.com", "SecurePassword123!", "Customer");

        SetAuthHeader(_client, token);
        var meResponse = await _client.GetAsync("/api/auth/me");
        Assert.That(meResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"Expected 200 OK but got {meResponse.StatusCode}");

        var meBody = JsonDocument.Parse(await meResponse.Content.ReadAsStringAsync());
        Assert.That(meBody.RootElement.GetProperty("email").GetString(), Is.EqualTo("lifecycle@example.com"));
        Assert.That(meBody.RootElement.GetProperty("role").GetString(), Is.EqualTo("Customer"));
    }

    [Test]
    public async Task ChangePassword_InvalidatesOldJwt()
    {
        var token = await RegisterAndLoginAsync(_client, "changepw@example.com", "OldPassword123!", "Customer");

        SetAuthHeader(_client, token);
        var changeResponse = await _client.PostAsJsonAsync("/api/auth/change-password", new
        {
            currentPassword = "OldPassword123!",
            newPassword = "NewPassword123!"
        });
        Assert.That(changeResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"Expected 200 OK but got {changeResponse.StatusCode}");

        // Old JWT should now be rejected (SecurityStamp rotated on password change)
        var meResponse = await _client.GetAsync("/api/auth/me");
        Assert.That(meResponse.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized),
            $"Expected 401 Unauthorized after password change but got {meResponse.StatusCode}");
    }

    [Test]
    public async Task Logout_InvalidatesJwt()
    {
        var token = await RegisterAndLoginAsync(_client, "logout@example.com", "SecurePassword123!", "Customer");

        SetAuthHeader(_client, token);
        var logoutResponse = await _client.PostAsync("/api/auth/logout", null);
        Assert.That(logoutResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"Expected 200 OK but got {logoutResponse.StatusCode}");

        // JWT should now be rejected (SecurityStamp rotated on logout)
        var meResponse = await _client.GetAsync("/api/auth/me");
        Assert.That(meResponse.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized),
            $"Expected 401 Unauthorized after logout but got {meResponse.StatusCode}");
    }

    [Test]
    public async Task DeactivateAccount_InvalidatesJwtAndRejectsFutureRequests()
    {
        var token = await RegisterAndLoginAsync(_client, "deactivate@example.com", "SecurePassword123!", "Customer");

        SetAuthHeader(_client, token);
        var deactivateResponse = await _client.PostAsJsonAsync("/api/auth/deactivate", new
        {
            password = "SecurePassword123!"
        });
        Assert.That(deactivateResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"Expected 200 OK but got {deactivateResponse.StatusCode}");

        // JWT should now be rejected (IsActive = false)
        var meResponse = await _client.GetAsync("/api/auth/me");
        Assert.That(meResponse.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized),
            $"Expected 401 Unauthorized after deactivation but got {meResponse.StatusCode}");
    }

    [Test]
    public async Task GetCurrentUser_WithoutToken_ReturnsUnauthorized()
    {
        SetAuthHeader(_client, null);
        var response = await _client.GetAsync("/api/auth/me");
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized),
            $"Expected 401 Unauthorized without token but got {response.StatusCode}");
    }
}