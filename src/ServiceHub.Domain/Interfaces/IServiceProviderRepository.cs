using ServiceHub.Domain.Entities;

namespace ServiceHub.Domain.Interfaces;

/// <summary>
/// Service provider repository interface
/// </summary>
public interface IServiceProviderRepository : IRepository<ServiceProvider>
{
    Task<ServiceProvider?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceProvider>> GetVerifiedProvidersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceProvider>> GetProvidersWithServicesAsync(CancellationToken cancellationToken = default);
}