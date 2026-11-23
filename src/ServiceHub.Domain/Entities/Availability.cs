using ServiceHub.Domain.Common;

namespace ServiceHub.Domain.Entities;

/// <summary>
/// Provider's weekly recurring availability schedule
/// </summary>
public class Availability : BaseEntity
{
    /// <summary>
    /// Day of week (0 = Sunday, 1 = Monday, ..., 6 = Saturday)
    /// </summary>
    public DayOfWeek DayOfWeek { get; set; }
    
    /// <summary>
    /// Start time of availability (e.g., 09:00)
    /// </summary>
    public TimeSpan StartTime { get; set; }
    
    /// <summary>
    /// End time of availability (e.g., 17:00)
    /// </summary>
    public TimeSpan EndTime { get; set; }
    
    /// <summary>
    /// Whether this availability slot is active
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    // Foreign key
    public Guid ProviderId { get; set; }
    
    // Navigation property
    public ServiceProvider Provider { get; set; } = null!;
}