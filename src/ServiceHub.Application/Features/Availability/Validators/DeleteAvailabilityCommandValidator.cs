using FluentValidation;
using ServiceHub.Application.Features.Availability.Commands;

namespace ServiceHub.Application.Features.Availability.Validators;

/// <summary>
/// Validator for DeleteAvailabilityCommand
/// </summary>
public class DeleteAvailabilityCommandValidator : AbstractValidator<DeleteAvailabilityCommand>
{
    public DeleteAvailabilityCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Availability ID is required");
    }
}