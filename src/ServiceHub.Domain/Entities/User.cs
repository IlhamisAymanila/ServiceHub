using ServiceHub.Domain.Common;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Domain.Entities;

/// <summary>
/// Base user entity - TPT (Table Per Type) inheritance
/// </summary>
public abstract class User : BaseEntity
{
    /// <summary>
    /// User's email address (unique)
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Hashed password
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;
    
    /// <summary>
    /// User's first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;
    
    /// <summary>
    /// User's last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;
    
    /// <summary>
    /// User's phone number
    /// </summary>
    public string? PhoneNumber { get; set; }
    
    /// <summary>
    /// User's role in the system
    /// </summary>
    public UserRole Role { get; set; }
    
    /// <summary>
    /// Whether the user account is active
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Last login timestamp
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
    /// <summary>
    /// Number of consecutive failed login attempts
    /// </summary>
    public int FailedLoginAttempts { get; set; } = 0;

    /// <summary>
    /// Lockout end timestamp (null if not locked out)
    /// </summary>
    public DateTime? LockoutEnd { get; set; }

    /// <summary>
    /// Security stamp for JWT token revocation
    /// </summary>
    public string? SecurityStamp { get; set; }
    
    /// <summary>
    /// Full name computed property
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();
}