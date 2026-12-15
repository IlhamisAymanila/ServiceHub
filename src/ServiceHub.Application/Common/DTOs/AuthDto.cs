namespace ServiceHub.Application.Common.DTOs;

/// <summary>
/// Register request DTO
/// </summary>
public record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string Role, // "Customer" or "Provider"
    string? BusinessName = null,
    string? Description = null,
    string? Address = null,
    string? City = null,
    string? PostalCode = null,
    string? BusinessPhone = null,
    string? WebsiteUrl = null
);

/// <summary>
/// Login request DTO
/// </summary>
public record LoginRequest(
    string Email,
    string Password
);

/// <summary>
/// Auth response DTO
/// </summary>
public record AuthResponse(
    string AccessToken,
    int ExpiresIn,
    UserDto User
);

/// <summary>
/// User DTO
/// </summary>
public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string Role,
    bool IsActive,
    DateTime? LastLoginAt
);

/// <summary>
/// Customer DTO
/// </summary>
public record CustomerDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? Address,
    string? City,
    string? PostalCode,
    DateTime? LastLoginAt = null
) : UserDto(Id, Email, FirstName, LastName, PhoneNumber, "Customer", true, LastLoginAt);

/// <summary>
/// Provider DTO
/// </summary>
public record ProviderDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string BusinessName,
    string? Description,
    string? Address,
    string? City,
    string? PostalCode,
    string? BusinessPhone,
    string? WebsiteUrl,
    bool IsVerified,
    decimal AverageRating,
    int ReviewCount,
    DateTime? LastLoginAt = null
) : UserDto(Id, Email, FirstName, LastName, PhoneNumber, "Provider", true, LastLoginAt);

/// <summary>
/// Provider filter/query parameters
/// </summary>
public record ProviderFilter(
    string? SearchTerm = null,
    string? City = null,
    bool? IsVerified = null,
    int Page = 1,
    int PageSize = 10
);

/// <summary>
/// Create provider request DTO
/// </summary>
public record CreateProviderRequest(
    string BusinessName,
    string? Description,
    string? Address,
    string? City,
    string? PostalCode,
    string? BusinessPhone,
    string? WebsiteUrl
);

/// <summary>
/// Update provider request DTO
/// </summary>
public record UpdateProviderRequest(
    Guid Id,
    string BusinessName,
    string? Description,
    string? Address,
    string? City,
    string? PostalCode,
    string? BusinessPhone,
    string? WebsiteUrl,
    bool IsVerified
);

/// <summary>
/// Change password request DTO
/// </summary>
public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);

/// <summary>
/// Deactivate account request DTO
/// </summary>
public record DeactivateAccountRequest(
    string Password
);