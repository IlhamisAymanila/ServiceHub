using MediatR;

namespace ServiceHub.Application.Features.Auth.Commands;

/// <summary>
/// Deactivate account command
/// </summary>
public record DeactivateAccountCommand(
    string Password
) : IRequest;