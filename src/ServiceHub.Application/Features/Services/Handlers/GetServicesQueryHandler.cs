using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Services.Queries;

namespace ServiceHub.Application.Features.Services.Handlers;

/// <summary>
/// Handler for GetServicesQuery
/// </summary>
public class GetServicesQueryHandler : IRequestHandler<GetServicesQuery, PagedResult<ServiceDto>>
{
    private readonly IServiceService _serviceService;

    public GetServicesQueryHandler(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    public async Task<PagedResult<ServiceDto>> Handle(GetServicesQuery request, CancellationToken cancellationToken)
    {
        return await _serviceService.GetAllAsync(
            request.Category,
            request.MinPrice,
            request.MaxPrice,
            request.SearchTerm,
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}