using ServiceHub.Application.Common.DTOs;
using ServiceHub.Domain.Entities;

namespace ServiceHub.Application.Common.Interfaces;

/// <summary>
/// Authentication service interface
/// </summary>
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserDto?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the user's password and rotates the SecurityStamp, invalidating all existing JWTs.
    /// </summary>
    Task ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);

    /// <summary>
    /// Logs out the user by rotating the SecurityStamp, invalidating all existing JWTs (global revocation).
    /// </summary>
    Task LogoutAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates the user's account (soft delete) after password confirmation, and rotates the SecurityStamp.
    /// </summary>
    Task DeactivateAccountAsync(Guid userId, string password, CancellationToken cancellationToken = default);
}

/// <summary>
/// Lockout configuration settings
/// </summary>
public class LockoutSettings
{
    public int MaxFailedAttempts { get; set; } = 5;
    public int LockoutDurationMinutes { get; set; } = 15;
}