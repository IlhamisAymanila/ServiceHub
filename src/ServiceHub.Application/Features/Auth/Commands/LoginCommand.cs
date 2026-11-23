using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Auth.Commands;

/// <summary>
/// Login command
/// </summary>
public record LoginCommand(
    string Email,
    string Password
) : IRequest<AuthResponse>;