using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class UpdateMasterInvoiceAdditionalDataLegacyRequestValidator
    : AbstractValidator<UpdateMasterInvoiceAdditionalDataLegacyRequest>
{
    public UpdateMasterInvoiceAdditionalDataLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DocumentIds).NotNull().NotEmpty().WithMessage("Debe seleccionar al menos un comprobante.");
    }
}

public class DecideVendorSubmittedCxpInvoiceLegacyRequestValidator
    : AbstractValidator<DecideVendorSubmittedCxpInvoiceLegacyRequest>
{
    public DecideVendorSubmittedCxpInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
    }
}

public class ScheduleCxpPaymentWithAdvanceLegacyRequestValidator
    : AbstractValidator<ScheduleCxpPaymentWithAdvanceLegacyRequest>
{
    public ScheduleCxpPaymentWithAdvanceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.PaymentAmount).GreaterThan(0m).WithMessage("El pago debe ser mayor a 0.");
    }
}

public class GenerateCxpContraReceiptLegacyRequestValidator
    : AbstractValidator<GenerateCxpContraReceiptLegacyRequest>
{
    public GenerateCxpContraReceiptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceIds).NotNull().NotEmpty().WithMessage("debe seleccionar por lo menos un registro para generar el contra recibo!");
    }
}

public class AddCxpInvoiceCommentLegacyRequestValidator
    : AbstractValidator<AddCxpInvoiceCommentLegacyRequest>
{
    public AddCxpInvoiceCommentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.Comment).NotEmpty().MaximumLength(500);
    }
}
