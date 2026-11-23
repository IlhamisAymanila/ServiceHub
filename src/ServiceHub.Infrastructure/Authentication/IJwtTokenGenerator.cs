using ServiceHub.Domain.Entities;

namespace ServiceHub.Infrastructure.Authentication;

/// <summary>
/// Interface for JWT token generation
/// </summary>
public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}