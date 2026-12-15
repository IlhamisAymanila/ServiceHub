using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Bookings.Queries;

namespace ServiceHub.Application.Features.Bookings.Handlers;

/// <summary>
/// Handler for GetBookingByIdQuery
/// </summary>
public class GetBookingByIdQueryHandler : IRequestHandler<GetBookingByIdQuery, BookingDto?>
{
    private readonly IBookingService _bookingService;
    private readonly ICurrentUserService _currentUserService;

    public GetBookingByIdQueryHandler(IBookingService bookingService, ICurrentUserService currentUserService)
    {
        _bookingService = bookingService;
        _currentUserService = currentUserService;
    }

    public async Task<BookingDto?> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        var role = _currentUserService.Role;
        return await _bookingService.GetByIdAsync(request.Id, userId, role, cancellationToken);
    }
}