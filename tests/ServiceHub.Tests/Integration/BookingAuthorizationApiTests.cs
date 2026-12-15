using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Tests.Integration;

[TestFixture]
public class BookingAuthorizationApiTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public BookingAuthorizationApiTests()
    {
        Environment.SetEnvironmentVariable("JwtSettings__SecretKey", "this-is-a-test-secret-key-that-is-at-least-32-chars-long");
        Environment.SetEnvironmentVariable("JwtSettings__Issuer", "ServiceHub");
        Environment.SetEnvironmentVariable("JwtSettings__Audience", "ServiceHub");
        Environment.SetEnvironmentVariable("JwtSettings__ExpiryMinutes", "60");
        Environment.SetEnvironmentVariable("DB_PASSWORD", "test-password");
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    private static async Task Delay() => await Task.Delay(250);

    private static async Task<string> RegisterAndLoginAsync(HttpClient client, string email, string password, string role)
    {
        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            password,
            firstName = "Test",
            lastName = "User",
            role
        });
        Assert.That(registerResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created),
            $"Register failed for {email}: {registerResponse.StatusCode}");
        await Delay();

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"Login failed for {email}: {loginResponse.StatusCode}");
        await Delay();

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

    private static async Task<Guid> CreateServiceAsync(HttpClient client, string token, string name = "Integration Test Service")
    {
        SetAuthHeader(client, token);
        var response = await client.PostAsJsonAsync("/api/services", new
        {
            name,
            description = "A test service for integration testing",
            category = "General",
            price = 99.99m,
            durationMinutes = 60
        });
        if (response.StatusCode != HttpStatusCode.Created)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Create service error body: {errorBody}");
        }
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created),
            $"Create service failed: {response.StatusCode}");
        await Delay();

        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return body.RootElement.GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateBookingAsync(HttpClient client, string token, Guid serviceId)
    {
        SetAuthHeader(client, token);
        var response = await client.PostAsJsonAsync("/api/bookings", new
        {
            serviceId,
            bookingDate = DateTime.UtcNow.AddDays(7).Date,
            startTime = new TimeSpan(10, 0, 0),
            customerNotes = "Integration test booking"
        });
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created),
            $"Create booking failed: {response.StatusCode}");
        await Delay();

        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return body.RootElement.GetProperty("id").GetGuid();
    }

    [Test]
    public async Task CrossProvider_ConfirmBooking_Returns403()
    {
        var customerToken = await RegisterAndLoginAsync(_client, "custA@example.com", "SecurePassword123!", "Customer");
        var providerBToken = await RegisterAndLoginAsync(_client, "provB@example.com", "SecurePassword123!", "Provider");

        var serviceId = await CreateServiceAsync(_client, providerBToken, "Provider B Service");
        var bookingId = await CreateBookingAsync(_client, customerToken, serviceId);

        var providerCToken = await RegisterAndLoginAsync(_client, "provC@example.com", "SecurePassword123!", "Provider");

        SetAuthHeader(_client, providerCToken);
        var confirmResponse = await _client.PutAsync($"/api/bookings/{bookingId}/confirm", null);
        Assert.That(confirmResponse.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden),
            $"Expected 403 Forbidden for cross-provider confirm but got {confirmResponse.StatusCode}");
    }

    [Test]
    public async Task WrongRole_CustomerConfirmBooking_Returns403()
    {
        var customerToken = await RegisterAndLoginAsync(_client, "custB@example.com", "SecurePassword123!", "Customer");
        var providerBToken = await RegisterAndLoginAsync(_client, "provD@example.com", "SecurePassword123!", "Provider");

        var serviceId = await CreateServiceAsync(_client, providerBToken, "Provider D Service");
        var bookingId = await CreateBookingAsync(_client, customerToken, serviceId);

        SetAuthHeader(_client, customerToken);
        var confirmResponse = await _client.PutAsync($"/api/bookings/{bookingId}/confirm", null);
        Assert.That(confirmResponse.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden),
            $"Expected 403 Forbidden for customer confirm but got {confirmResponse.StatusCode}");
    }

    [Test]
    public async Task Customer_CancelOwnBooking_Returns200()
    {
        var customerToken = await RegisterAndLoginAsync(_client, "custC@example.com", "SecurePassword123!", "Customer");
        var providerBToken = await RegisterAndLoginAsync(_client, "provE@example.com", "SecurePassword123!", "Provider");

        var serviceId = await CreateServiceAsync(_client, providerBToken, "Provider E Service");
        var bookingId = await CreateBookingAsync(_client, customerToken, serviceId);

        SetAuthHeader(_client, customerToken);
        var cancelResponse = await _client.PutAsJsonAsync($"/api/bookings/{bookingId}/cancel", new { id = bookingId });
        Assert.That(cancelResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"Expected 200 OK for customer cancel but got {cancelResponse.StatusCode}");
    }

    [Test]
    public async Task CrossUser_CancelBooking_Returns403()
    {
        var customerAToken = await RegisterAndLoginAsync(_client, "custD@example.com", "SecurePassword123!", "Customer");
        var providerBToken = await RegisterAndLoginAsync(_client, "provF@example.com", "SecurePassword123!", "Provider");

        var serviceId = await CreateServiceAsync(_client, providerBToken, "Provider F Service");
        var bookingId = await CreateBookingAsync(_client, customerAToken, serviceId);

        var customerDToken = await RegisterAndLoginAsync(_client, "custE@example.com", "SecurePassword123!", "Customer");

        SetAuthHeader(_client, customerDToken);
        var cancelResponse = await _client.PutAsJsonAsync($"/api/bookings/{bookingId}/cancel", new { id = bookingId });
        Assert.That(cancelResponse.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden),
            $"Expected 403 Forbidden for cross-user cancel but got {cancelResponse.StatusCode}");
    }

    [Test]
    public async Task CrossProvider_CancelBooking_Returns403()
    {
        var customerAToken = await RegisterAndLoginAsync(_client, "custF@example.com", "SecurePassword123!", "Customer");
        var providerBToken = await RegisterAndLoginAsync(_client, "provG@example.com", "SecurePassword123!", "Provider");

        var serviceId = await CreateServiceAsync(_client, providerBToken, "Provider G Service");
        var bookingId = await CreateBookingAsync(_client, customerAToken, serviceId);

        var providerHToken = await RegisterAndLoginAsync(_client, "provH@example.com", "SecurePassword123!", "Provider");

        SetAuthHeader(_client, providerHToken);
        var cancelResponse = await _client.PutAsJsonAsync($"/api/bookings/{bookingId}/cancel", new { id = bookingId });
        Assert.That(cancelResponse.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden),
            $"Expected 403 Forbidden for cross-provider cancel but got {cancelResponse.StatusCode}");
    }
}