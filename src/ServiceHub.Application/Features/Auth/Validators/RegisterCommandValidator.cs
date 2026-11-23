using FluentValidation;
using ServiceHub.Application.Features.Auth.Commands;
using ServiceHub.Domain.Enums;

namespace ServiceHub.Application.Features.Auth.Validators;

/// <summary>
/// Validator for RegisterCommand
/// </summary>
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Role is required")
            .Must(BeValidRole).WithMessage("Role must be 'Customer' or 'Provider'");

        // Provider-specific validation
        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("Business name is required for providers")
            .MaximumLength(200).WithMessage("Business name must not exceed 200 characters")
            .When(x => x.Role == "Provider");

        RuleFor(x => x.BusinessPhone)
            .MaximumLength(20).WithMessage("Business phone must not exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.BusinessPhone));

        RuleFor(x => x.WebsiteUrl)
            .Must(BeValidUrl).WithMessage("Invalid website URL format")
            .When(x => !string.IsNullOrEmpty(x.WebsiteUrl));
    }

    private static bool BeValidRole(string role)
    {
        return Enum.TryParse<UserRole>(role, true, out _);
    }

    private static bool BeValidUrl(string? url)
    {
        if (string.IsNullOrEmpty(url)) return true;
        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult) 
            && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}