using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Common.Interfaces;

/// <summary>
/// Provider management interface
/// </summary>
public interface IProviderService
{
    Task<ProviderDto> UpdateAsync(UpdateProviderRequest request, Guid userId, CancellationToken cancellationToken = default);
    Task<PagedResult<ProviderDto>> GetAllAsync(
        string? searchTerm = null,
        string? city = null,
        bool? isVerified = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
    Task<ProviderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}