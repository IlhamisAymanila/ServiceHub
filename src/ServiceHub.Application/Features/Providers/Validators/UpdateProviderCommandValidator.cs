using FluentValidation;
using ServiceHub.Application.Features.Providers.Commands;

namespace ServiceHub.Application.Features.Providers.Validators;

/// <summary>
/// Validator for UpdateProviderCommand
/// </summary>
public class UpdateProviderCommandValidator : AbstractValidator<UpdateProviderCommand>
{
    public UpdateProviderCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Provider ID is required");

        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("Business name is required")
            .MaximumLength(200).WithMessage("Business name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Address)
            .MaximumLength(200).WithMessage("Address must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Address));

        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("City must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.PostalCode)
            .MaximumLength(20).WithMessage("Postal code must not exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.PostalCode));

        RuleFor(x => x.BusinessPhone)
            .MaximumLength(20).WithMessage("Business phone must not exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.BusinessPhone));

        RuleFor(x => x.WebsiteUrl)
            .Must(BeValidUrl).WithMessage("Invalid website URL format")
            .When(x => !string.IsNullOrEmpty(x.WebsiteUrl));
    }

    private static bool BeValidUrl(string? url)
    {
        if (string.IsNullOrEmpty(url)) return true;
        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
            && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}