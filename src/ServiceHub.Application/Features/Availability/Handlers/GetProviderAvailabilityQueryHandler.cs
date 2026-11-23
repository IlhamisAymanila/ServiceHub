using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Availability.Queries;

namespace ServiceHub.Application.Features.Availability.Handlers;

/// <summary>
/// Handler for GetProviderAvailabilityQuery
/// </summary>
public class GetProviderAvailabilityQueryHandler : IRequestHandler<GetProviderAvailabilityQuery, IReadOnlyList<AvailabilityDto>>
{
    private readonly IAvailabilityService _availabilityService;

    public GetProviderAvailabilityQueryHandler(IAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    public async Task<IReadOnlyList<AvailabilityDto>> Handle(GetProviderAvailabilityQuery request, CancellationToken cancellationToken)
    {
        return await _availabilityService.GetByProviderIdAsync(request.ProviderId, cancellationToken);
    }
}