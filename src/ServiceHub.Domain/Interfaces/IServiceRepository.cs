using ServiceHub.Domain.Entities;

namespace ServiceHub.Domain.Interfaces;

/// <summary>
/// Service repository interface
/// </summary>
public interface IServiceRepository : IRepository<Service>
{
    Task<IReadOnlyList<Service>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Service>> GetActiveServicesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Service>> SearchAsync(string? category, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default);
}