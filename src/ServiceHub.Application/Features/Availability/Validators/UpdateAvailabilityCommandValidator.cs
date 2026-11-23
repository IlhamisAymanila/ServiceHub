using FluentValidation;
using ServiceHub.Application.Features.Availability.Commands;

namespace ServiceHub.Application.Features.Availability.Validators;

/// <summary>
/// Validator for UpdateAvailabilityCommand
/// </summary>
public class UpdateAvailabilityCommandValidator : AbstractValidator<UpdateAvailabilityCommand>
{
    public UpdateAvailabilityCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Availability ID is required");

        RuleFor(x => x.DayOfWeek)
            .IsInEnum().WithMessage("Invalid day of week");

        RuleFor(x => x.StartTime)
            .LessThan(x => x.EndTime).WithMessage("Start time must be before end time");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time");
    }
}