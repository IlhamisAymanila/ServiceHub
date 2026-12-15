using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Domain.Enums;
using ServiceHub.Domain.Interfaces;

namespace ServiceHub.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IServiceProviderRepository _providerRepository;
    private readonly IUserRepository _userRepository;

    public BookingService(
        IBookingRepository bookingRepository,
        IServiceRepository serviceRepository,
        IServiceProviderRepository providerRepository,
        IUserRepository userRepository)
    {
        _bookingRepository = bookingRepository;
        _serviceRepository = serviceRepository;
        _providerRepository = providerRepository;
        _userRepository = userRepository;
    }

    public async Task<BookingDto> CreateAsync(CreateBookingRequest request, Guid customerId, CancellationToken cancellationToken = default)
    {
        var service = await _serviceRepository.GetByIdAsync(request.ServiceId, cancellationToken);
        if (service == null) throw new InvalidOperationException("Service not found");
        if (!service.IsActive) throw new InvalidOperationException("Service is not available");

        var customer = await _userRepository.GetByIdAsync(customerId, cancellationToken);
        if (customer == null) throw new InvalidOperationException("Customer not found");

        if (request.BookingDate.Date < DateTime.UtcNow.Date)
            throw new InvalidOperationException("Cannot book in the past");

        var endTime = request.StartTime.Add(TimeSpan.FromMinutes(service.DurationMinutes));

        var hasConflict = await _bookingRepository.HasConflictingBookingAsync(
            service.ProviderId, request.BookingDate, request.StartTime, endTime, cancellationToken: cancellationToken);
        if (hasConflict)
            throw new InvalidOperationException("This time slot is already booked");

        var booking = new Booking
        {
            CustomerId = customerId,
            ProviderId = service.ProviderId,
            ServiceId = service.Id,
            BookingDate = request.BookingDate.Date,
            StartTime = request.StartTime,
            EndTime = endTime,
            TotalPrice = service.Price,
            Status = BookingStatus.Pending,
            CustomerNotes = request.CustomerNotes
        };

        booking = await _bookingRepository.AddAsync(booking, cancellationToken);
        return MapToDto(booking);
    }

    public async Task<BookingDto> ConfirmAsync(Guid id, Guid providerId, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking == null) throw new InvalidOperationException("Booking not found");
        if (booking.ProviderId != providerId) throw new UnauthorizedAccessException("You can only confirm your own bookings");

        booking.Confirm();
        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        return MapToDto(booking);
    }

    public async Task<BookingDto> RejectAsync(Guid id, Guid providerId, string? reason, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking == null) throw new InvalidOperationException("Booking not found");
        if (booking.ProviderId != providerId) throw new UnauthorizedAccessException("You can only reject your own bookings");

        booking.Reject(reason);
        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        return MapToDto(booking);
    }

    public async Task<BookingDto> CancelAsync(Guid id, Guid userId, string? reason, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking == null) throw new InvalidOperationException("Booking not found");

        var isCustomer = booking.CustomerId == userId;
        var isProvider = booking.ProviderId == userId;
        if (!isCustomer && !isProvider) throw new UnauthorizedAccessException("You can only cancel your own bookings");

        booking.Cancel(reason, isCustomer ? "Customer" : "Provider");
        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        return MapToDto(booking);
    }

    public async Task<BookingDto> CompleteAsync(Guid id, Guid providerId, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking == null) throw new InvalidOperationException("Booking not found");
        if (booking.ProviderId != providerId) throw new UnauthorizedAccessException("You can only complete your own bookings");

        booking.Complete();
        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        return MapToDto(booking);
    }

    public async Task<PagedResult<BookingDto>> GetAllAsync(
        Guid? userId = null,
        string? role = null,
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetAllAsync(cancellationToken);
        var query = bookings.AsQueryable();

        // Role-based filtering before pagination
        if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase) && userId.HasValue)
            {
                query = query.Where(b => b.CustomerId == userId.Value);
            }
            else if (string.Equals(role, "Provider", StringComparison.OrdinalIgnoreCase) && userId.HasValue)
            {
                query = query.Where(b => b.ProviderId == userId.Value);
            }
            else
            {
                // Non-authenticated or unknown role - no bookings visible
                query = query.Where(b => false);
            }
        }

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<BookingStatus>(status, true, out var statusEnum))
            query = query.Where(b => b.Status == statusEnum);

        if (fromDate.HasValue)
            query = query.Where(b => b.BookingDate >= fromDate.Value.Date);

        if (toDate.HasValue)
            query = query.Where(b => b.BookingDate <= toDate.Value.Date);

        var totalCount = query.Count();
        var items = query
            .OrderByDescending(b => b.BookingDate)
            .ThenByDescending(b => b.StartTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToDto)
            .ToList();

        return new PagedResult<BookingDto>(items, totalCount, page, pageSize);
    }

    public async Task<BookingDto?> GetByIdAsync(Guid id, Guid? userId = null, string? role = null, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking == null) return null;

        // Admins can see any booking
        if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            return MapToDto(booking);

        // Customers can only see their own bookings
        if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase) && userId.HasValue)
        {
            if (booking.CustomerId != userId.Value) throw new UnauthorizedAccessException("You can only view your own bookings");
            return MapToDto(booking);
        }

        // Providers can only see their own bookings
        if (string.Equals(role, "Provider", StringComparison.OrdinalIgnoreCase) && userId.HasValue)
        {
            if (booking.ProviderId != userId.Value) throw new UnauthorizedAccessException("You can only view your own bookings");
            return MapToDto(booking);
        }

        // Unauthenticated or unknown role - no access
        throw new UnauthorizedAccessException("You can only view your own bookings");
    }

    public async Task<IReadOnlyList<BookingDto>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetByCustomerIdAsync(customerId, cancellationToken);
        return bookings.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<BookingDto>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetByProviderIdAsync(providerId, cancellationToken);
        return bookings.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<BookingDto>> GetUpcomingByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetUpcomingByCustomerAsync(customerId, cancellationToken);
        return bookings.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<BookingDto>> GetUpcomingByProviderAsync(Guid providerId, CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetUpcomingByProviderAsync(providerId, cancellationToken);
        return bookings.Select(MapToDto).ToList();
    }

    private static BookingDto MapToDto(Booking booking)
    {
        return new BookingDto(
            booking.Id,
            booking.CustomerId,
            booking.Customer?.FullName ?? "Unknown",
            booking.ProviderId,
            booking.Provider?.BusinessName ?? "Unknown",
            booking.ServiceId,
            booking.Service?.Name ?? "Unknown",
            booking.BookingDate,
            booking.StartTime,
            booking.EndTime,
            booking.Status.ToString(),
            booking.TotalPrice,
            booking.CustomerNotes,
            booking.ProviderNotes,
            booking.CreatedAt,
            booking.UpdatedAt
        );
    }
}

