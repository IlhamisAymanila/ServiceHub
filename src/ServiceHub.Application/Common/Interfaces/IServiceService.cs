using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Common.Interfaces;

/// <summary>
/// Service management interface
/// </summary>
public interface IServiceService
{
    Task<ServiceDto> CreateAsync(CreateServiceRequest request, Guid providerId, CancellationToken cancellationToken = default);
    Task<ServiceDto> UpdateAsync(UpdateServiceRequest request, Guid providerId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, Guid providerId, CancellationToken cancellationToken = default);
    Task<PagedResult<ServiceDto>> GetAllAsync(
        string? category = null, 
        decimal? minPrice = null, 
        decimal? maxPrice = null, 
        string? searchTerm = null,
        int page = 1, 
        int pageSize = 10, 
        CancellationToken cancellationToken = default);
    Task<ServiceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceDto>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default);
}