using ServiceHub.Domain.Common;

namespace ServiceHub.Domain.Entities;

/// <summary>
/// Customer entity - inherits from User (TPT)
/// </summary>
public class Customer : User
{
    /// <summary>
    /// Customer's address
    /// </summary>
    public string? Address { get; set; }
    
    /// <summary>
    /// Customer's city
    /// </summary>
    public string? City { get; set; }
    
    /// <summary>
    /// Customer's postal code
    /// </summary>
    public string? PostalCode { get; set; }
    
    /// <summary>
    /// Navigation property for bookings
    /// </summary>
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}