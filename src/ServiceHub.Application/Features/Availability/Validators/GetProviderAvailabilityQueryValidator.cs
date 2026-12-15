using FluentValidation;
using ServiceHub.Application.Features.Availability.Queries;

namespace ServiceHub.Application.Features.Availability.Validators;

/// <summary>
/// Validator for GetProviderAvailabilityQuery
/// </summary>
public class GetProviderAvailabilityQueryValidator : AbstractValidator<GetProviderAvailabilityQuery>
{
    public GetProviderAvailabilityQueryValidator()
    {
        RuleFor(x => x.ProviderId)
            .NotEmpty().WithMessage("Provider ID is required");
    }
}