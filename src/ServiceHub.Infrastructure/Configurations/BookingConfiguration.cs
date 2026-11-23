using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Infrastructure.Configurations;

/// <summary>
/// Booking entity configuration
/// </summary>
public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");
        
        builder.HasKey(b => b.Id);
        
        builder.Property(b => b.BookingDate)
            .IsRequired()
            .HasColumnType("date");
        
        builder.Property(b => b.StartTime)
            .IsRequired();
        
        builder.Property(b => b.EndTime)
            .IsRequired();
        
        builder.Property(b => b.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(BookingStatus.Pending);
        
        builder.Property(b => b.TotalPrice)
            .IsRequired()
            .HasPrecision(10, 2);
        
        builder.Property(b => b.CustomerNotes)
            .HasMaxLength(1000);
        
        builder.Property(b => b.ProviderNotes)
            .HasMaxLength(1000);
        
        builder.Property(b => b.CancellationReason)
            .HasMaxLength(500);
        
        builder.Property(b => b.CancelledBy)
            .HasMaxLength(100);
        
        // Relationships
        builder.HasOne(b => b.Customer)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(b => b.Provider)
            .WithMany(sp => sp.Bookings)
            .HasForeignKey(b => b.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(b => b.Service)
            .WithMany(s => s.Bookings)
            .HasForeignKey(b => b.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(b => b.CustomerId);
        builder.HasIndex(b => b.ProviderId);
        builder.HasIndex(b => b.ServiceId);
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.BookingDate);
        builder.HasIndex(b => new { b.ProviderId, b.BookingDate });
    }
}