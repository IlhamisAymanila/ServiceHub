using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceHub.Domain.Entities;

namespace ServiceHub.Infrastructure.Configurations;

/// <summary>
/// Availability entity configuration
/// </summary>
public class AvailabilityConfiguration : IEntityTypeConfiguration<Availability>
{
    public void Configure(EntityTypeBuilder<Availability> builder)
    {
        builder.ToTable("Availabilities");
        
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.DayOfWeek)
            .IsRequired()
            .HasConversion<int>();
        
        builder.Property(a => a.StartTime)
            .IsRequired();
        
        builder.Property(a => a.EndTime)
            .IsRequired();
        
        builder.Property(a => a.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
        
        // Relationship with ServiceProvider
        builder.HasOne(a => a.Provider)
            .WithMany(sp => sp.Availabilities)
            .HasForeignKey(a => a.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Unique constraint: one availability per provider per day
        builder.HasIndex(a => new { a.ProviderId, a.DayOfWeek })
            .IsUnique();
        
        builder.HasIndex(a => a.ProviderId);
    }
}