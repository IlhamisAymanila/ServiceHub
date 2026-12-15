using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Interfaces;
using ServiceHub.Infrastructure.Data;
using ServiceHub.Infrastructure.Repositories;
using ServiceHub.Infrastructure.Authentication;
using ServiceHub.Infrastructure.Services;
using IPasswordHasher = ServiceHub.Domain.Interfaces.IPasswordHasher;
using PasswordHasher = ServiceHub.Infrastructure.Services.PasswordHasher;

namespace ServiceHub.Infrastructure.Extensions;

/// <summary>
/// Extension methods for configuring Infrastructure services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all Infrastructure services (EF Core, Repositories, Authentication)
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // EF Core with SQL Server (with connection resiliency for transient failures)
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ServiceHubDbContext>(options =>
            options.UseSqlServer(connectionString, sqlServerOptions =>
                sqlServerOptions.EnableRetryOnFailure()));
        services.AddScoped<IServiceHubDbContext>(sp => sp.GetRequiredService<ServiceHubDbContext>());
        
        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IServiceProviderRepository, ServiceProviderRepository>();
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IAvailabilityRepository, AvailabilityRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        
        // Authentication services
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ServiceHub.Infrastructure.Authentication.IPasswordHasher, ServiceHub.Infrastructure.Authentication.PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();

        // Audit logging
        services.AddScoped<IAuditLogService, AuditLogService>();
        
        // Business services
        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IProviderService, ProviderService>();
        
        // Context services
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        
        return services;
    }
}