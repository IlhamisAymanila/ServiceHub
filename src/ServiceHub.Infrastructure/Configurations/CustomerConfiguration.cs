using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceHub.Domain.Entities;

namespace ServiceHub.Infrastructure.Configurations;

/// <summary>
/// Customer entity configuration
/// </summary>
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.Property(c => c.Address)
            .HasMaxLength(200);
        
        builder.Property(c => c.City)
            .HasMaxLength(100);
        
        builder.Property(c => c.PostalCode)
            .HasMaxLength(20);
        
        // One-to-one with User (shared primary key)
        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<Customer>(c => c.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}