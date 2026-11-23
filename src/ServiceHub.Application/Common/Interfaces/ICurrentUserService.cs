namespace ServiceHub.Application.Common.Interfaces;

/// <summary>
/// Current user service interface for accessing authenticated user context
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}