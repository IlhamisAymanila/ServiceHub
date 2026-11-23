using ServiceHub.Domain.Entities;

namespace ServiceHub.Domain.Interfaces;

/// <summary>
/// Availability repository interface
/// </summary>
public interface IAvailabilityRepository : IRepository<Availability>
{
    Task<IReadOnlyList<Availability>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Availability>> GetActiveByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default);
    Task<bool> HasOverlappingAvailabilityAsync(Guid providerId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, Guid? excludeId = null, CancellationToken cancellationToken = default);
}