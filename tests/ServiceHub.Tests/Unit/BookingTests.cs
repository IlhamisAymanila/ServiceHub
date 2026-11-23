using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Bookings.Commands;
using ServiceHub.Application.Features.Bookings.Handlers;
using ServiceHub.Application.Features.Bookings.Validators;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Tests.Unit;

[TestFixture]
public class BookingTests
{
    private Mock<IBookingService> _mockBookingService;
    private Mock<ICurrentUserService> _mockCurrentUserService;
    private IServiceProvider _serviceProvider;

    [SetUp]
    public void SetUp()
    {
        _mockBookingService = new Mock<IBookingService>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();

        var customerId = Guid.NewGuid();
        _mockCurrentUserService.Setup(x => x.UserId).Returns(customerId);
        _mockCurrentUserService.Setup(x => x.Role).Returns("Customer");

        var services = new ServiceCollection();
        services.AddScoped(_ => _mockBookingService.Object);
        services.AddScoped(_ => _mockCurrentUserService.Object);
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateBookingCommandHandler).Assembly));
        
        _serviceProvider = services.BuildServiceProvider();
    }

    [Test]
    public async Task CreateBookingCommandHandler_ValidData_ReturnsBookingDto()
    {
        // Arrange
        var command = new CreateBookingCommand(
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            new TimeSpan(10, 0, 0),
            "Please be on time"
        );

        var customerId = Guid.NewGuid();
        var expectedBooking = new BookingDto(
            Guid.NewGuid(),
            customerId,
            "John Doe",
            Guid.NewGuid(),
            "Test Salon",
            Guid.NewGuid(),
            "Haircut",
            DateTime.UtcNow.AddDays(1),
            new TimeSpan(10, 0, 0),
            new TimeSpan(10, 30, 0),
            "Pending",
            50.00m,
            "Please be on time",
            null,
            DateTime.UtcNow,
            DateTime.UtcNow
        );

        _mockCurrentUserService.Setup(x => x.UserId).Returns(customerId);
        _mockBookingService
            .Setup(x => x.CreateAsync(It.IsAny<CreateBookingRequest>(), customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedBooking);

        // Act
        var handler = new CreateBookingCommandHandler(
            _mockBookingService.Object,
            _mockCurrentUserService.Object
        );
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Status, Is.EqualTo("Pending"));
        Assert.That(result.TotalPrice, Is.EqualTo(50.00m));
    }

    [Test]
    public async Task CancelBookingCommandHandler_ValidData_ReturnsCancelledBooking()
    {
        // Arrange
        var bookingId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var command = new CancelBookingCommand(bookingId, "Changed my mind");

        var expectedBooking = new BookingDto(
            bookingId,
            userId,
            "John Doe",
            Guid.NewGuid(),
            "Test Salon",
            Guid.NewGuid(),
            "Haircut",
            DateTime.UtcNow.AddDays(1),
            new TimeSpan(10, 0, 0),
            new TimeSpan(10, 30, 0),
            "Cancelled",
            50.00m,
            null,
            null,
            DateTime.UtcNow,
            DateTime.UtcNow
        );

        _mockCurrentUserService.Setup(x => x.UserId).Returns(userId);
        _mockBookingService
            .Setup(x => x.CancelAsync(bookingId, userId, "Changed my mind", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedBooking);

        // Act
        var handler = new CancelBookingCommandHandler(
            _mockBookingService.Object,
            _mockCurrentUserService.Object
        );
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Status, Is.EqualTo("Cancelled"));
    }

    [Test]
    public void CreateBookingCommandValidator_ValidData_PassesValidation()
    {
        // Arrange
        var validator = new CreateBookingCommandValidator();
        var command = new CreateBookingCommand(
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            new TimeSpan(10, 0, 0),
            "Please be on time"
        );

        // Act
        var result = validator.Validate(command);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void CreateBookingCommandValidator_PastDate_FailsValidation()
    {
        // Arrange
        var validator = new CreateBookingCommandValidator();
        var command = new CreateBookingCommand(
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(-1), // Past date
            new TimeSpan(10, 0, 0),
            "Please be on time"
        );

        // Act
        var result = validator.Validate(command);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors.Any(e => e.PropertyName == "BookingDate"), Is.True);
    }
}