using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Bookings.Commands;

/// <summary>
/// Create booking command
/// </summary>
public record CreateBookingCommand(
    Guid ServiceId,
    DateTime BookingDate,
    TimeSpan StartTime,
    string? CustomerNotes
) : IRequest<BookingDto>;