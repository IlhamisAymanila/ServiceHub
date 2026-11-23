using ServiceHub.Domain.Common;

namespace ServiceHub.Domain.Entities;

/// <summary>
/// Service offered by a provider
/// </summary>
public class Service : BaseEntity
{
    /// <summary>
    /// Service name
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Service description
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Service category (e.g., "Haircut", "Massage", "Consultation")
    /// </summary>
    public string Category { get; set; } = string.Empty;
    
    /// <summary>
    /// Price in decimal
    /// </summary>
    public decimal Price { get; set; }
    
    /// <summary>
    /// Duration in minutes
    /// </summary>
    public int DurationMinutes { get; set; }
    
    /// <summary>
    /// Whether the service is currently active/available for booking
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Image URL for the service
    /// </summary>
    public string? ImageUrl { get; set; }
    
    // Foreign key
    public Guid ProviderId { get; set; }
    
    // Navigation properties
    public ServiceProvider Provider { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}