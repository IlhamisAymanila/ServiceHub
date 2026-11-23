using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Bookings.Commands;

/// <summary>
/// Reject booking command (Provider only)
/// </summary>
public record RejectBookingCommand(Guid Id, string? Reason = null) : IRequest<BookingDto>;