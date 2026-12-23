using FluentValidation;
using Vortex.Application.Features.Identity.DTOs;

namespace Vortex.Application.Features.Identity.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .MaximumLength(100).WithMessage("Username cannot exceed 100 characters.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");

        When(x => x.CompanyId.HasValue, () =>
        {
            RuleFor(x => x.CompanyId!.Value)
                .GreaterThan(0).WithMessage("CompanyId must be greater than zero when provided.");
        });
    }
}
