using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;
using ServiceHub.Domain.Interfaces;
using ServiceHub.Infrastructure.Authentication;
using ServiceHub.Infrastructure.Data;
using IPasswordHasher = ServiceHub.Domain.Interfaces.IPasswordHasher;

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
    private readonly IAuditLogService _auditLogService;
    private readonly ServiceHubDbContext _dbContext;
    private readonly LockoutSettings _lockoutSettings;

    public AuthService(
        IUserRepository userRepository,
        IServiceProviderRepository providerRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IAuditLogService auditLogService,
        ServiceHubDbContext dbContext,
        IOptions<LockoutSettings> lockoutSettings)
    {
        _userRepository = userRepository;
        _providerRepository = providerRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _auditLogService = auditLogService;
        _dbContext = dbContext;
        _lockoutSettings = lockoutSettings.Value;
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

        user.SecurityStamp = Guid.NewGuid().ToString();
        user = await _userRepository.AddAsync(user, cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(user);
        var userDto = MapToUserDto(user);

        // Audit: successful registration
        await _auditLogService.RecordAsync(
            userId: user.Id,
            email: user.Email,
            eventType: "Registered",
            description: $"User registered with role {user.Role}",
            isSuccess: true,
            correlationId: null,
            metadata: $"{{\"role\":\"{user.Role}\"}}",
            cancellationToken: cancellationToken);

        return new AuthResponse(token, 3600, userDto);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        // Generic failure - never reveal whether account exists, is locked, or is deleted
        if (user == null)
        {
            // Audit: failed login - user not found
            await _auditLogService.RecordAsync(
                userId: null,
                email: request.Email,
                eventType: "LoginFailed",
                description: "Login failed: user not found",
                isSuccess: false,
                cancellationToken: cancellationToken);
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Check if account is locked out
        if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
        {
            // Audit: failed login - account locked
            await _auditLogService.RecordAsync(
                userId: user.Id,
                email: user.Email,
                eventType: "LoginFailed",
                description: "Login failed: account locked out",
                isSuccess: false,
                cancellationToken: cancellationToken);
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Check if account is soft-deleted
        if (user.IsDeleted || !user.IsActive)
        {
            // Audit: failed login - account inactive/deleted
            await _auditLogService.RecordAsync(
                userId: user.Id,
                email: user.Email,
                eventType: "LoginFailed",
                description: "Login failed: account inactive or deleted",
                isSuccess: false,
                cancellationToken: cancellationToken);
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            // Concurrency-safe atomic increment of failed attempts
            await _dbContext.Users
                .Where(u => u.Id == user.Id)
                .ExecuteUpdateAsync(u => u
                    .SetProperty(x => x.FailedLoginAttempts, x => x.FailedLoginAttempts + 1), cancellationToken);

            // Read back to check if threshold reached
            var updatedUser = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken);

            // Audit: failed login - wrong password
            await _auditLogService.RecordAsync(
                userId: user.Id,
                email: user.Email,
                eventType: "LoginFailed",
                description: "Login failed: incorrect password",
                isSuccess: false,
                cancellationToken: cancellationToken);

            if (updatedUser != null && updatedUser.FailedLoginAttempts >= _lockoutSettings.MaxFailedAttempts)
            {
                updatedUser.LockoutEnd = DateTime.UtcNow.AddMinutes(_lockoutSettings.LockoutDurationMinutes);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Successful login - reset lockout counters
        user.FailedLoginAttempts = 0;
        user.LockoutEnd = null;
        user.LastLoginAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user, cancellationToken);

        // Audit: successful login
        await _auditLogService.RecordAsync(
            userId: user.Id,
            email: user.Email,
            eventType: "Login",
            description: "User logged in successfully",
            isSuccess: true,
            cancellationToken: cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(user);
        var userDto = MapToUserDto(user);

        return new AuthResponse(token, 3600, userDto);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetByIdAsync(userId, cancellationToken);
    }

    public async Task<UserDto?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        return user == null ? null : MapToUserDto(user);
    }

    public async Task ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
        {
            throw new InvalidOperationException("New password must be at least 6 characters long.");
        }

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("User not found.");

        if (user.IsDeleted || !user.IsActive)
        {
            throw new InvalidOperationException("User account is deactivated.");
        }

        if (!_passwordHasher.VerifyPassword(currentPassword, user.PasswordHash))
        {
            // Audit: failed password change - wrong current password
            await _auditLogService.RecordAsync(
                userId: userId,
                email: user.Email,
                eventType: "PasswordChangeFailed",
                description: "Password change failed: incorrect current password",
                isSuccess: false,
                cancellationToken: cancellationToken);
            throw new UnauthorizedAccessException("Current password is incorrect.");
        }

        user.PasswordHash = _passwordHasher.HashPassword(newPassword);
        user.SecurityStamp = Guid.NewGuid().ToString();

        await _userRepository.UpdateAsync(user, cancellationToken);

        // Audit: successful password change
        await _auditLogService.RecordAsync(
            userId: userId,
            email: user.Email,
            eventType: "PasswordChanged",
            description: "User changed password successfully",
            isSuccess: true,
            cancellationToken: cancellationToken);
    }

    public async Task LogoutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("User not found.");

        // Rotate SecurityStamp to invalidate all existing JWTs (global revocation)
        user.SecurityStamp = Guid.NewGuid().ToString();

        await _userRepository.UpdateAsync(user, cancellationToken);

        // Audit: successful logout
        await _auditLogService.RecordAsync(
            userId: userId,
            email: user.Email,
            eventType: "Logout",
            description: "User logged out successfully",
            isSuccess: true,
            cancellationToken: cancellationToken);
    }

    public async Task DeactivateAccountAsync(Guid userId, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("User not found.");

        if (user.IsDeleted || !user.IsActive)
        {
            // Audit: failed deactivation - already deactivated
            await _auditLogService.RecordAsync(
                userId: userId,
                email: user.Email,
                eventType: "DeactivationFailed",
                description: "Account deactivation failed: account already inactive or deleted",
                isSuccess: false,
                cancellationToken: cancellationToken);
            throw new InvalidOperationException("User account is already deactivated.");
        }

        if (!_passwordHasher.VerifyPassword(password, user.PasswordHash))
        {
            // Audit: failed deactivation - wrong password
            await _auditLogService.RecordAsync(
                userId: userId,
                email: user.Email,
                eventType: "DeactivationFailed",
                description: "Account deactivation failed: incorrect password",
                isSuccess: false,
                cancellationToken: cancellationToken);
            throw new UnauthorizedAccessException("Password is incorrect.");
        }

        // Soft-delete the account
        user.IsDeleted = true;

        // Rotate SecurityStamp to invalidate all existing JWTs
        user.SecurityStamp = Guid.NewGuid().ToString();

        await _userRepository.UpdateAsync(user, cancellationToken);

        // Audit: successful deactivation
        await _auditLogService.RecordAsync(
            userId: userId,
            email: user.Email,
            eventType: "AccountDeactivated",
            description: "User account deactivated successfully",
            isSuccess: true,
            cancellationToken: cancellationToken);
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
        // Admin is stored as a Customer row with the Admin role, so the role must win over the type
        if (user.Role == UserRole.Admin)
        {
            return new UserDto(user.Id, user.Email, user.FirstName, user.LastName,
                user.PhoneNumber, user.Role.ToString(), user.IsActive, user.LastLoginAt);
        }

        if (user is Customer customer)
        {
            return new CustomerDto(
                customer.Id, customer.Email, customer.FirstName, customer.LastName,
                customer.PhoneNumber, customer.Address, customer.City, customer.PostalCode,
                customer.LastLoginAt);
        }
        else if (user is ServiceProvider provider)
        {
            return new ProviderDto(
                provider.Id, provider.Email, provider.FirstName, provider.LastName,
                provider.PhoneNumber, provider.BusinessName, provider.Description,
                provider.Address, provider.City, provider.PostalCode,
                provider.BusinessPhone, provider.WebsiteUrl,
                provider.IsVerified, provider.AverageRating, provider.ReviewCount,
                provider.LastLoginAt);
        }

        return new UserDto(user.Id, user.Email, user.FirstName, user.LastName,
            user.PhoneNumber, user.Role.ToString(), user.IsActive, user.LastLoginAt);
    }
}