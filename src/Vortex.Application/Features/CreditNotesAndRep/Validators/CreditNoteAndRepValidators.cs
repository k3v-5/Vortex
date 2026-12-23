using FluentValidation;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;

namespace Vortex.Application.Features.CreditNotesAndRep.Validators;

public class CreateCreditNoteCommandValidator : AbstractValidator<CreateCreditNoteCommand>
{
    public CreateCreditNoteCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.CustomerRfc)
            .NotEmpty().WithMessage("El RFC del cliente es obligatorio.")
            .Matches(@"^[A-Z&Ñ]{3,4}\d{6}[A-V1-9][A-Z0-9][0-9A]$").WithMessage("El formato del RFC del cliente es inválido.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Debe incluir al menos una partida de bonificación o descuento.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Description).NotEmpty().WithMessage("La descripción del concepto es obligatoria.");
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
            item.RuleFor(i => i.UnitPrice).GreaterThan(0).WithMessage("El precio unitario de la bonificación debe ser mayor a cero.");
        });
    }
}

public class ApplyCreditNoteToInvoiceCommandValidator : AbstractValidator<ApplyCreditNoteToInvoiceCommand>
{
    public ApplyCreditNoteToInvoiceCommandValidator()
    {
        RuleFor(x => x.CreditNoteId).GreaterThan(0).WithMessage("El ID de la nota de crédito es obligatorio.");
        RuleFor(x => x.FreightInvoiceId).GreaterThan(0).WithMessage("El ID de la factura destino es obligatorio.");
        RuleFor(x => x.AmountToApply).GreaterThan(0).WithMessage("El monto a aplicar debe ser mayor a cero.");
        RuleFor(x => x.AppliedByUser).NotEmpty().WithMessage("El usuario que aplica la nota de crédito es obligatorio.");
    }
}

public class AuthorizeCreditNoteCommandValidator : AbstractValidator<AuthorizeCreditNoteCommand>
{
    public AuthorizeCreditNoteCommandValidator()
    {
        RuleFor(x => x.CreditNoteId).GreaterThan(0).WithMessage("El ID de la nota de crédito es obligatorio.");
        RuleFor(x => x.ApprovedByUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class CreatePaymentReceiptCommandValidator : AbstractValidator<CreatePaymentReceiptCommand>
{
    public CreatePaymentReceiptCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.CustomerRfc)
            .NotEmpty().WithMessage("El RFC del cliente es obligatorio.")
            .Matches(@"^[A-Z&Ñ]{3,4}\d{6}[A-V1-9][A-Z0-9][0-9A]$").WithMessage("El formato del RFC del cliente es inválido.");
        RuleFor(x => x.TotalAmountPaid).GreaterThan(0).WithMessage("El monto total pagado debe ser mayor a cero.");
        RuleFor(x => x.PaymentFormSat).NotEmpty().WithMessage("La forma de pago SAT es obligatoria.");
        RuleFor(x => x.RelatedDocuments).NotEmpty().WithMessage("El complemento de pago debe amparar al menos una factura (DoctoRelacionado).");
        RuleForEach(x => x.RelatedDocuments).ChildRules(doc =>
        {
            doc.RuleFor(d => d.FreightInvoiceId).GreaterThan(0).WithMessage("El ID de factura es obligatorio.");
            doc.RuleFor(d => d.PaidAmount).GreaterThan(0).WithMessage("El monto pagado en la partida debe ser mayor a cero.");
        });
    }
}

public class StampCreditNoteCommandValidator : AbstractValidator<StampCreditNoteCommand>
{
    public StampCreditNoteCommandValidator()
    {
        RuleFor(x => x.CreditNoteId).GreaterThan(0).WithMessage("El ID de la nota de crédito a timbrar es obligatorio.");
    }
}

public class StampPaymentReceiptCommandValidator : AbstractValidator<StampPaymentReceiptCommand>
{
    public StampPaymentReceiptCommandValidator()
    {
        RuleFor(x => x.PaymentReceiptId).GreaterThan(0).WithMessage("El ID del recibo de pago a timbrar es obligatorio.");
    }
}
