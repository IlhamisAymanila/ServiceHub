using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Domain.Interfaces;

/// <summary>
/// Booking repository interface
/// </summary>
public interface IBookingRepository : IRepository<Booking>
{
    Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetByStatusAsync(BookingStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetByProviderAndDateAsync(Guid providerId, DateTime date, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetUpcomingByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetUpcomingByProviderAsync(Guid providerId, CancellationToken cancellationToken = default);
    Task<bool> HasConflictingBookingAsync(Guid providerId, DateTime date, TimeSpan startTime, TimeSpan endTime, Guid? excludeBookingId = null, CancellationToken cancellationToken = default);
}