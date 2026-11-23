namespace ServiceHub.Application.Common.DTOs;

/// <summary>
/// Booking DTO
/// </summary>
public record BookingDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    Guid ProviderId,
    string ProviderName,
    Guid ServiceId,
    string ServiceName,
    DateTime BookingDate,
    TimeSpan StartTime,
    TimeSpan EndTime,
    string Status,
    decimal TotalPrice,
    string? CustomerNotes,
    string? ProviderNotes,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

/// <summary>
/// Create booking request DTO
/// </summary>
public record CreateBookingRequest(
    Guid ServiceId,
    DateTime BookingDate,
    TimeSpan StartTime,
    string? CustomerNotes
);

/// <summary>
/// Update booking status request DTO
/// </summary>
public record UpdateBookingStatusRequest(
    Guid Id,
    string Status
);

/// <summary>
/// Booking filter/query parameters
/// </summary>
public record BookingFilter(
    string? Status = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    int Page = 1,
    int PageSize = 10
);