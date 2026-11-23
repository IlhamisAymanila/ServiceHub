using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ServiceHub.Application.Extensions;
using ServiceHub.Infrastructure.Authentication;
using ServiceHub.Infrastructure.Extensions;
using System.Text;

namespace ServiceHub.Api.Extensions;

/// <summary>
/// Extension methods for configuring API services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all API services including authentication, CORS, Swagger, etc.
    /// </summary>
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Controllers
        services.AddControllers();
        
        // API Explorer and Swagger
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        
        // Application layer (MediatR, AutoMapper, Validators)
        services.AddApplicationServices();
        
        // Infrastructure layer (EF Core, Repositories, Auth)
        services.AddInfrastructureServices(configuration);
        
        // JWT Authentication
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
        var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();
        
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings?.Issuer,
                    ValidAudience = jwtSettings?.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.SecretKey ?? ""))
                };
            });
        
        services.AddAuthorization();
        
        // SignalR for real-time notifications
        services.AddSignalR();
        
        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });
        
        return services;
    }
}