using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class CancelPayableInvoiceLegacyRequestValidator
    : AbstractValidator<CancelPayableInvoiceLegacyRequest>
{
    public CancelPayableInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.PayableInvoiceId).GreaterThan(0).WithMessage("PayableInvoiceId debe ser mayor a 0.");
        RuleFor(x => x.CancellationDateUtc)
            .NotNull()
            .WithMessage("¡Es necesario especificar Fecha de Aplicación de Cancelación!.");
    }
}

public sealed class GenerateCartaPorteForOrderLegacyRequestValidator
    : AbstractValidator<GenerateCartaPorteForOrderLegacyRequest>
{
    public GenerateCartaPorteForOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("AssignmentOrderId debe ser mayor a 0.");
    }
}
