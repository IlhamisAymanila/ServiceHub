using FluentValidation;
using ServiceHub.Application.Features.Bookings.Queries;

namespace ServiceHub.Application.Features.Bookings.Validators;

/// <summary>
/// Validator for GetBookingByIdQuery
/// </summary>
public class GetBookingByIdQueryValidator : AbstractValidator<GetBookingByIdQuery>
{
    public GetBookingByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Booking ID is required");
    }
}