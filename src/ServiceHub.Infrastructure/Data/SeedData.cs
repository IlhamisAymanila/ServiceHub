using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;
using ServiceHub.Infrastructure.Authentication;

namespace ServiceHub.Infrastructure.Data;

/// <summary>
/// Seed data for development and testing
/// </summary>
public static class SeedData
{
    /// <summary>
    /// Seeds the database with initial development data
    /// </summary>
    public static async Task SeedAsync(ServiceHubDbContext context, IPasswordHasher passwordHasher)
    {
        // Only seed if database is empty
        if (await context.Users.AnyAsync())
        {
            return; // Database already seeded
        }

        var adminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var provider1Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var provider2Id = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var customer1Id = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var customer2Id = Guid.Parse("55555555-5555-5555-5555-555555555555");

        var now = DateTime.UtcNow;

        // Hash password for all users
        var passwordHash = passwordHasher.HashPassword("Test@123");

        // Create Admin user - Admin is a User with Admin role, not a separate type
        var admin = new Customer // Using Customer as base since User is abstract
        {
            Id = adminId,
            Email = "admin@servicehub.com",
            PasswordHash = passwordHash,
            FirstName = "Admin",
            LastName = "User",
            PhoneNumber = "+1-555-0000",
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false,
            Address = "",
            City = "",
            PostalCode = ""
        };

        // Create Provider 1
        var provider1User = new ServiceProvider
        {
            Id = provider1Id,
            Email = "provider1@servicehub.com",
            PasswordHash = passwordHash,
            FirstName = "John",
            LastName = "Smith",
            PhoneNumber = "+1-555-1111",
            Role = UserRole.Provider,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false,
            BusinessName = "Smith's Plumbing Services",
            Description = "Professional plumbing services with 15+ years of experience. Licensed and insured.",
            Address = "123 Main Street",
            City = "New York",
            PostalCode = "10001",
            BusinessPhone = "+1-555-1111",
            WebsiteUrl = "https://smithplumbing.example.com",
            IsVerified = true,
            AverageRating = 4.8m,
            ReviewCount = 127
        };

        // Create Provider 2
        var provider2User = new ServiceProvider
        {
            Id = provider2Id,
            Email = "provider2@servicehub.com",
            PasswordHash = passwordHash,
            FirstName = "Sarah",
            LastName = "Johnson",
            PhoneNumber = "+1-555-2222",
            Role = UserRole.Provider,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false,
            BusinessName = "Sarah's Cleaning Co.",
            Description = "Residential and commercial cleaning services. Eco-friendly products used.",
            Address = "456 Oak Avenue",
            City = "Los Angeles",
            PostalCode = "90001",
            BusinessPhone = "+1-555-2222",
            WebsiteUrl = "https://sarahcleaning.example.com",
            IsVerified = true,
            AverageRating = 4.9m,
            ReviewCount = 89
        };

        // Create Customer 1
        var customer1User = new Customer
        {
            Id = customer1Id,
            Email = "customer1@servicehub.com",
            PasswordHash = passwordHash,
            FirstName = "Alice",
            LastName = "Williams",
            PhoneNumber = "+1-555-3333",
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false,
            Address = "789 Pine Street",
            City = "Chicago",
            PostalCode = "60601"
        };

        // Create Customer 2
        var customer2User = new Customer
        {
            Id = customer2Id,
            Email = "customer2@servicehub.com",
            PasswordHash = passwordHash,
            FirstName = "Bob",
            LastName = "Brown",
            PhoneNumber = "+1-555-4444",
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false,
            Address = "321 Elm Drive",
            City = "Houston",
            PostalCode = "77001"
        };

        // Add all users (Customer and ServiceProvider inherit from User)
        context.Users.AddRange(admin, provider1User, provider2User, customer1User, customer2User);

        await context.SaveChangesAsync();

        // Create Services for Provider 1
        var service1 = new Service
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            Name = "Emergency Pipe Repair",
            Description = "24/7 emergency pipe repair service for burst pipes, leaks, and water damage.",
            Category = "Plumbing",
            Price = 150.00m,
            DurationMinutes = 120,
            IsActive = true,
            ImageUrl = "https://example.com/images/pipe-repair.jpg",
            ProviderId = provider1Id,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };

        var service2 = new Service
        {
            Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            Name = "Drain Cleaning",
            Description = "Professional drain cleaning using hydro-jetting and snake equipment.",
            Category = "Plumbing",
            Price = 89.00m,
            DurationMinutes = 60,
            IsActive = true,
            ImageUrl = "https://example.com/images/drain-cleaning.jpg",
            ProviderId = provider1Id,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };

        var service3 = new Service
        {
            Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
            Name = "Water Heater Installation",
            Description = "Installation of tank and tankless water heaters. Includes removal of old unit.",
            Category = "Plumbing",
            Price = 450.00m,
            DurationMinutes = 180,
            IsActive = true,
            ImageUrl = "https://example.com/images/water-heater.jpg",
            ProviderId = provider1Id,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };

