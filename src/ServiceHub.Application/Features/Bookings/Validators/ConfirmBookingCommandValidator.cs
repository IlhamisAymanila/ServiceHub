using FluentValidation;
using ServiceHub.Application.Features.Bookings.Commands;

namespace ServiceHub.Application.Features.Bookings.Validators;

/// <summary>
/// Validator for ConfirmBookingCommand
/// </summary>
public class ConfirmBookingCommandValidator : AbstractValidator<ConfirmBookingCommand>
{
    public ConfirmBookingCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Booking ID is required");
    }
}