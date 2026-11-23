using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Bookings.Commands;

/// <summary>
/// Cancel booking command (Customer or Provider)
/// </summary>
public record CancelBookingCommand(Guid Id, string? Reason = null) : IRequest<BookingDto>;