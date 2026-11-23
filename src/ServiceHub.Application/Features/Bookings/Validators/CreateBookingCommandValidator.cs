using FluentValidation;
using ServiceHub.Application.Features.Bookings.Commands;

namespace ServiceHub.Application.Features.Bookings.Validators;

/// <summary>
/// Validator for CreateBookingCommand
/// </summary>
public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.ServiceId)
            .NotEmpty().WithMessage("Service ID is required");

        RuleFor(x => x.BookingDate)
            .NotEmpty().WithMessage("Booking date is required")
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Cannot book in the past");

        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time is required");

        RuleFor(x => x.CustomerNotes)
            .MaximumLength(1000).WithMessage("Customer notes must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.CustomerNotes));
    }
}