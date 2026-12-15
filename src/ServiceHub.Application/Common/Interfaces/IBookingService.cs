using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Common.Interfaces;

/// <summary>
/// Booking management interface
/// </summary>
public interface IBookingService
{
    Task<BookingDto> CreateAsync(CreateBookingRequest request, Guid customerId, CancellationToken cancellationToken = default);
    Task<BookingDto> ConfirmAsync(Guid id, Guid providerId, CancellationToken cancellationToken = default);
    Task<BookingDto> RejectAsync(Guid id, Guid providerId, string? reason, CancellationToken cancellationToken = default);
    Task<BookingDto> CancelAsync(Guid id, Guid userId, string? reason, CancellationToken cancellationToken = default);
    Task<BookingDto> CompleteAsync(Guid id, Guid providerId, CancellationToken cancellationToken = default);
    Task<PagedResult<BookingDto>> GetAllAsync(
        Guid? userId = null,
        string? role = null,
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
    Task<BookingDto?> GetByIdAsync(Guid id, Guid? userId = null, string? role = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> GetUpcomingByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> GetUpcomingByProviderAsync(Guid providerId, CancellationToken cancellationToken = default);
}