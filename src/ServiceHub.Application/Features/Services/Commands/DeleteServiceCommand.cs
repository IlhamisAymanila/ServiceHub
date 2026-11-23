using MediatR;

namespace ServiceHub.Application.Features.Services.Commands;

/// <summary>
/// Delete service command
/// </summary>
public record DeleteServiceCommand(Guid Id) : IRequest<Unit>;