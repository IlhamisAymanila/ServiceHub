using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Bookings.Queries;

/// <summary>
/// Get bookings query with filtering and pagination
/// </summary>
public record GetBookingsQuery(
    string? Status = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<BookingDto>>;