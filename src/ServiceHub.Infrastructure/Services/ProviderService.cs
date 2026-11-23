using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Interfaces;

namespace ServiceHub.Infrastructure.Services;

/// <summary>
/// Provider management implementation
/// </summary>
public class ProviderService : IProviderService
{
    private readonly IServiceProviderRepository _providerRepository;
    private readonly IUserRepository _userRepository;

    public ProviderService(
        IServiceProviderRepository providerRepository,
        IUserRepository userRepository)
    {
        _providerRepository = providerRepository;
        _userRepository = userRepository;
    }

    public async Task<ProviderDto> UpdateAsync(UpdateProviderRequest request, Guid userId, CancellationToken cancellationToken = default)
    {
        var provider = await _providerRepository.GetByUserIdAsync(userId, cancellationToken);
        if (provider == null)
        {
            throw new InvalidOperationException("Provider profile not found");
        }

        provider.BusinessName = request.BusinessName;
        provider.Description = request.Description;
        provider.Address = request.Address;
        provider.City = request.City;
        provider.PostalCode = request.PostalCode;
        provider.BusinessPhone = request.BusinessPhone;
        provider.WebsiteUrl = request.WebsiteUrl;

        await _providerRepository.UpdateAsync(provider, cancellationToken);
        return MapToDto(provider);
    }

    public async Task<PagedResult<ProviderDto>> GetAllAsync(
        string? searchTerm = null,
        string? city = null,
        bool? isVerified = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var providers = await _providerRepository.GetVerifiedProvidersAsync(cancellationToken);
        
        var query = providers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(p => 
                p.BusinessName.ToLower().Contains(term) ||
                (p.Description != null && p.Description.ToLower().Contains(term)) ||
                p.Email.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(p => p.City != null && p.City.ToLower() == city.ToLower());
        }

        if (isVerified.HasValue)
        {
            query = query.Where(p => p.IsVerified == isVerified.Value);
        }

        var totalCount = query.Count();
        var items = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToDto)
            .ToList();

        return new PagedResult<ProviderDto>(items, totalCount, page, pageSize);
    }

    public async Task<ProviderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var provider = await _providerRepository.GetByIdAsync(id, cancellationToken);
        return provider != null ? MapToDto(provider) : null;
    }

    private static ProviderDto MapToDto(ServiceProvider provider)
    {
        return new ProviderDto(
            provider.Id,
            provider.Email,
            provider.FirstName,
            provider.LastName,
            provider.PhoneNumber,
            provider.BusinessName,
            provider.Description,
            provider.Address,
            provider.City,
            provider.PostalCode,
            provider.BusinessPhone,
            provider.WebsiteUrl,
            provider.IsVerified,
            provider.AverageRating,
            provider.ReviewCount
        );
    }
}