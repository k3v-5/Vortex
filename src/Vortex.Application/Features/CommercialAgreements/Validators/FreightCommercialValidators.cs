using Vortex.Application.Features.CommercialAgreements.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.CommercialAgreements.Validators;

public class CreateCommercialAgreementProductValidator : AbstractValidator<CreateCommercialAgreementProductRequest>
{
    public CreateCommercialAgreementProductValidator()
    {
        RuleFor(x => x.CommercialAgreementId).GreaterThan(0).WithMessage("El ID de convenio comercial es obligatorio.");
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(50).WithMessage("El código de producto es obligatorio.");
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200).WithMessage("El nombre de producto es obligatorio.");
        RuleFor(x => x.AgreedUnitRateMxn).GreaterThan(0).WithMessage("La tarifa pactada por unidad debe ser mayor a cero.");
        RuleFor(x => x.BillingUnit).NotEmpty().MaximumLength(50).WithMessage("La unidad de cobro es obligatoria.");
    }
}

public class CreateCommercialAgreementAddendumFolioValidator : AbstractValidator<CreateCommercialAgreementAddendumFolioRequest>
{
    public CreateCommercialAgreementAddendumFolioValidator()
    {
        RuleFor(x => x.CommercialAgreementId).GreaterThan(0).WithMessage("El ID de convenio comercial es obligatorio.");
        RuleFor(x => x.FolioNumber).NotEmpty().MaximumLength(50).WithMessage("El folio de la adenda es obligatorio.");
        RuleFor(x => x.AddendumVersion).GreaterThanOrEqualTo(1).WithMessage("La versión de adenda debe ser igual o mayor a 1.");
        RuleFor(x => x.EffectiveEndDateUtc).GreaterThan(x => x.EffectiveStartDateUtc).WithMessage("La fecha de término debe ser posterior al inicio.");
    }
}

public class EvaluateAgreementApprovalValidator : AbstractValidator<EvaluateAgreementApprovalRequest>
{
    public EvaluateAgreementApprovalValidator()
    {
        RuleFor(x => x.CommercialAgreementId).GreaterThan(0).WithMessage("El ID de convenio comercial es obligatorio.");
        RuleFor(x => x.Decision).NotEmpty().Must(d => d is "APROBADO" or "RECHAZADO" or "OBSERVADO")
            .WithMessage("La decisión debe ser APROBADO, RECHAZADO u OBSERVADO.");
    }
}

public class CreateCustomerFreightDepositValidator : AbstractValidator<CreateCustomerFreightDepositRequest>
{
    public CreateCustomerFreightDepositValidator()
    {
        RuleFor(x => x.DepositFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de depósito es obligatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.TotalDepositAmountMxn).GreaterThan(0).WithMessage("El importe total del depósito debe ser mayor a cero.");
        RuleFor(x => x.BankAccountName).NotEmpty().MaximumLength(150).WithMessage("La cuenta bancaria receptora es obligatoria.");
    }
}

public class CreateCustomerFreightDepositRefundValidator : AbstractValidator<CreateCustomerFreightDepositRefundRequest>
{
    public CreateCustomerFreightDepositRefundValidator()
    {
        RuleFor(x => x.CustomerFreightDepositId).GreaterThan(0).WithMessage("El depósito origen es obligatorio.");
        RuleFor(x => x.RefundFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de devolución es obligatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.RefundAmountMxn).GreaterThan(0).WithMessage("El importe a devolver debe ser mayor a cero.");
        RuleFor(x => x.CustomerDestinationAccountClabe).NotEmpty().Length(18).WithMessage("La CLABE interbancaria de destino debe constar de 18 dígitos.");
    }
}

