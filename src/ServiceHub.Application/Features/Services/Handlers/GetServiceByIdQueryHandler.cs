using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Services.Queries;

namespace ServiceHub.Application.Features.Services.Handlers;

/// <summary>
/// Handler for GetServiceByIdQuery
/// </summary>
public class GetServiceByIdQueryHandler : IRequestHandler<GetServiceByIdQuery, ServiceDto?>
{
    private readonly IServiceService _serviceService;

    public GetServiceByIdQueryHandler(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    public async Task<ServiceDto?> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
    {
        return await _serviceService.GetByIdAsync(request.Id, cancellationToken);
    }
}