using ServiceHub.Domain.Common;

namespace ServiceHub.Domain.Entities;

/// <summary>
/// Service provider entity - inherits from User (TPT)
/// </summary>
public class ServiceProvider : User
{
    /// <summary>
    /// Business name of the provider
    /// </summary>
    public string BusinessName { get; set; } = string.Empty;
    
    /// <summary>
    /// Business description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Business address
    /// </summary>
    public string? Address { get; set; }
    
    /// <summary>
    /// Business city
    /// </summary>
    public string? City { get; set; }
    
    /// <summary>
    /// Business postal code
    /// </summary>
    public string? PostalCode { get; set; }
    
    /// <summary>
    /// Business phone
    /// </summary>
    public string? BusinessPhone { get; set; }
    
    /// <summary>
    /// Website URL
    /// </summary>
    public string? WebsiteUrl { get; set; }
    
    /// <summary>
    /// Whether the provider is verified
    /// </summary>
    public bool IsVerified { get; set; } = false;
    
    /// <summary>
    /// Average rating (0-5)
    /// </summary>
    public decimal AverageRating { get; set; } = 0;
    
    /// <summary>
    /// Total number of reviews
    /// </summary>
    public int ReviewCount { get; set; } = 0;
    
    // Navigation properties
    public ICollection<Service> Services { get; set; } = new List<Service>();
    public ICollection<Availability> Availabilities { get; set; } = new List<Availability>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}