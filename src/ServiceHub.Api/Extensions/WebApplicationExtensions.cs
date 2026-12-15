using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceHub.Api.Hubs;
using ServiceHub.Api.Middleware;
using ServiceHub.Infrastructure.Authentication;
using ServiceHub.Infrastructure.Data;

namespace ServiceHub.Api.Extensions;

/// <summary>
/// Extension methods for configuring the HTTP request pipeline
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// Configures the HTTP request pipeline
    /// </summary>
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        // Development middleware
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.ApplyMigrationsAndSeed(); // Auto-apply migrations and seed in development
        }
        
        // Security headers
        app.UseForwardedHeaders();
        app.UseCorrelationId();
        app.UseHttpsRedirection();

        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }

        // Global exception handling - returns consistent problem-details responses
        app.UseExceptionHandler();

        // Rate limiting
        app.UseRateLimiter();

        // CORS
        app.UseCors("AllowFrontend");
        
        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();
        
        // Health checks (available in all environments)
        app.MapHealthChecks("/health");

        // Map controllers
        app.MapControllers();
        
        // SignalR hubs
        app.MapHubs();
        
        return app;
    }
    
    /// <summary>
    /// Applies pending EF Core migrations and seeds data at startup (development only)
    /// </summary>
    private static void ApplyMigrationsAndSeed(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ServiceHubDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<ServiceHub.Infrastructure.Authentication.IPasswordHasher>();
        
        dbContext.Database.Migrate();
        
        // Seed development data
        Task.Run(async () => 
        {
            await SeedData.SeedAsync(dbContext, passwordHasher);
        }).GetAwaiter().GetResult();
    }
    
    /// <summary>
    /// Maps SignalR hubs
    /// </summary>
    private static void MapHubs(this WebApplication app)
    {
        app.MapHub<BookingHub>("/hubs/booking");
    }
}