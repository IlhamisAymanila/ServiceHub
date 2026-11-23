using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Availability.Queries;

/// <summary>
/// Get provider availability query
/// </summary>
public record GetProviderAvailabilityQuery(Guid ProviderId) : IRequest<IReadOnlyList<AvailabilityDto>>;

/// <summary>
/// Get available slots for a service on a specific date
/// </summary>
public record GetAvailableSlotsQuery(Guid ServiceId, DateTime Date) : IRequest<AvailableSlotsDto>;