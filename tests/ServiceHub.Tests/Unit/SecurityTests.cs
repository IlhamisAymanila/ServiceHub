using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Auth.Commands;
using ServiceHub.Application.Features.Auth.Handlers;

namespace ServiceHub.Tests.Unit;

[TestFixture]
public class SecurityTests
{
    private Mock<IAuthService> _mockAuthService;
    private Mock<ICurrentUserService> _mockCurrentUserService;
    private IServiceProvider _serviceProvider;

    [SetUp]
    public void SetUp()
    {
        _mockAuthService = new Mock<IAuthService>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();

        var userId = Guid.NewGuid();
        _mockCurrentUserService.Setup(x => x.UserId).Returns(userId);
        _mockCurrentUserService.Setup(x => x.IsAuthenticated).Returns(true);

        var services = new ServiceCollection();
        services.AddScoped(_ => _mockAuthService.Object);
        services.AddScoped(_ => _mockCurrentUserService.Object);
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ChangePasswordCommandHandler).Assembly));

        _serviceProvider = services.BuildServiceProvider();
    }

    #region ChangePasswordCommandHandler Tests

    [Test]
    public async Task ChangePasswordCommandHandler_ValidPassword_CallsAuthService()
    {
        var command = new ChangePasswordCommand("currentPassword123", "newPassword123");

        _mockAuthService
            .Setup(x => x.ChangePasswordAsync(
                It.IsAny<Guid>(),
                "currentPassword123",
                "newPassword123",
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ChangePasswordCommand>>();
        await handler.Handle(command, CancellationToken.None);

        _mockAuthService.Verify(
            x => x.ChangePasswordAsync(
                It.Is<Guid>(id => id != Guid.Empty),
                "currentPassword123",
                "newPassword123",
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ChangePasswordCommandHandler_WrongCurrentPassword_ThrowsUnauthorizedAccessException()
    {
        var command = new ChangePasswordCommand("wrongPassword", "newPassword123");

        _mockAuthService
            .Setup(x => x.ChangePasswordAsync(
                It.IsAny<Guid>(),
                "wrongPassword",
                "newPassword123",
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Current password is incorrect."));

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ChangePasswordCommand>>();
        var ex = Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("Current password is incorrect."));
    }

    [Test]
    public async Task ChangePasswordCommandHandler_DeactivatedUser_ThrowsInvalidOperationException()
    {
        var command = new ChangePasswordCommand("currentPassword123", "newPassword123");

        _mockAuthService
            .Setup(x => x.ChangePasswordAsync(
                It.IsAny<Guid>(),
                "currentPassword123",
                "newPassword123",
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("User account is deactivated."));

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ChangePasswordCommand>>();
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("User account is deactivated."));
    }

    [Test]
    public async Task ChangePasswordCommandHandler_NotAuthenticated_ThrowsUnauthorizedAccessException()
    {
        _mockCurrentUserService.Setup(x => x.UserId).Returns((Guid?)null);

        var command = new ChangePasswordCommand("currentPassword123", "newPassword123");

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ChangePasswordCommand>>();
        var ex = Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("User not authenticated"));
    }

    #endregion

    #region LogoutCommandHandler Tests

    [Test]
    public async Task LogoutCommandHandler_ValidRequest_CallsAuthService()
    {
        var command = new LogoutCommand();

        _mockAuthService
            .Setup(x => x.LogoutAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<LogoutCommand>>();
        await handler.Handle(command, CancellationToken.None);

        _mockAuthService.Verify(
            x => x.LogoutAsync(It.Is<Guid>(id => id != Guid.Empty), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task LogoutCommandHandler_NotAuthenticated_ThrowsUnauthorizedAccessException()
    {
        _mockCurrentUserService.Setup(x => x.UserId).Returns((Guid?)null);

        var command = new LogoutCommand();

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<LogoutCommand>>();
        var ex = Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("User not authenticated"));
    }

    #endregion

    #region DeactivateAccountCommandHandler Tests

    [Test]
    public async Task DeactivateAccountCommandHandler_ValidPassword_CallsAuthService()
    {
        var command = new DeactivateAccountCommand("confirmPassword123");

        _mockAuthService
            .Setup(x => x.DeactivateAccountAsync(
                It.IsAny<Guid>(),
                "confirmPassword123",
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<DeactivateAccountCommand>>();
        await handler.Handle(command, CancellationToken.None);

        _mockAuthService.Verify(
            x => x.DeactivateAccountAsync(
                It.Is<Guid>(id => id != Guid.Empty),
                "confirmPassword123",
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DeactivateAccountCommandHandler_WrongPassword_ThrowsUnauthorizedAccessException()
    {
        var command = new DeactivateAccountCommand("wrongPassword");

        _mockAuthService
            .Setup(x => x.DeactivateAccountAsync(
                It.IsAny<Guid>(),
                "wrongPassword",
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Password is incorrect."));

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<DeactivateAccountCommand>>();
        var ex = Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("Password is incorrect."));
    }

    [Test]
    public async Task DeactivateAccountCommandHandler_AlreadyDeactivated_ThrowsInvalidOperationException()
    {
        var command = new DeactivateAccountCommand("confirmPassword123");

        _mockAuthService
            .Setup(x => x.DeactivateAccountAsync(
                It.IsAny<Guid>(),
                "confirmPassword123",
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("User account is already deactivated."));

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<DeactivateAccountCommand>>();
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("User account is already deactivated."));
    }

    [Test]
    public async Task DeactivateAccountCommandHandler_NotAuthenticated_ThrowsUnauthorizedAccessException()
    {
        _mockCurrentUserService.Setup(x => x.UserId).Returns((Guid?)null);

        var command = new DeactivateAccountCommand("confirmPassword123");

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<DeactivateAccountCommand>>();
        var ex = Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("User not authenticated"));
    }

    #endregion
}
