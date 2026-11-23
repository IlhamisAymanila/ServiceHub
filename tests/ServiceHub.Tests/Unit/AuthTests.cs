using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Auth.Commands;
using ServiceHub.Application.Features.Auth.Handlers;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Tests.Unit;

[TestFixture]
public class AuthTests
{
    private Mock<IAuthService> _mockAuthService;
    private IServiceProvider _serviceProvider;

    [SetUp]
    public void SetUp()
    {
        _mockAuthService = new Mock<IAuthService>();
        
        var services = new ServiceCollection();
        services.AddScoped(_ => _mockAuthService.Object);
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RegisterCommandHandler).Assembly));
        
        _serviceProvider = services.BuildServiceProvider();
    }

    [Test]
    public async Task RegisterCommandHandler_ValidCustomer_ReturnsAuthResponse()
    {
        // Arrange
        var command = new RegisterCommand(
            "test@example.com",
            "Password123!",
            "John",
            "Doe",
            "+1234567890",
            "Customer"
        );

        var expectedResponse = new AuthResponse(
            "test-token",
            3600,
            new CustomerDto(
                Guid.NewGuid(),
                "test@example.com",
                "John",
                "Doe",
                "+1234567890",
                null,
                null,
                null
            )
        );

        _mockAuthService
            .Setup(x => x.RegisterAsync(It.IsAny<RegisterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var handler = _serviceProvider.GetRequiredService<IRequestHandler<RegisterCommand, AuthResponse>>();
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.AccessToken, Is.EqualTo("test-token"));
        Assert.That(result.User.Role, Is.EqualTo("Customer"));
    }

    [Test]
    public async Task RegisterCommandHandler_ValidProvider_ReturnsAuthResponse()
    {
        // Arrange
        var command = new RegisterCommand(
            "provider@example.com",
            "Password123!",
            "Jane",
            "Smith",
            "+1234567890",
            "Provider",
            "Jane's Salon",
            "Best salon in town",
            "123 Main St",
            "New York",
            "10001",
            "+1987654321",
            "https://janessalon.com"
        );

        var expectedResponse = new AuthResponse(
            "test-token",
            3600,
            new ProviderDto(
                Guid.NewGuid(),
                "provider@example.com",
                "Jane",
                "Smith",
                "+1234567890",
                "Jane's Salon",
                "Best salon in town",
                "123 Main St",
                "New York",
                "10001",
                "+1987654321",
                "https://janessalon.com",
                false,
                0,
                0
            )
        );

        _mockAuthService
            .Setup(x => x.RegisterAsync(It.IsAny<RegisterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var handler = _serviceProvider.GetRequiredService<IRequestHandler<RegisterCommand, AuthResponse>>();
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.AccessToken, Is.EqualTo("test-token"));
        Assert.That(result.User.Role, Is.EqualTo("Provider"));
    }

    [Test]
    public async Task LoginCommandHandler_ValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var command = new LoginCommand("test@example.com", "Password123!");

        var expectedResponse = new AuthResponse(
            "test-token",
            3600,
            new CustomerDto(
                Guid.NewGuid(),
                "test@example.com",
                "John",
                "Doe",
                "+1234567890",
                null,
                null,
                null
            )
        );

        _mockAuthService
            .Setup(x => x.LoginAsync(It.IsAny<LoginRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var handler = _serviceProvider.GetRequiredService<IRequestHandler<LoginCommand, AuthResponse>>();
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.AccessToken, Is.EqualTo("test-token"));
    }
}