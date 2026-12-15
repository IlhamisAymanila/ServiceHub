using FluentValidation;
using ServiceHub.Application.Features.Auth.Commands;

namespace ServiceHub.Application.Features.Auth.Validators;

/// <summary>
/// Validator for DeactivateAccountCommand
/// </summary>
public class DeactivateAccountCommandValidator : AbstractValidator<DeactivateAccountCommand>
{
    public DeactivateAccountCommandValidator()
    {
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}