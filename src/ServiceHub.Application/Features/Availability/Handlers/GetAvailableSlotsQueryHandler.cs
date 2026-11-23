using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Availability.Queries;

namespace ServiceHub.Application.Features.Availability.Handlers;

/// <summary>
/// Handler for GetAvailableSlotsQuery
/// </summary>
public class GetAvailableSlotsQueryHandler : IRequestHandler<GetAvailableSlotsQuery, AvailableSlotsDto>
{
    private readonly IAvailabilityService _availabilityService;

    public GetAvailableSlotsQueryHandler(IAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    public async Task<AvailableSlotsDto> Handle(GetAvailableSlotsQuery request, CancellationToken cancellationToken)
    {
        return await _availabilityService.GetAvailableSlotsAsync(request.ServiceId, request.Date, cancellationToken);
    }
}