using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Interfaces;
using ServiceHub.Infrastructure.Data;

namespace ServiceHub.Infrastructure.Repositories;

/// <summary>
/// ServiceProvider repository implementation
/// </summary>
public class ServiceProviderRepository : RepositoryBase<ServiceProvider>, IServiceProviderRepository
{
    public ServiceProviderRepository(ServiceHubDbContext context) : base(context) { }

    public async Task<ServiceProvider?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(sp => sp.Id == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<ServiceProvider>> GetVerifiedProvidersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(sp => sp.IsVerified && sp.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ServiceProvider>> GetProvidersWithServicesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(sp => sp.Services.Where(s => s.IsActive && !s.IsDeleted))
            .Where(sp => sp.IsActive)
            .ToListAsync(cancellationToken);
    }
}