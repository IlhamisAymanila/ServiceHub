using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Availability.Commands;

namespace ServiceHub.Application.Features.Availability.Handlers;

/// <summary>
/// Handler for CreateAvailabilityCommand
/// </summary>
public class CreateAvailabilityCommandHandler : IRequestHandler<CreateAvailabilityCommand, AvailabilityDto>
{
    private readonly IAvailabilityService _availabilityService;
    private readonly ICurrentUserService _currentUserService;

    public CreateAvailabilityCommandHandler(IAvailabilityService availabilityService, ICurrentUserService currentUserService)
    {
        _availabilityService = availabilityService;
        _currentUserService = currentUserService;
    }

    public async Task<AvailabilityDto> Handle(CreateAvailabilityCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        
        var createRequest = new CreateAvailabilityRequest(
            request.DayOfWeek,
            request.StartTime,
            request.EndTime
        );

        return await _availabilityService.CreateAsync(createRequest, providerId, cancellationToken);
    }
}