namespace ServiceHub.Domain.Enums;

/// <summary>
/// Booking status workflow states
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Booking requested, awaiting provider confirmation
    /// </summary>
    Pending = 1,
    
    /// <summary>
    /// Provider confirmed the booking
    /// </summary>
    Confirmed = 2,
    
    /// <summary>
    /// Provider rejected the booking request
    /// </summary>
    Rejected = 3,
    
    /// <summary>
    /// Booking cancelled by customer or provider
    /// </summary>
    Cancelled = 4,
    
    /// <summary>
    /// Service completed successfully
    /// </summary>
    Completed = 5
}