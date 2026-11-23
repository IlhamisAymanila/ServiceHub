using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Services.Commands;
using ServiceHub.Application.Features.Services.Handlers;
using ServiceHub.Application.Features.Services.Validators;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Tests.Unit;

[TestFixture]
public class ServiceTests
{
    private Mock<IServiceService> _mockServiceService;
    private Mock<ICurrentUserService> _mockCurrentUserService;
    private IServiceProvider _serviceProvider;

    [SetUp]
    public void SetUp()
    {
        _mockServiceService = new Mock<IServiceService>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();

        var providerId = Guid.NewGuid();
        _mockCurrentUserService.Setup(x => x.UserId).Returns(providerId);
        _mockCurrentUserService.Setup(x => x.Role).Returns("Provider");

        var services = new ServiceCollection();
        services.AddScoped(_ => _mockServiceService.Object);
        services.AddScoped(_ => _mockCurrentUserService.Object);
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateServiceCommandHandler).Assembly));
        
        _serviceProvider = services.BuildServiceProvider();
    }

    [Test]
    public async Task CreateServiceCommandHandler_ValidData_ReturnsServiceDto()
    {
        // Arrange
        var command = new CreateServiceCommand(
            "Haircut",
            "Professional haircut service",
            "Hair & Beauty",
            50.00m,
            30,
            null
        );

        var providerId = Guid.NewGuid();
        var expectedService = new ServiceDto(
            Guid.NewGuid(),
            "Haircut",
            "Professional haircut service",
            "Hair & Beauty",
            50.00m,
            30,
            true,
            null,
            providerId,
            "Test Salon",
            DateTime.UtcNow
        );

        _mockCurrentUserService.Setup(x => x.UserId).Returns(providerId);
        _mockServiceService
            .Setup(x => x.CreateAsync(It.IsAny<CreateServiceRequest>(), providerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedService);

        // Act
        var handler = new CreateServiceCommandHandler(
            _mockServiceService.Object,
            _mockCurrentUserService.Object
        );
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Haircut"));
        Assert.That(result.Price, Is.EqualTo(50.00m));
    }

    [Test]
    public async Task UpdateServiceCommandHandler_ValidData_ReturnsUpdatedServiceDto()
    {
        // Arrange
        var serviceId = Guid.NewGuid();
        var providerId = Guid.NewGuid();

        var command = new UpdateServiceCommand(
            serviceId,
            "Haircut & Styling",
            "Professional haircut and styling service",
            "Hair & Beauty",
            60.00m,
            45,
            true,
            null
        );

        var expectedService = new ServiceDto(
            serviceId,
            "Haircut & Styling",
            "Professional haircut and styling service",
            "Hair & Beauty",
            60.00m,
            45,
            true,
            null,
            providerId,
            "Test Salon",
            DateTime.UtcNow
        );

        _mockCurrentUserService.Setup(x => x.UserId).Returns(providerId);
        _mockServiceService
            .Setup(x => x.UpdateAsync(It.IsAny<UpdateServiceRequest>(), providerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedService);

        // Act
        var handler = new UpdateServiceCommandHandler(
            _mockServiceService.Object,
            _mockCurrentUserService.Object
        );
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Haircut & Styling"));
        Assert.That(result.Price, Is.EqualTo(60.00m));
    }

    [Test]
    public void CreateServiceCommandValidator_ValidData_PassesValidation()
    {
        // Arrange
        var validator = new CreateServiceCommandValidator();
        var command = new CreateServiceCommand(
            "Haircut",
            "Professional haircut service",
            "Hair & Beauty",
            50.00m,
            30,
            null
        );

        // Act
        var result = validator.Validate(command);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void CreateServiceCommandValidator_InvalidPrice_FailsValidation()
    {
        // Arrange
        var validator = new CreateServiceCommandValidator();
        var command = new CreateServiceCommand(
            "Haircut",
            "Professional haircut service",
            "Hair & Beauty",
            -10.00m, // Invalid price
            30,
            null
        );

        // Act
        var result = validator.Validate(command);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors.Any(e => e.PropertyName == "Price"), Is.True);
    }
}