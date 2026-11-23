using ServiceHub.Domain.Common;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Domain.Entities;

/// <summary>
    /// Booking/appointment entity with status workflow
    /// </summary>
public class Booking : BaseEntity
{
    /// <summary>
    /// Booking date
    /// </summary>
    public DateTime BookingDate { get; set; }
    
    /// <summary>
    /// Start time of the appointment
    /// </summary>
    public TimeSpan StartTime { get; set; }
    
    /// <summary>
    /// End time of the appointment
    /// </summary>
    public TimeSpan EndTime { get; set; }
    
    /// <summary>
    /// Current booking status
    /// </summary>
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    
    /// <summary>
    /// Total price for this booking
    /// </summary>
    public decimal TotalPrice { get; set; }
    
    /// <summary>
    /// Customer notes
    /// </summary>
    public string? CustomerNotes { get; set; }
    
    /// <summary>
    /// Provider notes
    /// </summary>
    public string? ProviderNotes { get; set; }
    
    /// <summary>
    /// Cancellation reason (if cancelled)
    /// </summary>
    public string? CancellationReason { get; set; }
    
    /// <summary>
    /// Who cancelled the booking
    /// </summary>
    public string? CancelledBy { get; set; }
    
    // Foreign keys
    public Guid CustomerId { get; set; }
    public Guid ProviderId { get; set; }
    public Guid ServiceId { get; set; }
    
    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public ServiceProvider Provider { get; set; } = null!;
    public Service Service { get; set; } = null!;
    
    /// <summary>
    /// Checks if booking can be confirmed (only from Pending)
    /// </summary>
    public bool CanConfirm => Status == BookingStatus.Pending;
    
    /// <summary>
    /// Checks if booking can be rejected (only from Pending)
    /// </summary>
    public bool CanReject => Status == BookingStatus.Pending;
    
    /// <summary>
    /// Checks if booking can be cancelled (from Pending or Confirmed)
    /// </summary>
    public bool CanCancel => Status == BookingStatus.Pending || Status == BookingStatus.Confirmed;
    
    /// <summary>
    /// Checks if booking can be completed (only from Confirmed)
    /// </summary>
    public bool CanComplete => Status == BookingStatus.Confirmed;
    
    /// <summary>
    /// Confirms the booking
    /// </summary>
    public void Confirm()
    {
        if (!CanConfirm)
            throw new InvalidOperationException($"Cannot confirm booking with status {Status}");
        
        Status = BookingStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Rejects the booking
    /// </summary>
    public void Reject(string? reason = null)
    {
        if (!CanReject)
            throw new InvalidOperationException($"Cannot reject booking with status {Status}");
        
        Status = BookingStatus.Rejected;
        ProviderNotes = reason;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Cancels the booking
    /// </summary>
    public void Cancel(string? reason = null, string? cancelledBy = null)
    {
        if (!CanCancel)
            throw new InvalidOperationException($"Cannot cancel booking with status {Status}");
        
        Status = BookingStatus.Cancelled;
        CancellationReason = reason;
        CancelledBy = cancelledBy;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Marks the booking as completed
    /// </summary>
    public void Complete()
    {
        if (!CanComplete)
            throw new InvalidOperationException($"Cannot complete booking with status {Status}");
        
        Status = BookingStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Checks if this booking overlaps with another time range
    /// </summary>
    public bool OverlapsWith(DateTime date, TimeSpan start, TimeSpan end)
    {
        if (BookingDate.Date != date.Date) return false;
        if (Status == BookingStatus.Cancelled || Status == BookingStatus.Rejected) return false;
        
        return StartTime < end && EndTime > start;
    }
}