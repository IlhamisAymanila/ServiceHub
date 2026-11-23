using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceHub.Domain.Entities;

namespace ServiceHub.Infrastructure.Configurations;

/// <summary>
/// Service entity configuration
/// </summary>
public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services");
        
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(s => s.Description)
            .IsRequired()
            .HasMaxLength(2000);
        
        builder.Property(s => s.Category)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(s => s.Price)
            .IsRequired()
            .HasPrecision(10, 2);
        
        builder.Property(s => s.DurationMinutes)
            .IsRequired();
        
        builder.Property(s => s.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
        
        builder.Property(s => s.ImageUrl)
            .HasMaxLength(500);
        
        // Relationship with ServiceProvider
        builder.HasOne(s => s.Provider)
            .WithMany(sp => sp.Services)
            .HasForeignKey(s => s.ProviderId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(s => s.ProviderId);
        builder.HasIndex(s => s.Category);
        builder.HasIndex(s => s.IsActive);
    }
}