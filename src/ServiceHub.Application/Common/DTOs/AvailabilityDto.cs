namespace ServiceHub.Application.Common.DTOs;

/// <summary>
/// Availability DTO
/// </summary>
public record AvailabilityDto(
    Guid Id,
    Guid ProviderId,
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime,
    bool IsActive
);

/// <summary>
/// Create availability request DTO
/// </summary>
public record CreateAvailabilityRequest(
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime
);

/// <summary>
/// Update availability request DTO
/// </summary>
public record UpdateAvailabilityRequest(
    Guid Id,
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime,
    bool IsActive
);

/// <summary>
/// Time slot DTO for available booking slots
/// </summary>
public record TimeSlotDto(
    DateTime Date,
    TimeSpan StartTime,
    TimeSpan EndTime,
    bool IsAvailable
);

/// <summary>
/// Available slots query result
/// </summary>
public record AvailableSlotsDto(
    Guid ServiceId,
    string ServiceName,
    int DurationMinutes,
    DateTime Date,
    IReadOnlyList<TimeSlotDto> Slots
);