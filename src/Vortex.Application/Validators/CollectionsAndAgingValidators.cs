using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateAccountsReceivableInvoiceRequestValidator : AbstractValidator<CreateAccountsReceivableInvoiceRequest>
{
    public CreateAccountsReceivableInvoiceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es mandatorio.");
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(40).WithMessage("El folio de la factura de flete es mandatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El identificador del cliente es mandatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.CreditDaysAllowed).GreaterThanOrEqualTo(0).WithMessage("Los días de crédito permitidos deben ser mayores o iguales a cero.");
        RuleFor(x => x.TotalAmount).GreaterThan(0).WithMessage("El importe total de la factura debe ser mayor a cero.");
        RuleFor(x => x.CurrencyCode).NotEmpty().Length(3).WithMessage("El código de divisa debe contener exactamente 3 caracteres (ej. MXN o USD).");
    }
}

public class CreateCollectionForecastRequestValidator : AbstractValidator<CreateCollectionForecastRequest>
{
    public CreateCollectionForecastRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es mandatorio.");
        RuleFor(x => x.PeriodDescription).NotEmpty().MaximumLength(150).WithMessage("La descripción del corte del periodo de cobranza es mandatoria.");
        RuleFor(x => x.CutoffDateUtc).NotEmpty().WithMessage("La fecha de corte es mandatoria.");
        RuleFor(x => x.ProjectedPaymentDateUtc).GreaterThanOrEqualTo(x => x.CutoffDateUtc).WithMessage("La fecha proyectada de pago no puede ser previa a la fecha de corte.");
        RuleFor(x => x.CreatedByUsername).NotEmpty().MaximumLength(80).WithMessage("El usuario responsable de la proyección es obligatorio.");
    }
}

public class ReconcileForecastCollectionRequestValidator : AbstractValidator<ReconcileForecastCollectionRequest>
{
    public ReconcileForecastCollectionRequestValidator()
    {
        RuleFor(x => x.ForecastDetailId).GreaterThan(0).WithMessage("El identificador de la partida proyectada es mandatorio.");
        RuleFor(x => x.ActualCollectedAmount).GreaterThanOrEqualTo(0).WithMessage("El importe efectivamente cobrado no puede ser negativo.");
        RuleFor(x => x.ReconciledByUsername).NotEmpty().MaximumLength(80).WithMessage("El usuario que concilia la cobranza es obligatorio.");
    }
}

public class CloseCollectionForecastRequestValidator : AbstractValidator<CloseCollectionForecastRequest>
{
    public CloseCollectionForecastRequestValidator()
    {
        RuleFor(x => x.ForecastId).GreaterThan(0).WithMessage("El identificador del pronóstico de cobranza es mandatorio.");
        RuleFor(x => x.ClosedByUsername).NotEmpty().MaximumLength(80).WithMessage("El usuario que autoriza el cierre de cobranza es obligatorio.");
    }
}

public class AttachRetailAddendaRequestValidator : AbstractValidator<AttachRetailAddendaRequest>
{
    public AttachRetailAddendaRequestValidator()
    {
        RuleFor(x => x.AccountsReceivableInvoiceId).GreaterThan(0).WithMessage("El identificador de la factura es mandatorio.");
        RuleFor(x => x.PurchaseOrderNumber).NotEmpty().MaximumLength(80).WithMessage("El número de orden de compra es mandatorio.");
    }
}

public class SaveBillingFrequencyRuleRequestValidator : AbstractValidator<SaveBillingFrequencyRuleRequest>
{
    public SaveBillingFrequencyRuleRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es mandatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El identificador del cliente es mandatorio.");
        RuleFor(x => x.CustomerCode).NotEmpty().MaximumLength(40).WithMessage("El código del cliente es mandatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.CutoffDayOfWeek).InclusiveBetween(1, 7).WithMessage("El día de corte debe ser un día válido de la semana (1=Lunes a 7=Domingo).");
        RuleFor(x => x.MaxConsolidatedAmountPerInvoice).GreaterThan(0).WithMessage("El importe máximo consolidado por factura debe ser mayor a cero.");
    }
}
