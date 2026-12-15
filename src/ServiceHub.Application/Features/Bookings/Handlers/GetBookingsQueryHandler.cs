using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Bookings.Queries;

namespace ServiceHub.Application.Features.Bookings.Handlers;

/// <summary>
/// Handler for GetBookingsQuery
/// </summary>
public class GetBookingsQueryHandler : IRequestHandler<GetBookingsQuery, PagedResult<BookingDto>>
{
    private readonly IBookingService _bookingService;
    private readonly ICurrentUserService _currentUserService;

    public GetBookingsQueryHandler(IBookingService bookingService, ICurrentUserService currentUserService)
    {
        _bookingService = bookingService;
        _currentUserService = currentUserService;
    }

    public async Task<PagedResult<BookingDto>> Handle(GetBookingsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        var role = _currentUserService.Role;
        
        // For customers, only show their bookings
        // For providers, only show their bookings
        // For admins, show all bookings (we'll handle this in the service)
        
        return await _bookingService.GetAllAsync(
            userId,
            role,
            request.Status,
            request.FromDate,
            request.ToDate,
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}