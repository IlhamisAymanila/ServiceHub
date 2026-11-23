using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Bookings.Commands;

namespace ServiceHub.Application.Features.Bookings.Handlers;

/// <summary>
/// Handler for CompleteBookingCommand
/// </summary>
public class CompleteBookingCommandHandler : IRequestHandler<CompleteBookingCommand, BookingDto>
{
    private readonly IBookingService _bookingService;
    private readonly ICurrentUserService _currentUserService;

    public CompleteBookingCommandHandler(IBookingService bookingService, ICurrentUserService currentUserService)
    {
        _bookingService = bookingService;
        _currentUserService = currentUserService;
    }

    public async Task<BookingDto> Handle(CompleteBookingCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        return await _bookingService.CompleteAsync(request.Id, providerId, cancellationToken);
    }
}