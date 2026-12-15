using FluentValidation;
using ServiceHub.Application.Features.Providers.Queries;

namespace ServiceHub.Application.Features.Providers.Validators;

/// <summary>
/// Validator for GetProviderByIdQuery
/// </summary>
public class GetProviderByIdQueryValidator : AbstractValidator<GetProviderByIdQuery>
{
    public GetProviderByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Provider ID is required");
    }
}