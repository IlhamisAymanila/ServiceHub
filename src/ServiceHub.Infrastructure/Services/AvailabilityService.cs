using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;
using ServiceHub.Domain.Interfaces;

namespace ServiceHub.Infrastructure.Services;

public class AvailabilityService : IAvailabilityService
{
    private readonly IAvailabilityRepository _availabilityRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IServiceProviderRepository _providerRepository;
    private readonly IBookingRepository _bookingRepository;

    public AvailabilityService(
        IAvailabilityRepository availabilityRepository,
        IServiceRepository serviceRepository,
        IServiceProviderRepository providerRepository,
        IBookingRepository bookingRepository)
    {
        _availabilityRepository = availabilityRepository;
        _serviceRepository = serviceRepository;
        _providerRepository = providerRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<AvailabilityDto> CreateAsync(CreateAvailabilityRequest request, Guid providerId, CancellationToken cancellationToken = default)
    {
        var provider = await _providerRepository.GetByIdAsync(providerId, cancellationToken);
        if (provider == null) throw new InvalidOperationException("Provider not found");

        var hasOverlap = await _availabilityRepository.HasOverlappingAvailabilityAsync(
            providerId, request.DayOfWeek, request.StartTime, request.EndTime, cancellationToken: cancellationToken);
        if (hasOverlap) throw new InvalidOperationException("Availability overlaps with existing schedule for this day");

        var availability = new Availability
        {
            ProviderId = providerId,
            DayOfWeek = request.DayOfWeek,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            IsActive = true
        };

        availability = await _availabilityRepository.AddAsync(availability, cancellationToken);
        return MapToDto(availability);
    }

    public async Task<AvailabilityDto> UpdateAsync(UpdateAvailabilityRequest request, Guid providerId, CancellationToken cancellationToken = default)
    {
        var availability = await _availabilityRepository.GetByIdAsync(request.Id, cancellationToken);
        if (availability == null) throw new InvalidOperationException("Availability not found");
        if (availability.ProviderId != providerId) throw new UnauthorizedAccessException("You can only update your own availability");

        var hasOverlap = await _availabilityRepository.HasOverlappingAvailabilityAsync(
            providerId, request.DayOfWeek, request.StartTime, request.EndTime, request.Id, cancellationToken);
        if (hasOverlap) throw new InvalidOperationException("Availability overlaps with existing schedule for this day");

        availability.DayOfWeek = request.DayOfWeek;
        availability.StartTime = request.StartTime;
        availability.EndTime = request.EndTime;
        availability.IsActive = request.IsActive;

        await _availabilityRepository.UpdateAsync(availability, cancellationToken);
        return MapToDto(availability);
    }

    public async Task DeleteAsync(Guid id, Guid providerId, CancellationToken cancellationToken = default)
    {
        var availability = await _availabilityRepository.GetByIdAsync(id, cancellationToken);
        if (availability == null) throw new InvalidOperationException("Availability not found");
        if (availability.ProviderId != providerId) throw new UnauthorizedAccessException("You can only delete your own availability");
        await _availabilityRepository.DeleteAsync(availability, cancellationToken);
    }

    public async Task<IReadOnlyList<AvailabilityDto>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        var availabilities = await _availabilityRepository.GetByProviderIdAsync(providerId, cancellationToken);
        return availabilities.Select(MapToDto).ToList();
    }

    public async Task<AvailableSlotsDto> GetAvailableSlotsAsync(Guid serviceId, DateTime date, CancellationToken cancellationToken = default)
    {
        var service = await _serviceRepository.GetByIdAsync(serviceId, cancellationToken);
        if (service == null) throw new InvalidOperationException("Service not found");

        var dayOfWeek = date.DayOfWeek;
        var availabilities = await _availabilityRepository.GetActiveByProviderIdAsync(service.ProviderId, cancellationToken);
        var dayAvailabilities = availabilities.Where(a => a.DayOfWeek == dayOfWeek && a.IsActive).ToList();

        var bookings = await _bookingRepository.GetByProviderAndDateAsync(service.ProviderId, date, cancellationToken);
        var confirmedBookings = bookings.Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Rejected).ToList();

        var slots = new List<TimeSlotDto>();

        foreach (var availability in dayAvailabilities)
        {
            var currentTime = availability.StartTime;
            while (currentTime.Add(TimeSpan.FromMinutes(service.DurationMinutes)) <= availability.EndTime)
            {
                var slotEnd = currentTime.Add(TimeSpan.FromMinutes(service.DurationMinutes));
                var isBooked = confirmedBookings.Any(b => b.OverlapsWith(date, currentTime, slotEnd));
                
                slots.Add(new TimeSlotDto(date, currentTime, slotEnd, !isBooked));
                currentTime = slotEnd;
            }
        }

        return new AvailableSlotsDto(
            service.Id, service.Name, service.DurationMinutes, date,
            slots.OrderBy(s => s.StartTime).ToList()
        );
    }

    private static AvailabilityDto MapToDto(Availability availability)
    {
        return new AvailabilityDto(
            availability.Id, availability.ProviderId, availability.DayOfWeek,
            availability.StartTime, availability.EndTime, availability.IsActive
        );
    }
}