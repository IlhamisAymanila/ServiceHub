using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Interfaces;
using ServiceHub.Infrastructure.Data;

namespace ServiceHub.Infrastructure.Repositories;

/// <summary>
/// Service repository implementation
/// </summary>
public class ServiceRepository : RepositoryBase<Service>, IServiceRepository
{
    public ServiceRepository(ServiceHubDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Service>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => s.ProviderId == providerId)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Service>> GetActiveServicesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(s => s.IsActive)
            .Include(s => s.Provider)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Service>> SearchAsync(string? category, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Where(s => s.IsActive)
            .Include(s => s.Provider)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(s => s.Category == category);

        if (minPrice.HasValue)
            query = query.Where(s => s.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(s => s.Price <= maxPrice.Value);

        return await query.OrderBy(s => s.Name).ToListAsync(cancellationToken);
    }
}