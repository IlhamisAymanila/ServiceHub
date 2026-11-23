using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Availability.Commands;

namespace ServiceHub.Application.Features.Availability.Handlers;

/// <summary>
/// Handler for UpdateAvailabilityCommand
/// </summary>
public class UpdateAvailabilityCommandHandler : IRequestHandler<UpdateAvailabilityCommand, AvailabilityDto>
{
    private readonly IAvailabilityService _availabilityService;
    private readonly ICurrentUserService _currentUserService;

    public UpdateAvailabilityCommandHandler(IAvailabilityService availabilityService, ICurrentUserService currentUserService)
    {
        _availabilityService = availabilityService;
        _currentUserService = currentUserService;
    }

    public async Task<AvailabilityDto> Handle(UpdateAvailabilityCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        
        var updateRequest = new UpdateAvailabilityRequest(
            request.Id,
            request.DayOfWeek,
            request.StartTime,
            request.EndTime,
            request.IsActive
        );

        return await _availabilityService.UpdateAsync(updateRequest, providerId, cancellationToken);
    }
}