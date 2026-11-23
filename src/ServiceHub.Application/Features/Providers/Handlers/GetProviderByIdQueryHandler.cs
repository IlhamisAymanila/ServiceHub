using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Providers.Queries;

namespace ServiceHub.Application.Features.Providers.Handlers;

/// <summary>
/// Handler for GetProviderByIdQuery
/// </summary>
public class GetProviderByIdQueryHandler : IRequestHandler<GetProviderByIdQuery, ProviderDto?>
{
    private readonly IProviderService _providerService;

    public GetProviderByIdQueryHandler(IProviderService providerService)
    {
        _providerService = providerService;
    }

    public async Task<ProviderDto?> Handle(GetProviderByIdQuery request, CancellationToken cancellationToken)
    {
        return await _providerService.GetByIdAsync(request.Id, cancellationToken);
    }
}