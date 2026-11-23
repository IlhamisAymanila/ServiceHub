using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Services.Commands;

namespace ServiceHub.Application.Features.Services.Handlers;

/// <summary>
/// Handler for UpdateServiceCommand
/// </summary>
public class UpdateServiceCommandHandler : IRequestHandler<UpdateServiceCommand, ServiceDto>
{
    private readonly IServiceService _serviceService;
    private readonly ICurrentUserService _currentUserService;

    public UpdateServiceCommandHandler(IServiceService serviceService, ICurrentUserService currentUserService)
    {
        _serviceService = serviceService;
        _currentUserService = currentUserService;
    }

    public async Task<ServiceDto> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        
        var updateRequest = new UpdateServiceRequest(
            request.Id,
            request.Name,
            request.Description,
            request.Category,
            request.Price,
            request.DurationMinutes,
            request.IsActive,
            request.ImageUrl
        );

        return await _serviceService.UpdateAsync(updateRequest, providerId, cancellationToken);
    }
}