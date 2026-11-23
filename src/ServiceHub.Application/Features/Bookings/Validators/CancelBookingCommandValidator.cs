using FluentValidation;
using ServiceHub.Application.Features.Bookings.Commands;

namespace ServiceHub.Application.Features.Bookings.Validators;

/// <summary>
/// Validator for CancelBookingCommand
/// </summary>
public class CancelBookingCommandValidator : AbstractValidator<CancelBookingCommand>
{
    public CancelBookingCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Booking ID is required");

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason must not exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Reason));
    }
}