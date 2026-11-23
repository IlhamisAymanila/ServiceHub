using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Services.Queries;

namespace ServiceHub.Application.Features.Services.Handlers;

/// <summary>
/// Handler for GetServicesByProviderQuery
/// </summary>
public class GetServicesByProviderQueryHandler : IRequestHandler<GetServicesByProviderQuery, IReadOnlyList<ServiceDto>>
{
    private readonly IServiceService _serviceService;

    public GetServicesByProviderQueryHandler(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    public async Task<IReadOnlyList<ServiceDto>> Handle(GetServicesByProviderQuery request, CancellationToken cancellationToken)
    {
        return await _serviceService.GetByProviderIdAsync(request.ProviderId, cancellationToken);
    }
}