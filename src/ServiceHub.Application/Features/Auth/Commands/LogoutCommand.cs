using MediatR;

namespace ServiceHub.Application.Features.Auth.Commands;

/// <summary>
/// Logout command
/// </summary>
public record LogoutCommand : IRequest;