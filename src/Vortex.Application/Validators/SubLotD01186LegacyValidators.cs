using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class ExecutePaymentScheduleBatchLegacyRequestValidator : AbstractValidator<ExecutePaymentScheduleBatchLegacyRequest>
{
    public ExecutePaymentScheduleBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Action).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Items).NotNull().Must(i => i.Count > 0)
            .WithMessage("Debe seleccionar al menos un registro.");
    }
}
