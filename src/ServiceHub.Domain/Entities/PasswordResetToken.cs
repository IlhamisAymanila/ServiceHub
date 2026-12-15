using ServiceHub.Domain.Common;

namespace ServiceHub.Domain.Entities;

/// <summary>
/// Password reset token entity. Stores only a SHA-256 hash of the token,
/// never the plaintext value. Single-use with expiration.
/// </summary>
public class PasswordResetToken : BaseEntity
{
    /// <summary>
    /// The user this token belongs to.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// SHA-256 hash of the reset token. Never stores plaintext.
    /// </summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>
    /// Token expiration timestamp (UTC).
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Whether the token has been consumed (single-use).
    /// </summary>
    public bool IsUsed { get; set; } = false;

    /// <summary>
    /// When the token was consumed (null if not yet used).
    /// </summary>
    public DateTime? UsedAt { get; set; }

    /// <summary>
    /// Navigation property to the user.
    /// </summary>
    public User User { get; set; } = null!;
}