using FluentValidation;
using ServiceHub.Application.Features.Services.Queries;

namespace ServiceHub.Application.Features.Services.Validators;

/// <summary>
/// Validator for GetServicesByProviderQuery
/// </summary>
public class GetServicesByProviderQueryValidator : AbstractValidator<GetServicesByProviderQuery>
{
    public GetServicesByProviderQueryValidator()
    {
        RuleFor(x => x.ProviderId)
            .NotEmpty().WithMessage("Provider ID is required");
    }
}