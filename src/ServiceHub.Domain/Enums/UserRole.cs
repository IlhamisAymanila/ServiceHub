namespace ServiceHub.Domain.Enums;

/// <summary>
/// User roles in the system
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Regular customer who books services
    /// </summary>
    Customer = 1,
    
    /// <summary>
    /// Service provider who offers services
    /// </summary>
    Provider = 2,
    
    /// <summary>
    /// System administrator with full access
    /// </summary>
    Admin = 3
}