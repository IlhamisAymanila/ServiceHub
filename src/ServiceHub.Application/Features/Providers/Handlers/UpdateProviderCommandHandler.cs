using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Providers.Commands;

namespace ServiceHub.Application.Features.Providers.Handlers;

/// <summary>
/// Handler for UpdateProviderCommand
/// </summary>
public class UpdateProviderCommandHandler : IRequestHandler<UpdateProviderCommand, ProviderDto>
{
    private readonly IProviderService _providerService;
    private readonly ICurrentUserService _currentUserService;

    public UpdateProviderCommandHandler(IProviderService providerService, ICurrentUserService currentUserService)
    {
        _providerService = providerService;
        _currentUserService = currentUserService;
    }

    public async Task<ProviderDto> Handle(UpdateProviderCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        
        var updateRequest = new UpdateProviderRequest(
            request.Id,
            request.BusinessName,
            request.Description,
            request.Address,
            request.City,
            request.PostalCode,
            request.BusinessPhone,
            request.WebsiteUrl,
            false // IsVerified - only admins can verify
        );

        return await _providerService.UpdateAsync(updateRequest, userId, cancellationToken);
    }
}