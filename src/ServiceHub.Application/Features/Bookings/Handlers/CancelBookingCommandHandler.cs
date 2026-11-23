using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Bookings.Commands;

namespace ServiceHub.Application.Features.Bookings.Handlers;

/// <summary>
/// Handler for CancelBookingCommand
/// </summary>
public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand, BookingDto>
{
    private readonly IBookingService _bookingService;
    private readonly ICurrentUserService _currentUserService;

    public CancelBookingCommandHandler(IBookingService bookingService, ICurrentUserService currentUserService)
    {
        _bookingService = bookingService;
        _currentUserService = currentUserService;
    }

    public async Task<BookingDto> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        return await _bookingService.CancelAsync(request.Id, userId, request.Reason, cancellationToken);
    }
}