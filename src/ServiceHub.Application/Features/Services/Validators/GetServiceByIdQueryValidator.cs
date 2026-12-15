using FluentValidation;
using ServiceHub.Application.Features.Services.Queries;

namespace ServiceHub.Application.Features.Services.Validators;

/// <summary>
/// Validator for GetServiceByIdQuery
/// </summary>
public class GetServiceByIdQueryValidator : AbstractValidator<GetServiceByIdQuery>
{
    public GetServiceByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Service ID is required");
    }
}