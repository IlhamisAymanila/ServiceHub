using ServiceHub.Domain.Entities;

namespace ServiceHub.Domain.Interfaces;

/// <summary>
/// Repository interface for password reset token operations.
/// </summary>
public interface IPasswordResetTokenRepository : IRepository<PasswordResetToken>
{
    /// <summary>
    /// Finds an unused, unexpired token by its hash.
    /// </summary>
    Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks all unused, unexpired tokens for a user as used (invalidates previous tokens).
    /// </summary>
    Task InvalidateUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes expired tokens (cleanup).
    /// </summary>
    Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}