public class CreateCommercialCreditNoteReasonValidator : AbstractValidator<CreateCommercialCreditNoteReasonRequest>
{
    public CreateCommercialCreditNoteReasonValidator()
    {
        RuleFor(x => x.ReasonCode).NotEmpty().MaximumLength(50).WithMessage("El código del motivo es obligatorio.");
        RuleFor(x => x.ReasonDescription).NotEmpty().MaximumLength(250).WithMessage("La descripción del motivo es obligatoria.");
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100).WithMessage("La categoría de la bonificación es obligatoria.");
        RuleFor(x => x.MaxAllowedPercentageWithoutDualApproval).InclusiveBetween(0m, 100m).WithMessage("El porcentaje sin doble autorización debe situarse entre 0 y 100.");
    }
}

public class CreateCommercialFreightCreditNoteValidator : AbstractValidator<CreateCommercialFreightCreditNoteRequest>
{
    public CreateCommercialFreightCreditNoteValidator()
    {
        RuleFor(x => x.CreditNoteFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de la nota de crédito es obligatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200).WithMessage("El nombre del cliente es obligatorio.");
        RuleFor(x => x.ReasonId).GreaterThan(0).WithMessage("El concepto normativo de la bonificación es obligatorio.");
        RuleFor(x => x.SubtotalMxn).GreaterThan(0).WithMessage("El subtotal debe ser mayor a cero.");
        RuleFor(x => x.TotalAmountMxn).GreaterThan(0).WithMessage("El total de la nota de crédito debe ser mayor a cero.");
    }
}

public class CreateFreightInvoicePaymentApplicationValidator : AbstractValidator<CreateFreightInvoicePaymentApplicationRequest>
{
    public CreateFreightInvoicePaymentApplicationValidator()
    {
        RuleFor(x => x.ApplicationFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de aplicación es obligatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.SourceType).NotEmpty().Must(s => s is "DEPOSITO_BANCARIO" or "NOTA_CREDITO" or "RETENCION_COMPENSADA")
            .WithMessage("El origen debe ser DEPOSITO_BANCARIO, NOTA_CREDITO o RETENCION_COMPENSADA.");
        RuleFor(x => x.TotalAppliedAmountMxn).GreaterThan(0).WithMessage("El importe total aplicado debe ser mayor a cero.");
        RuleFor(x => x.Details).NotEmpty().WithMessage("Debe incluir al menos una factura en la aplicación de pago.");
    }
}

public class SaveOrderClassificationRequestValidator : AbstractValidator<SaveOrderClassificationRequest>
{
    public SaveOrderClassificationRequestValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("Nombre es requerido").MaximumLength(150);
    }
}

public class SaveCustomerTransferClientRequestValidator : AbstractValidator<SaveCustomerTransferClientRequest>
{
    public SaveCustomerTransferClientRequestValidator()
    {
        RuleFor(x => x.Codigo).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Rfc).MaximumLength(20);
    }
}

public class SaveProductCodeConfigRequestValidator : AbstractValidator<SaveProductCodeConfigRequest>
{
    public SaveProductCodeConfigRequestValidator()
    {
        RuleFor(x => x.Tipo).NotEmpty();
        RuleFor(x => x.SerieCapturada).NotEmpty().WithMessage("Capture una serie.");
        RuleFor(x => x.ValorInicial).NotEmpty().WithMessage("Capture un valor inicial.");
        RuleFor(x => x).Custom((req, ctx) =>
        {
            if (req.Rellena && string.IsNullOrWhiteSpace(req.CantidadDigitos))
            {
                ctx.AddFailure(nameof(req.CantidadDigitos), "Capture una cantidad de digitos a aplicar a la izquierda");
            }
            else if (req.Rellena && (!int.TryParse(req.CantidadDigitos?.Trim(), out var d) || d <= 0))
            {
                ctx.AddFailure(nameof(req.CantidadDigitos), "Sólo se permiten números mayores a cero.");
            }

            if (!string.IsNullOrWhiteSpace(req.ValorInicial) && (!int.TryParse(req.ValorInicial.Trim(), out var v) || v < 0))
            {
                ctx.AddFailure(nameof(req.ValorInicial), "Sólo se permiten números positivos.");
            }
        });
    }
}
