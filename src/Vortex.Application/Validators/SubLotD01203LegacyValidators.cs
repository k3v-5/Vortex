using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CancelClientPaymentRepLegacyRequestValidator
    : AbstractValidator<CancelClientPaymentRepLegacyRequest>
{
    public CancelClientPaymentRepLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ComplementId).GreaterThan(0).WithMessage("¡Para Cancelar timbrado es necesario seleccionar por lo menos un Complemento de Pago!");
    }
}

public class ToggleVendorInvoiceApplicableLegacyRequestValidator
    : AbstractValidator<ToggleVendorInvoiceApplicableLegacyRequest>
{
    public ToggleVendorInvoiceApplicableLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
    }
}

public class StampOrCancelExtraordinaryReceiptLegacyRequestValidator
    : AbstractValidator<StampOrCancelExtraordinaryReceiptLegacyRequest>
{
    public StampOrCancelExtraordinaryReceiptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReceiptId).GreaterThan(0).WithMessage("Seleccione al menos una liquidación para continuar");
    }
}
