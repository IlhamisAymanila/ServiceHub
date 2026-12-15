using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;
using ServiceHub.Domain.Interfaces;
using ServiceHub.Infrastructure.Data;

namespace ServiceHub.Infrastructure.Repositories;

/// <summary>
/// Booking repository implementation
/// </summary>
public class BookingRepository : RepositoryBase<Booking>, IBookingRepository
{
    public BookingRepository(ServiceHubDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(b => b.CustomerId == customerId)
            .Include(b => b.Service)
            .Include(b => b.Provider)
            .OrderByDescending(b => b.BookingDate)
            .ThenByDescending(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(b => b.ProviderId == providerId)
            .Include(b => b.Service)
            .Include(b => b.Customer)
            .OrderByDescending(b => b.BookingDate)
            .ThenByDescending(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetByStatusAsync(BookingStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(b => b.Status == status)
            .Include(b => b.Service)
            .Include(b => b.Customer)
            .Include(b => b.Provider)
            .OrderBy(b => b.BookingDate)
            .ThenBy(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetByProviderAndDateAsync(Guid providerId, DateTime date, CancellationToken cancellationToken = default)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        return await _dbSet
            .Where(b => b.ProviderId == providerId && b.BookingDate >= startOfDay && b.BookingDate < endOfDay)
            .Include(b => b.Service)
            .Include(b => b.Customer)
            .OrderBy(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetUpcomingByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Where(b => b.CustomerId == customerId &&
                       (b.BookingDate > now.Date || (b.BookingDate == now.Date && b.StartTime > now.TimeOfDay)) &&
                       (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed))
            .Include(b => b.Service)
            .Include(b => b.Provider)
            .OrderBy(b => b.BookingDate)
            .ThenBy(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetUpcomingByProviderAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Where(b => b.ProviderId == providerId &&
                       (b.BookingDate > now.Date || (b.BookingDate == now.Date && b.StartTime > now.TimeOfDay)) &&
                       (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed))
            .Include(b => b.Service)
            .Include(b => b.Customer)
            .OrderBy(b => b.BookingDate)
            .ThenBy(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasConflictingBookingAsync(Guid providerId, DateTime date, TimeSpan startTime, TimeSpan endTime, Guid? excludeBookingId = null, CancellationToken cancellationToken = default)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        var bookings = await _dbSet
            .Where(b => b.ProviderId == providerId &&
                        b.BookingDate >= startOfDay &&
                        b.BookingDate < endOfDay &&
                        b.Status != BookingStatus.Cancelled &&
                        b.Status != BookingStatus.Rejected)
            .ToListAsync(cancellationToken);

        return bookings.Any(b =>
            (excludeBookingId == null || b.Id != excludeBookingId.Value) &&
            b.StartTime < endTime &&
            b.EndTime > startTime);
    }
}