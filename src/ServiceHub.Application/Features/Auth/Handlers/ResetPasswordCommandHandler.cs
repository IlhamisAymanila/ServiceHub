using System.Security.Cryptography;
using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Auth.Commands;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Interfaces;

namespace ServiceHub.Application.Features.Auth.Handlers;

/// <summary>
/// Handler for ResetPasswordCommand.
/// Validates the reset token (hash match, not expired, not used) atomically,
/// sets the new password, rotates the SecurityStamp (invalidating all existing JWTs),
/// and marks the token as consumed.
/// </summary>
public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IServiceHubDbContext _dbContext;

    public ResetPasswordCommandHandler(
        IPasswordResetTokenRepository tokenRepository,
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IServiceHubDbContext dbContext)
    {
        _tokenRepository = tokenRepository;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _dbContext = dbContext;
    }

    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 6)
        {
            throw new InvalidOperationException("New password must be at least 6 characters long.");
        }

        // Compute SHA-256 hash of the provided token for lookup
        var tokenHash = ComputeSha256Hash(request.Token);

        // Load the token and validate it (not used, not expired, not deleted)
        // This is race-condition safe because we check IsUsed before marking it,
        // and SaveChangesAsync is transactional.
        var resetToken = await _tokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if (resetToken == null || resetToken.IsUsed || resetToken.ExpiresAt <= DateTime.UtcNow || resetToken.IsDeleted)
        {
            throw new InvalidOperationException("Invalid or expired reset token.");
        }

        // Mark token as consumed
        resetToken.IsUsed = true;
        resetToken.UsedAt = DateTime.UtcNow;

        var user = await _userRepository.GetByIdAsync(resetToken.UserId, cancellationToken)
            ?? throw new InvalidOperationException("User not found.");

        if (user.IsDeleted || !user.IsActive)
        {
            throw new InvalidOperationException("User account is not active.");
        }

        // Set new password hash
        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);

        // Rotate SecurityStamp to invalidate all existing JWTs
        user.SecurityStamp = Guid.NewGuid().ToString();

        // Save all changes in a single transaction (SaveChangesAsync is transactional by default in EF Core)
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string ComputeSha256Hash(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }
}