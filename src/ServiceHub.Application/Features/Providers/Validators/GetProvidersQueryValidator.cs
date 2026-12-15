using FluentValidation;
using ServiceHub.Application.Features.Providers.Queries;

namespace ServiceHub.Application.Features.Providers.Validators;

/// <summary>
/// Validator for GetProvidersQuery
/// </summary>
public class GetProvidersQueryValidator : AbstractValidator<GetProvidersQuery>
{
    public GetProvidersQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage("PageSize must be at least 1")
            .LessThanOrEqualTo(100).WithMessage("PageSize must not exceed 100");
    }
}