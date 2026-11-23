using AutoMapper;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Interfaces;
using ServiceHub.Infrastructure.Authentication;

namespace ServiceHub.Infrastructure.Services;

/// <summary>
/// Service management implementation
/// </summary>
public class ServiceService : IServiceService
{
    private readonly IServiceRepository _serviceRepository;
    private readonly IServiceProviderRepository _providerRepository;
    private readonly IMapper _mapper;

    public ServiceService(
        IServiceRepository serviceRepository,
        IServiceProviderRepository providerRepository,
        IMapper mapper)
    {
        _serviceRepository = serviceRepository;
        _providerRepository = providerRepository;
        _mapper = mapper;
    }

    public async Task<ServiceDto> CreateAsync(CreateServiceRequest request, Guid providerId, CancellationToken cancellationToken = default)
    {
        var provider = await _providerRepository.GetByIdAsync(providerId, cancellationToken);
        if (provider == null)
        {
            throw new InvalidOperationException("Provider not found");
        }

        var service = new Service
        {
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            Price = request.Price,
            DurationMinutes = request.DurationMinutes,
            ImageUrl = request.ImageUrl,
            ProviderId = providerId,
            IsActive = true
        };

        service = await _serviceRepository.AddAsync(service, cancellationToken);
        
        // Reload with provider for DTO mapping
        service = await _serviceRepository.GetByIdAsync(service.Id, cancellationToken) ?? service;
        return MapToDto(service);
    }

    public async Task<ServiceDto> UpdateAsync(UpdateServiceRequest request, Guid providerId, CancellationToken cancellationToken = default)
    {
        var service = await _serviceRepository.GetByIdAsync(request.Id, cancellationToken);
        if (service == null)
        {
            throw new InvalidOperationException("Service not found");
        }

        if (service.ProviderId != providerId)
        {
            throw new UnauthorizedAccessException("You can only update your own services");
        }

        service.Name = request.Name;
        service.Description = request.Description;
        service.Category = request.Category;
        service.Price = request.Price;
        service.DurationMinutes = request.DurationMinutes;
        service.IsActive = request.IsActive;
        service.ImageUrl = request.ImageUrl;

        await _serviceRepository.UpdateAsync(service, cancellationToken);
        return MapToDto(service);
    }

    public async Task DeleteAsync(Guid id, Guid providerId, CancellationToken cancellationToken = default)
    {
        var service = await _serviceRepository.GetByIdAsync(id, cancellationToken);
        if (service == null)
        {
            throw new InvalidOperationException("Service not found");
        }

        if (service.ProviderId != providerId)
        {
            throw new UnauthorizedAccessException("You can only delete your own services");
        }

        await _serviceRepository.DeleteAsync(service, cancellationToken);
    }

    public async Task<PagedResult<ServiceDto>> GetAllAsync(
        string? category = null, 
        decimal? minPrice = null, 
        decimal? maxPrice = null, 
        string? searchTerm = null,
        int page = 1, 
        int pageSize = 10, 
        CancellationToken cancellationToken = default)
    {
        var services = await _serviceRepository.SearchAsync(category, minPrice, maxPrice, cancellationToken);
        
        // Apply search term filter in memory (or could be done in repository)
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            services = services.Where(s => 
                s.Name.ToLower().Contains(term) ||
                s.Description.ToLower().Contains(term) ||
                s.Category.ToLower().Contains(term) ||
                s.Provider.BusinessName.ToLower().Contains(term)
            ).ToList();
        }

        var totalCount = services.Count;
        var items = services
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToDto)
            .ToList();

        return new PagedResult<ServiceDto>(items, totalCount, page, pageSize);
    }

    public async Task<ServiceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var service = await _serviceRepository.GetByIdAsync(id, cancellationToken);
        return service != null ? MapToDto(service) : null;
    }

    public async Task<IReadOnlyList<ServiceDto>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        var services = await _serviceRepository.GetByProviderIdAsync(providerId, cancellationToken);
        return services.Select(MapToDto).ToList();
    }

    private ServiceDto MapToDto(Service service)
    {
        return new ServiceDto(
            service.Id,
            service.Name,
            service.Description,
            service.Category,
            service.Price,
            service.DurationMinutes,
            service.IsActive,
            service.ImageUrl,
            service.ProviderId,
            service.Provider?.BusinessName ?? "Unknown",
            service.CreatedAt
        );
    }
}