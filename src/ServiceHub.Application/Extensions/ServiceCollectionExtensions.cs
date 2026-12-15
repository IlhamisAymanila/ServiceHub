using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using ServiceHub.Application.Mappings;
using System.Reflection;

namespace ServiceHub.Application.Extensions;

/// <summary>
/// Extension methods for configuring Application layer services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all Application layer services (MediatR, AutoMapper, FluentValidation)
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // MediatR - registers all handlers in the assembly
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        
        // AutoMapper - registers all profiles
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));
        
        // FluentValidation - registers all validators
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        
        return services;
    }
}