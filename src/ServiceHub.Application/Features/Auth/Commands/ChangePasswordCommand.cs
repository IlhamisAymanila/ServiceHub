using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Auth.Commands;

/// <summary>
/// Change password command
/// </summary>
public record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword
) : IRequest;