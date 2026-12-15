namespace ServiceHub.Domain.Interfaces;

/// <summary>
/// Password hashing abstraction using BCrypt.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Hashes a plain-text password using BCrypt.
    /// </summary>
    string HashPassword(string password);

    /// <summary>
    /// Verifies a plain-text password against a BCrypt hash.
    /// </summary>
    bool VerifyPassword(string password, string hashedPassword);
}