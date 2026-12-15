using FluentValidation;
using ServiceHub.Application.Features.Services.Commands;

namespace ServiceHub.Application.Features.Services.Validators;

/// <summary>
/// Validator for DeleteServiceCommand
/// </summary>
public class DeleteServiceCommandValidator : AbstractValidator<DeleteServiceCommand>
{
    public DeleteServiceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Service ID is required");
    }
}