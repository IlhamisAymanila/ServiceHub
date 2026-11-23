using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Bookings.Commands;

namespace ServiceHub.Application.Features.Bookings.Handlers;

/// <summary>
/// Handler for CreateBookingCommand
/// </summary>
public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingDto>
{
    private readonly IBookingService _bookingService;
    private readonly ICurrentUserService _currentUserService;

    public CreateBookingCommandHandler(IBookingService bookingService, ICurrentUserService currentUserService)
    {
        _bookingService = bookingService;
        _currentUserService = currentUserService;
    }

    public async Task<BookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var customerId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        
        var createRequest = new CreateBookingRequest(
            request.ServiceId,
            request.BookingDate,
            request.StartTime,
            request.CustomerNotes
        );

        return await _bookingService.CreateAsync(createRequest, customerId, cancellationToken);
    }
}