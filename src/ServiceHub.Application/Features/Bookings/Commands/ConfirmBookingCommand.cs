using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Bookings.Commands;

/// <summary>
/// Confirm booking command (Provider only)
/// </summary>
public record ConfirmBookingCommand(Guid Id) : IRequest<BookingDto>;