        // Create Services for Provider 2
        var service4 = new Service
        {
            Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
            Name = "Standard House Cleaning",
            Description = "Complete house cleaning including kitchen, bathrooms, bedrooms, and living areas.",
            Category = "Cleaning",
            Price = 120.00m,
            DurationMinutes = 180,
            IsActive = true,
            ImageUrl = "https://example.com/images/house-cleaning.jpg",
            ProviderId = provider2Id,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };

        var service5 = new Service
        {
            Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
            Name = "Deep Cleaning Service",
            Description = "Intensive deep cleaning for move-in/move-out or seasonal cleaning. Includes appliances, windows, and baseboards.",
            Category = "Cleaning",
            Price = 200.00m,
            DurationMinutes = 240,
            IsActive = true,
            ImageUrl = "https://example.com/images/deep-cleaning.jpg",
            ProviderId = provider2Id,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };

        var service6 = new Service
        {
            Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"),
            Name = "Office Cleaning",
            Description = "Regular office cleaning services for businesses. Flexible scheduling available.",
            Category = "Cleaning",
            Price = 180.00m,
            DurationMinutes = 120,
            IsActive = true,
            ImageUrl = "https://example.com/images/office-cleaning.jpg",
            ProviderId = provider2Id,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };

        context.Services.AddRange(service1, service2, service3, service4, service5, service6);

        await context.SaveChangesAsync();

        // Create Availability for Provider 1 (Monday-Friday 8AM-5PM)
        var provider1Availabilities = new[]
        {
            new Availability { Id = Guid.NewGuid(), ProviderId = provider1Id, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(17, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider1Id, DayOfWeek = DayOfWeek.Tuesday, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(17, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider1Id, DayOfWeek = DayOfWeek.Wednesday, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(17, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider1Id, DayOfWeek = DayOfWeek.Thursday, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(17, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider1Id, DayOfWeek = DayOfWeek.Friday, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(17, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
        };

        // Create Availability for Provider 2 (Monday-Saturday 9AM-6PM)
        var provider2Availabilities = new[]
        {
            new Availability { Id = Guid.NewGuid(), ProviderId = provider2Id, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider2Id, DayOfWeek = DayOfWeek.Tuesday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider2Id, DayOfWeek = DayOfWeek.Wednesday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider2Id, DayOfWeek = DayOfWeek.Thursday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider2Id, DayOfWeek = DayOfWeek.Friday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
            new Availability { Id = Guid.NewGuid(), ProviderId = provider2Id, DayOfWeek = DayOfWeek.Saturday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(14, 0, 0), IsActive = true, CreatedAt = now, UpdatedAt = now, IsDeleted = false },
        };

        context.Availabilities.AddRange(provider1Availabilities);
        context.Availabilities.AddRange(provider2Availabilities);

        await context.SaveChangesAsync();

        // Create some sample bookings
        var booking1 = new Booking
        {
            Id = Guid.Parse("11111111-2222-3333-4444-555555555555"),
            CustomerId = customer1Id,
            ProviderId = provider1Id,
            ServiceId = service1.Id,
            BookingDate = DateTime.UtcNow.AddDays(2).Date,
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(12, 0, 0),
            Status = BookingStatus.Confirmed,
            TotalPrice = service1.Price,
            CustomerNotes = "Kitchen sink leaking",
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };

        var booking2 = new Booking
        {
            Id = Guid.Parse("22222222-3333-4444-5555-666666666666"),
            CustomerId = customer2Id,
            ProviderId = provider2Id,
            ServiceId = service4.Id,
            BookingDate = DateTime.UtcNow.AddDays(3).Date,
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(13, 0, 0),
            Status = BookingStatus.Pending,
            TotalPrice = service4.Price,
            CustomerNotes = "Move-in cleaning needed",
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false
        };

        var booking3 = new Booking
        {
            Id = Guid.Parse("33333333-4444-5555-6666-777777777777"),
            CustomerId = customer1Id,
            ProviderId = provider1Id,
            ServiceId = service2.Id,
            BookingDate = DateTime.UtcNow.AddDays(-1).Date,
            StartTime = new TimeSpan(14, 0, 0),
            EndTime = new TimeSpan(15, 0, 0),
            Status = BookingStatus.Completed,
            TotalPrice = service2.Price,
            CustomerNotes = "Bathroom drain slow",
            CreatedAt = now.AddDays(-2),
            UpdatedAt = now.AddDays(-1),
            IsDeleted = false
        };

        var booking4 = new Booking
        {
            Id = Guid.Parse("44444444-5555-6666-7777-888888888888"),
            CustomerId = customer2Id,
            ProviderId = provider2Id,
            ServiceId = service5.Id,
            BookingDate = DateTime.UtcNow.AddDays(-2).Date,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(13, 0, 0),
            Status = BookingStatus.Cancelled,
            TotalPrice = service5.Price,
            CustomerNotes = "Full house deep clean",
            CancellationReason = "Schedule conflict",
            CancelledBy = "Customer",
            CreatedAt = now.AddDays(-3),
            UpdatedAt = now.AddDays(-2),
            IsDeleted = false
        };

        context.Bookings.AddRange(booking1, booking2, booking3, booking4);

        await context.SaveChangesAsync();
    }
}