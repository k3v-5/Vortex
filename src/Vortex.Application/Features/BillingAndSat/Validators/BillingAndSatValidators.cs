using FluentValidation;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Common;
using Vortex.Common.Validation;

namespace Vortex.Application.Features.BillingAndSat.Validators;

public class CreateCreditDebitNoteCommandValidator : AbstractValidator<CreateCreditDebitNoteCommand>
{
    private static readonly string[] ValidNoteTypes = { "NotaCredito", "NotaCargo" };
    private static readonly string[] ValidRelationTypes = { "01", "02", "03", "04" };

    public CreateCreditDebitNoteCommandValidator()
    {
        RuleFor(x => x.NoteType)
            .NotEmpty().WithMessage("El tipo de nota es obligatorio.")
            .Must(t => ValidNoteTypes.Contains(t))
            .WithMessage("El tipo de nota debe ser 'NotaCredito' o 'NotaCargo'.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente debe ser válido.");

        RuleFor(x => x.CustomerRfc)
            .NotEmpty().WithMessage("El RFC del cliente es obligatorio.")
            .Must(TaxValidationHelper.IsValidRfc).WithMessage("El RFC no tiene un formato fiscal válido.");

        RuleFor(x => x.RelatedInvoiceUuid)
            .NotEmpty().WithMessage("El UUID de la factura relacionada es obligatorio.");

        RuleFor(x => x.CfdiRelationType)
            .NotEmpty().WithMessage("El tipo de relación SAT es obligatorio.")
            .Must(r => ValidRelationTypes.Contains(r))
            .WithMessage("El tipo de relación SAT debe ser 01, 02, 03 o 04.");

        RuleFor(x => x.Subtotal)
            .GreaterThan(0).WithMessage("El subtotal debe ser mayor a cero.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El importe total debe ser mayor a cero.");
    }
}

public class CreateBillingConceptItemCommandValidator : AbstractValidator<CreateBillingConceptItemCommand>
{
    public CreateBillingConceptItemCommandValidator()
    {
        RuleFor(x => x.ConceptCode)
            .NotEmpty().WithMessage("La clave del concepto es obligatoria.")
            .MaximumLength(50).WithMessage("La clave no puede exceder 50 caracteres.");

        RuleFor(x => x.ConceptName)
            .NotEmpty().WithMessage("La descripción del concepto es obligatoria.")
            .MaximumLength(200).WithMessage("La descripción no puede exceder 200 caracteres.");

        RuleFor(x => x.SatProductServiceCode)
            .NotEmpty().WithMessage("La clave ProdServ SAT es obligatoria.")
            .Length(8).WithMessage("La clave ProdServ SAT debe contener exactamente 8 dígitos.");

        RuleFor(x => x.SatUnitCode)
            .NotEmpty().WithMessage("La clave de unidad SAT es obligatoria.")
            .MaximumLength(10).WithMessage("La clave de unidad SAT no puede exceder 10 caracteres.");

        RuleFor(x => x.DefaultUnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");
    }
}

public class CreateSatPaymentMethodTermCommandValidator : AbstractValidator<CreateSatPaymentMethodTermCommand>
{
    private static readonly string[] ValidTermTypes = { "FormaPago", "MetodoPago", "ModalidadPago", "TipoPago" };

    public CreateSatPaymentMethodTermCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del término es obligatorio.")
            .MaximumLength(20).WithMessage("El código no puede exceder 20 caracteres.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción del término es obligatoria.")
            .MaximumLength(200).WithMessage("La descripción no puede exceder 200 caracteres.");

        RuleFor(x => x.TermType)
            .NotEmpty().WithMessage("El tipo de término es obligatorio.")
            .Must(t => ValidTermTypes.Contains(t))
            .WithMessage("El tipo de término debe ser 'FormaPago', 'MetodoPago', 'ModalidadPago' o 'TipoPago'.");
    }
}

public class CreateFiscalCancellationNoticeCommandValidator : AbstractValidator<CreateFiscalCancellationNoticeCommand>
{
    private static readonly string[] ValidReasonCodes = { "01", "02", "03", "04" };

    public CreateFiscalCancellationNoticeCommandValidator()
    {
        RuleFor(x => x.DocumentUuid)
            .NotEmpty().WithMessage("El UUID del comprobante a cancelar es obligatorio.");

        RuleFor(x => x.CancellationReasonSatCode)
            .NotEmpty().WithMessage("El motivo de cancelación SAT es obligatorio.")
            .Must(c => ValidReasonCodes.Contains(c))
            .WithMessage("El motivo de cancelación SAT debe ser 01, 02, 03 o 04.");

        When(x => x.CancellationReasonSatCode == "01", () =>
        {
            RuleFor(x => x.ReplacementUuid)
                .NotEmpty().WithMessage("Para el motivo 01 es obligatorio indicar el UUID de sustitución.");
        });

        RuleFor(x => x.RequestedBy)
            .NotEmpty().WithMessage("El usuario solicitante es obligatorio.");
    }
}
