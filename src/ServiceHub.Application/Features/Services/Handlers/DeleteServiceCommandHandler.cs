using MediatR;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Services.Commands;

namespace ServiceHub.Application.Features.Services.Handlers;

/// <summary>
/// Handler for DeleteServiceCommand
/// </summary>
public class DeleteServiceCommandHandler : IRequestHandler<DeleteServiceCommand, Unit>
{
    private readonly IServiceService _serviceService;
    private readonly ICurrentUserService _currentUserService;

    public DeleteServiceCommandHandler(IServiceService serviceService, ICurrentUserService currentUserService)
    {
        _serviceService = serviceService;
        _currentUserService = currentUserService;
    }

    public async Task<Unit> Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        await _serviceService.DeleteAsync(request.Id, providerId, cancellationToken);
        return Unit.Value;
    }
}