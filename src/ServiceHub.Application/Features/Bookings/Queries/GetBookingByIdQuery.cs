using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Bookings.Queries;

/// <summary>
/// Get booking by ID query
/// </summary>
public record GetBookingByIdQuery(Guid Id) : IRequest<BookingDto?>;