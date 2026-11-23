using MediatR;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Application.Features.Services.Commands;

namespace ServiceHub.Application.Features.Services.Handlers;

/// <summary>
/// Handler for CreateServiceCommand
/// </summary>
public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, ServiceDto>
{
    private readonly IServiceService _serviceService;
    private readonly ICurrentUserService _currentUserService;

    public CreateServiceCommandHandler(IServiceService serviceService, ICurrentUserService currentUserService)
    {
        _serviceService = serviceService;
        _currentUserService = currentUserService;
    }

    public async Task<ServiceDto> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");
        
        var createRequest = new CreateServiceRequest(
            request.Name,
            request.Description,
            request.Category,
            request.Price,
            request.DurationMinutes,
            request.ImageUrl
        );

        return await _serviceService.CreateAsync(createRequest, providerId, cancellationToken);
    }
}