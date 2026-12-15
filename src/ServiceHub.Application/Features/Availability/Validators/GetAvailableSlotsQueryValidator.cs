using FluentValidation;
using ServiceHub.Application.Features.Availability.Queries;

namespace ServiceHub.Application.Features.Availability.Validators;

/// <summary>
/// Validator for GetAvailableSlotsQuery
/// </summary>
public class GetAvailableSlotsQueryValidator : AbstractValidator<GetAvailableSlotsQuery>
{
    public GetAvailableSlotsQueryValidator()
    {
        RuleFor(x => x.ServiceId)
            .NotEmpty().WithMessage("Service ID is required");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required")
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Date must be today or in the future");
    }
}