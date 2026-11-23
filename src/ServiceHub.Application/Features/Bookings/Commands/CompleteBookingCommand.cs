using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Bookings.Commands;

/// <summary>
/// Complete booking command (Provider only)
/// </summary>
public record CompleteBookingCommand(Guid Id) : IRequest<BookingDto>;