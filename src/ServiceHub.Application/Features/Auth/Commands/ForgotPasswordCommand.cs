using MediatR;

namespace ServiceHub.Application.Features.Auth.Commands;

/// <summary>
/// Command to request a password reset. Only requires the user's email.
/// </summary>
public record ForgotPasswordCommand(string Email) : IRequest;