using MediatR;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Availability.Commands;

namespace ServiceHub.Application.Features.Availability.Handlers;

/// <summary>
/// Handler for DeleteAvailabilityCommand
/// </summary>
public class DeleteAvailabilityCommandHandler : IRequestHandler<DeleteAvailabilityCommand, Unit>
{
    private readonly IAvailabilityService _availabilityService;
    private readonly ICurrentUserService _currentUserService;

    public DeleteAvailabilityCommandHandler(IAvailabilityService availabilityService, ICurrentUserService currentUserService)
    {
        _availabilityService = availabilityService;
        _currentUserService = currentUserService;
    }

    public async Task<Unit> Handle(DeleteAvailabilityCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        await _availabilityService.DeleteAsync(request.Id, providerId, cancellationToken);
        return Unit.Value;
    }
}