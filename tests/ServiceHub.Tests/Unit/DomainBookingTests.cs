using NUnit.Framework;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Tests.Unit;

[TestFixture]
public class BookingEntityTests
{
    [Test]
    public void Booking_Confirm_ValidTransition_UpdatesStatus()
    {
        var booking = new Booking { Status = BookingStatus.Pending };
        booking.Confirm();
        Assert.That(booking.Status, Is.EqualTo(BookingStatus.Confirmed));
    }

    [Test]
    public void Booking_Confirm_InvalidTransition_ThrowsException()
    {
        var booking = new Booking { Status = BookingStatus.Confirmed };
        Assert.Throws<InvalidOperationException>(() => booking.Confirm());
    }

    [Test]
    public void Booking_Reject_ValidTransition_UpdatesStatus()
    {
        var booking = new Booking { Status = BookingStatus.Pending };
        booking.Reject("Not available");
        Assert.That(booking.Status, Is.EqualTo(BookingStatus.Rejected));
        Assert.That(booking.ProviderNotes, Is.EqualTo("Not available"));
    }

    [Test]
    public void Booking_Cancel_FromPending_UpdatesStatus()
    {
        var booking = new Booking { Status = BookingStatus.Pending };
        booking.Cancel("Customer cancelled", "Customer");
        Assert.That(booking.Status, Is.EqualTo(BookingStatus.Cancelled));
        Assert.That(booking.CancellationReason, Is.EqualTo("Customer cancelled"));
        Assert.That(booking.CancelledBy, Is.EqualTo("Customer"));
    }

    [Test]
    public void Booking_Cancel_FromConfirmed_UpdatesStatus()
    {
        var booking = new Booking { Status = BookingStatus.Confirmed };
        booking.Cancel("Provider cancelled", "Provider");
        Assert.That(booking.Status, Is.EqualTo(BookingStatus.Cancelled));
        Assert.That(booking.CancelledBy, Is.EqualTo("Provider"));
    }

    [Test]
    public void Booking_Cancel_FromCompleted_ThrowsException()
    {
        var booking = new Booking { Status = BookingStatus.Completed };
        Assert.Throws<InvalidOperationException>(() => booking.Cancel("Cannot cancel", "Customer"));
    }

    [Test]
    public void Booking_Complete_FromConfirmed_UpdatesStatus()
    {
        var booking = new Booking { Status = BookingStatus.Confirmed };
        booking.Complete();
        Assert.That(booking.Status, Is.EqualTo(BookingStatus.Completed));
    }

    [Test]
    public void Booking_Complete_FromPending_ThrowsException()
    {
        var booking = new Booking { Status = BookingStatus.Pending };
        Assert.Throws<InvalidOperationException>(() => booking.Complete());
    }

    [Test]
    public void Booking_OverlapsWith_SameTime_ReturnsTrue()
    {
        var booking = new Booking
        {
            BookingDate = DateTime.Today,
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            Status = BookingStatus.Confirmed
        };

        var result = booking.OverlapsWith(DateTime.Today, new TimeSpan(10, 30, 0), new TimeSpan(11, 30, 0));
        Assert.That(result, Is.True);
    }

    [Test]
    public void Booking_OverlapsWith_DifferentDate_ReturnsFalse()
    {
        var booking = new Booking
        {
            BookingDate = DateTime.Today,
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            Status = BookingStatus.Confirmed
        };

        var result = booking.OverlapsWith(DateTime.Today.AddDays(1), new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0));
        Assert.That(result, Is.False);
    }

    [Test]
    public void Booking_OverlapsWith_CancelledBooking_ReturnsFalse()
    {
        var booking = new Booking
        {
            BookingDate = DateTime.Today,
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            Status = BookingStatus.Cancelled
        };

        var result = booking.OverlapsWith(DateTime.Today, new TimeSpan(10, 30, 0), new TimeSpan(11, 30, 0));
        Assert.That(result, Is.False);
    }

    [Test]
    public void Booking_CanConfirm_OnlyFromPending()
    {
        var pendingBooking = new Booking { Status = BookingStatus.Pending };
        var confirmedBooking = new Booking { Status = BookingStatus.Confirmed };
        var rejectedBooking = new Booking { Status = BookingStatus.Rejected };

        Assert.That(pendingBooking.CanConfirm, Is.True);
        Assert.That(confirmedBooking.CanConfirm, Is.False);
        Assert.That(rejectedBooking.CanConfirm, Is.False);
    }

    [Test]
    public void Booking_CanReject_OnlyFromPending()
    {
        var pendingBooking = new Booking { Status = BookingStatus.Pending };
        var confirmedBooking = new Booking { Status = BookingStatus.Confirmed };

        Assert.That(pendingBooking.CanReject, Is.True);
        Assert.That(confirmedBooking.CanReject, Is.False);
    }

    [Test]
    public void Booking_CanCancel_FromPendingOrConfirmed()
    {
        var pendingBooking = new Booking { Status = BookingStatus.Pending };
        var confirmedBooking = new Booking { Status = BookingStatus.Confirmed };
        var completedBooking = new Booking { Status = BookingStatus.Completed };

        Assert.That(pendingBooking.CanCancel, Is.True);
        Assert.That(confirmedBooking.CanCancel, Is.True);
        Assert.That(completedBooking.CanCancel, Is.False);
    }

    [Test]
    public void Booking_CanComplete_OnlyFromConfirmed()
    {
        var pendingBooking = new Booking { Status = BookingStatus.Pending };
        var confirmedBooking = new Booking { Status = BookingStatus.Confirmed };
        var completedBooking = new Booking { Status = BookingStatus.Completed };

        Assert.That(pendingBooking.CanComplete, Is.False);
        Assert.That(confirmedBooking.CanComplete, Is.True);
        Assert.That(completedBooking.CanComplete, Is.False);
    }
}