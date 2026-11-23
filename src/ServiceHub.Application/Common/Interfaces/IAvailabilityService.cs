using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Common.Interfaces;

/// <summary>
/// Availability management interface
/// </summary>
public interface IAvailabilityService
{
    Task<AvailabilityDto> CreateAsync(CreateAvailabilityRequest request, Guid providerId, CancellationToken cancellationToken = default);
    Task<AvailabilityDto> UpdateAsync(UpdateAvailabilityRequest request, Guid providerId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, Guid providerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AvailabilityDto>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default);
    Task<AvailableSlotsDto> GetAvailableSlotsAsync(Guid serviceId, DateTime date, CancellationToken cancellationToken = default);
}