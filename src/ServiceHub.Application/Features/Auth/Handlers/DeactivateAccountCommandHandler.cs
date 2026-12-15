using MediatR;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Auth.Commands;

namespace ServiceHub.Application.Features.Auth.Handlers;

/// <summary>
/// Handler for DeactivateAccountCommand
/// </summary>
public class DeactivateAccountCommandHandler : IRequestHandler<DeactivateAccountCommand>
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUserService;

    public DeactivateAccountCommandHandler(
        IAuthService authService,
        ICurrentUserService currentUserService)
    {
        _authService = authService;
        _currentUserService = currentUserService;
    }

    public async Task Handle(DeactivateAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        await _authService.DeactivateAccountAsync(userId, request.Password, cancellationToken);
    }
}