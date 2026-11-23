using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Availability.Commands;

/// <summary>
/// Update availability command
/// </summary>
public record UpdateAvailabilityCommand(
    Guid Id,
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime,
    bool IsActive
) : IRequest<AvailabilityDto>;