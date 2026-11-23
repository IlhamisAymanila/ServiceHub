using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Interfaces;
using ServiceHub.Infrastructure.Data;

namespace ServiceHub.Infrastructure.Repositories;

/// <summary>
/// Availability repository implementation
/// </summary>
public class AvailabilityRepository : RepositoryBase<Availability>, IAvailabilityRepository
{
    public AvailabilityRepository(ServiceHubDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Availability>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.ProviderId == providerId)
            .OrderBy(a => a.DayOfWeek)
            .ThenBy(a => a.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Availability>> GetActiveByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.ProviderId == providerId && a.IsActive)
            .OrderBy(a => a.DayOfWeek)
            .ThenBy(a => a.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasOverlappingAvailabilityAsync(Guid providerId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(a => a.ProviderId == providerId && a.DayOfWeek == dayOfWeek && a.IsActive);

        if (excludeId.HasValue)
            query = query.Where(a => a.Id != excludeId.Value);

        return await query.AnyAsync(a => a.StartTime < endTime && a.EndTime > startTime, cancellationToken);
    }
}