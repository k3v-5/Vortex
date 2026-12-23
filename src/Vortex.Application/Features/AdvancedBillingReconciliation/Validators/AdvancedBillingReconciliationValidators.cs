using Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.AdvancedBillingReconciliation.Validators;

public class CreateMasterInvoiceCommandValidator : AbstractValidator<CreateMasterInvoiceCommand>
{
    public CreateMasterInvoiceCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.IssuerRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.ReceiverRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.ReceiverBusinessName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.CfdiType).NotEmpty().Must(t => t is "I" or "E" or "P" or "T");
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ExchangeRate).GreaterThan(0);
    }
}

public class CreateMasterInvoiceLineItemCommandValidator : AbstractValidator<CreateMasterInvoiceLineItemCommand>
{
    public CreateMasterInvoiceLineItemCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MasterInvoiceId).GreaterThan(0);
        RuleFor(x => x.SatProductServiceCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.SatUnitCode).NotEmpty().MaximumLength(10);
        RuleFor(x => x.ItemDescription).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
    }
}

public class CreateXmlIngestionBatchCommandValidator : AbstractValidator<CreateXmlIngestionBatchCommand>
{
    public CreateXmlIngestionBatchCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BatchFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.BatchType).NotEmpty().Must(b => b is "INGRESO" or "EGRESO" or "COMPLEMENTO_PAGO");
        RuleFor(x => x.PackageFileName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.TotalFilesCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TotalBatchAmount).GreaterThanOrEqualTo(0);
    }
}

public class CreatePendingDocumentAlertCommandValidator : AbstractValidator<CreatePendingDocumentAlertCommand>
{
    public CreatePendingDocumentAlertCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SourceFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.PendingAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AlertSeverity).NotEmpty().Must(s => s is "BAJO" or "MEDIO" or "CRITICO");
    }
}

public class CreatePaymentReconciliationCommandValidator : AbstractValidator<CreatePaymentReconciliationCommand>
{
    public CreatePaymentReconciliationCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MasterInvoiceId).GreaterThan(0);
        RuleFor(x => x.PaymentComplementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PaidAmount).GreaterThan(0);
        RuleFor(x => x.InstallmentNumber).GreaterThan(0);
    }
}

public class CreateCustomerDebitNoteCommandValidator : AbstractValidator<CreateCustomerDebitNoteCommand>
{
    public CreateCustomerDebitNoteCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DebitNoteFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.DebitReasonCategory).NotEmpty().Must(c => c is "DEMORAS_ESTADIAS" or "MANIOBRA_EXTRAORDINARIA" or "DANO_MERCANCIA" or "DIFERENCIA_TARIFA");
        RuleFor(x => x.DebitAmount).GreaterThan(0);
    }
}

public class CreateBillingFrequencyCommandValidator : AbstractValidator<CreateBillingFrequencyCommand>
{
    public CreateBillingFrequencyCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.FrequencyCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CutoffDay).InclusiveBetween(1, 31);
        RuleFor(x => x.PaymentTermsDays).GreaterThanOrEqualTo(0);
    }
}

public class CreateVendorObservationCommandValidator : AbstractValidator<CreateVendorObservationCommand>
{
    public CreateVendorObservationCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ObservationCategory).NotEmpty().Must(c => c is "DISCREPANCIA_MONTOS" or "RFC_ERRONEO" or "UUID_DUPLICADO" or "FALTA_ORDEN_COMPRA" or "CFDI_CANCELADO");
    }
}
