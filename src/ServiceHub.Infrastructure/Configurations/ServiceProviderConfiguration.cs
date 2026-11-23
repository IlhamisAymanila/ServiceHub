using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceHub.Domain.Entities;

namespace ServiceHub.Infrastructure.Configurations;

/// <summary>
/// ServiceProvider entity configuration
/// </summary>
public class ServiceProviderConfiguration : IEntityTypeConfiguration<ServiceProvider>
{
    public void Configure(EntityTypeBuilder<ServiceProvider> builder)
    {
        builder.ToTable("ServiceProviders");

        builder.Property(sp => sp.BusinessName)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(sp => sp.Description)
            .HasMaxLength(1000);
        
        builder.Property(sp => sp.Address)
            .HasMaxLength(200);
        
        builder.Property(sp => sp.City)
            .HasMaxLength(100);
        
        builder.Property(sp => sp.PostalCode)
            .HasMaxLength(20);
        
        builder.Property(sp => sp.BusinessPhone)
            .HasMaxLength(20);
        
        builder.Property(sp => sp.WebsiteUrl)
            .HasMaxLength(500);
        
        builder.Property(sp => sp.AverageRating)
            .HasPrecision(3, 2)
            .HasDefaultValue(0);
        
        // One-to-one with User (shared primary key)
        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<ServiceProvider>(sp => sp.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}