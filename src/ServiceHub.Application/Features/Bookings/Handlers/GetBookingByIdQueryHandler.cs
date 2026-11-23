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

    public GetBookingByIdQueryHandler(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    public async Task<BookingDto?> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
    {
        return await _bookingService.GetByIdAsync(request.Id, cancellationToken);
    }
}