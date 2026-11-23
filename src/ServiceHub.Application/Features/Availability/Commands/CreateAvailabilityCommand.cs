using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Availability.Commands;

/// <summary>
/// Create availability command
/// </summary>
public record CreateAvailabilityCommand(
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime
) : IRequest<AvailabilityDto>;