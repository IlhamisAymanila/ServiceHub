using MediatR;

namespace ServiceHub.Application.Features.Availability.Commands;

/// <summary>
/// Delete availability command
/// </summary>
public record DeleteAvailabilityCommand(Guid Id) : IRequest<Unit>;