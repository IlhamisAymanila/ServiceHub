using MediatR;

namespace ServiceHub.Application.Features.Auth.Commands;

/// <summary>
/// Command to reset a password using a valid reset token.
/// </summary>
public record ResetPasswordCommand(string Token, string NewPassword) : IRequest;