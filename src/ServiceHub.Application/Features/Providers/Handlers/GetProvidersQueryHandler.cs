using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Providers.Queries;

namespace ServiceHub.Application.Features.Providers.Handlers;

/// <summary>
/// Handler for GetProvidersQuery
/// </summary>
public class GetProvidersQueryHandler : IRequestHandler<GetProvidersQuery, PagedResult<ProviderDto>>
{
    private readonly IProviderService _providerService;

    public GetProvidersQueryHandler(IProviderService providerService)
    {
        _providerService = providerService;
    }

    public async Task<PagedResult<ProviderDto>> Handle(GetProvidersQuery request, CancellationToken cancellationToken)
    {
        return await _providerService.GetAllAsync(
            request.SearchTerm,
            request.City,
            request.IsVerified,
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}