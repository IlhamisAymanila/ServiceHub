using System.IO;
using System.Security.Cryptography;
using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Auth.Commands;
using ServiceHub.Application.Features.Auth.Handlers;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Interfaces;
using ServiceHub.Infrastructure.Data;
using ServiceHub.Infrastructure.Repositories;
using ServiceHub.Infrastructure.Services;

namespace ServiceHub.Tests.Unit;

[TestFixture]
public class PasswordResetTests
{
    private ServiceHubDbContext _dbContext;
    private IUserRepository _userRepository;
    private IPasswordResetTokenRepository _tokenRepository;
    private IPasswordHasher _passwordHasher;
    private Mock<IEmailService> _mockEmailService;
    private EmailSettings _emailSettings;
    private IServiceProvider _serviceProvider;

    [SetUp]
    public void SetUp()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"ServiceHubUnitTest_{Guid.NewGuid()}.db");
        var options = new DbContextOptionsBuilder<ServiceHubDbContext>()
            .UseSqlite($"DataSource={dbPath}")
            .Options;

        _dbContext = new ServiceHubDbContext(options);
        _dbContext.Database.EnsureCreated();
        _userRepository = new UserRepository(_dbContext);
        _tokenRepository = new PasswordResetTokenRepository(_dbContext);
        _passwordHasher = new PasswordHasher();
        _mockEmailService = new Mock<IEmailService>();
        _emailSettings = new EmailSettings
        {
            SmtpHost = "smtp.test.com",
            SmtpPort = 587,
            SmtpUser = "test@test.com",
            SmtpPassword = "password",
            FromEmail = "noreply@test.com",
            FromName = "ServiceHub",
            UseSsl = true
        };

        var services = new ServiceCollection();
        services.AddSingleton(_dbContext);
        services.AddSingleton<IServiceHubDbContext>(_dbContext);
        services.AddSingleton(_userRepository);
        services.AddSingleton(_tokenRepository);
        services.AddSingleton(_passwordHasher);
        services.AddSingleton(_mockEmailService.Object);
        services.AddSingleton(_emailSettings);
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ForgotPasswordCommandHandler).Assembly));

        _serviceProvider = services.BuildServiceProvider();
    }

    [TearDown]
    public void TearDown()
    {
        _dbContext.Dispose();
    }

    #region ForgotPasswordCommandHandler Tests

    [Test]
    public async Task ForgotPasswordCommandHandler_ValidEmail_CreatesTokenAndSendsEmail()
    {
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        await _userRepository.AddAsync(user);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ForgotPasswordCommand>>();

        await handler.Handle(new ForgotPasswordCommand("test@example.com"), CancellationToken.None);

        var tokens = await _dbContext.PasswordResetTokens.ToListAsync();
        Assert.That(tokens.Count, Is.EqualTo(1));
        Assert.That(tokens[0].UserId, Is.EqualTo(user.Id));
        Assert.That(tokens[0].IsUsed, Is.False);
        Assert.That(tokens[0].ExpiresAt > DateTime.UtcNow, Is.True);
        Assert.That(tokens[0].TokenHash.Length, Is.GreaterThan(0));

        _mockEmailService.Verify(x => x.SendAsync(
            "test@example.com",
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ForgotPasswordCommandHandler_NonexistentEmail_ReturnsSuccessWithoutSendingEmail()
    {
        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ForgotPasswordCommand>>();

        await handler.Handle(new ForgotPasswordCommand("nonexistent@example.com"), CancellationToken.None);

        var tokens = await _dbContext.PasswordResetTokens.ToListAsync();
        Assert.That(tokens.Count, Is.EqualTo(0));
        _mockEmailService.Verify(x => x.SendAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task ForgotPasswordCommandHandler_InactiveUser_ReturnsSuccessWithoutSendingEmail()
    {
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "inactive@example.com",
            PasswordHash = "hash",
            FirstName = "Inactive",
            LastName = "User",
            IsActive = false,
            IsDeleted = false,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        await _userRepository.AddAsync(user);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ForgotPasswordCommand>>();

        await handler.Handle(new ForgotPasswordCommand("inactive@example.com"), CancellationToken.None);

        var tokens = await _dbContext.PasswordResetTokens.ToListAsync();
        Assert.That(tokens.Count, Is.EqualTo(0));
        _mockEmailService.Verify(x => x.SendAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task ForgotPasswordCommandHandler_DeactivatedUser_ReturnsSuccessWithoutSendingEmail()
    {
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "deleted@example.com",
            PasswordHash = "hash",
            FirstName = "Deleted",
            LastName = "User",
            IsActive = true,
            IsDeleted = true,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        await _userRepository.AddAsync(user);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ForgotPasswordCommand>>();

        await handler.Handle(new ForgotPasswordCommand("deleted@example.com"), CancellationToken.None);

        var tokens = await _dbContext.PasswordResetTokens.ToListAsync();
        Assert.That(tokens.Count, Is.EqualTo(0));
        _mockEmailService.Verify(x => x.SendAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task ForgotPasswordCommandHandler_InvalidatesPreviousUnusedTokens()
    {
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        await _userRepository.AddAsync(user);

        var oldToken = new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = "old-hash",
            ExpiresAt = DateTime.UtcNow.AddMinutes(10),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        };
        await _tokenRepository.AddAsync(oldToken);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ForgotPasswordCommand>>();

        await handler.Handle(new ForgotPasswordCommand("test@example.com"), CancellationToken.None);

        var tokens = await _dbContext.PasswordResetTokens.ToListAsync();
        Assert.That(tokens.Count, Is.EqualTo(2));
        var oldTokenFromDb = tokens.First(t => t.TokenHash == "old-hash");
        Assert.That(oldTokenFromDb.IsUsed, Is.True);
        Assert.That(oldTokenFromDb.UsedAt, Is.Not.Null);

        var newToken = tokens.First(t => t.TokenHash != "old-hash");
        Assert.That(newToken.IsUsed, Is.False);
    }

    #endregion

    #region ResetPasswordCommandHandler Tests

    [Test]
    public async Task ResetPasswordCommandHandler_ValidToken_ResetsPasswordAndRotatesSecurityStamp()
    {
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "old-hash",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = "old-stamp"
        };
        await _userRepository.AddAsync(user);

        var plainToken = "valid-reset-token-12345";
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
        await _tokenRepository.AddAsync(resetToken);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ResetPasswordCommand>>();

        await handler.Handle(new ResetPasswordCommand(plainToken, "NewPassword123!"), CancellationToken.None);

        var updatedUser = await _userRepository.GetByIdAsync(user.Id);
        Assert.That(updatedUser.PasswordHash, Is.Not.EqualTo("old-hash"));
        Assert.That(updatedUser.SecurityStamp, Is.Not.EqualTo("old-stamp"));
        Assert.That(_passwordHasher.VerifyPassword("NewPassword123!", updatedUser.PasswordHash), Is.True);

        var tokenFromDb = await _tokenRepository.GetByTokenHashAsync(tokenHash);
        Assert.That(tokenFromDb.IsUsed, Is.True);
        Assert.That(tokenFromDb.UsedAt, Is.Not.Null);
    }

    #endregion

    #region ResetPasswordCommandHandler Tests

    [Test]
    public async Task ResetPasswordCommandHandler_ExpiredToken_ThrowsInvalidOperationException()
    {
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        await _userRepository.AddAsync(user);

        var plainToken = "expired-token";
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
        await _tokenRepository.AddAsync(resetToken);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ResetPasswordCommand>>();

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new ResetPasswordCommand(plainToken, "NewPassword123!"), CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("Invalid or expired reset token."));
    }

    [Test]
    public async Task ResetPasswordCommandHandler_AlreadyUsedToken_ThrowsInvalidOperationException()
    {
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        await _userRepository.AddAsync(user);

        var plainToken = "used-token";
        var tokenHash = ComputeSha256Hash(plainToken);

        var resetToken = new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            IsUsed = true,
            UsedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        await _tokenRepository.AddAsync(resetToken);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ResetPasswordCommand>>();

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new ResetPasswordCommand(plainToken, "NewPassword123!"), CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("Invalid or expired reset token."));
    }

    [Test]
    public async Task ResetPasswordCommandHandler_NonexistentToken_ThrowsInvalidOperationException()
    {
        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ResetPasswordCommand>>();

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new ResetPasswordCommand("nonexistent-token", "NewPassword123!"), CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("Invalid or expired reset token."));
    }

    [Test]
    public async Task ResetPasswordCommandHandler_ShortPassword_ThrowsInvalidOperationException()
    {
        var user = new Customer
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true,
            IsDeleted = false,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        await _userRepository.AddAsync(user);

        var plainToken = "valid-token";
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
        await _tokenRepository.AddAsync(resetToken);

        var handler = _serviceProvider.GetRequiredService<IRequestHandler<ResetPasswordCommand>>();

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new ResetPasswordCommand(plainToken, "short"), CancellationToken.None));
        Assert.That(ex.Message, Is.EqualTo("New password must be at least 6 characters long."));
    }

    #endregion

    #region Helper Methods

    private static string ComputeSha256Hash(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }

    #endregion
}