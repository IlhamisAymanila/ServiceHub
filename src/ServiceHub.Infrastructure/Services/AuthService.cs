using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;
using ServiceHub.Infrastructure.Authentication;
using ServiceHub.Domain.Interfaces;

namespace ServiceHub.Infrastructure.Services;

/// <summary>
/// Authentication service implementation
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IServiceProviderRepository _providerRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IServiceProviderRepository providerRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _providerRepository = providerRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.EmailExistsAsync(request.Email, cancellationToken))
        {
            throw new InvalidOperationException("Email already registered");
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);
        var role = Enum.Parse<UserRole>(request.Role, true);

        User user = role == UserRole.Customer 
            ? CreateCustomer(request, passwordHash)
            : CreateProvider(request, passwordHash);

        user = await _userRepository.AddAsync(user, cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(user);
        var userDto = MapToUserDto(user);
        
        return new AuthResponse(token, 3600, userDto);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        
        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Account is deactivated");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user, cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(user);
        var userDto = MapToUserDto(user);
        
        return new AuthResponse(token, 3600, userDto);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetByIdAsync(userId, cancellationToken);
    }

    private static Customer CreateCustomer(RegisterRequest request, string passwordHash)
    {
        return new Customer
        {
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            Role = UserRole.Customer,
            Address = request.Address,
            City = request.City,
            PostalCode = request.PostalCode
        };
    }

    private static ServiceProvider CreateProvider(RegisterRequest request, string passwordHash)
    {
        return new ServiceProvider
        {
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            Role = UserRole.Provider,
            BusinessName = request.BusinessName ?? string.Empty,
            Description = request.Description,
            Address = request.Address,
            City = request.City,
            PostalCode = request.PostalCode,
            BusinessPhone = request.BusinessPhone,
            WebsiteUrl = request.WebsiteUrl
        };
    }

    private static UserDto MapToUserDto(User user)
    {
        if (user is Customer customer)
        {
            return new CustomerDto(
                customer.Id, customer.Email, customer.FirstName, customer.LastName,
                customer.PhoneNumber, customer.Address, customer.City, customer.PostalCode);
        }
        else if (user is ServiceProvider provider)
        {
            return new ProviderDto(
                provider.Id, provider.Email, provider.FirstName, provider.LastName,
                provider.PhoneNumber, provider.BusinessName, provider.Description,
                provider.Address, provider.City, provider.PostalCode,
                provider.BusinessPhone, provider.WebsiteUrl,
                provider.IsVerified, provider.AverageRating, provider.ReviewCount);
        }

        return new UserDto(user.Id, user.Email, user.FirstName, user.LastName,
            user.PhoneNumber, user.Role.ToString(), user.IsActive, user.LastLoginAt);
    }
}