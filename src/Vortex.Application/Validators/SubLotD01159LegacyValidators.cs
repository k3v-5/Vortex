using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertVendorComplianceDocumentLegacyRequestValidator : AbstractValidator<UpsertVendorComplianceDocumentLegacyRequest>
{
    public UpsertVendorComplianceDocumentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorId).GreaterThan(0);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.VendorRfc).NotEmpty().MinimumLength(12).MaximumLength(13);
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DocumentFolio).NotEmpty().MaximumLength(80);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ExpiryDateUtc).GreaterThanOrEqualTo(x => x.IssueDateUtc);
    }
}

public sealed class VerifyVendorComplianceDocumentLegacyRequestValidator : AbstractValidator<VerifyVendorComplianceDocumentLegacyRequest>
{
    public VerifyVendorComplianceDocumentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DocumentId).GreaterThan(0);
        RuleFor(x => x.VerifiedBy).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertPendingVinBillingItemLegacyRequestValidator : AbstractValidator<UpsertPendingVinBillingItemLegacyRequest>
{
    public UpsertPendingVinBillingItemLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClienteId).GreaterThan(0);
        RuleFor(x => x.ClienteFactura).NotEmpty().MaximumLength(180);
        RuleFor(x => x.FolioBitacora).NotEmpty().MaximumLength(50);
        RuleFor(x => x.IdVin).GreaterThan(0);
        RuleFor(x => x.Vin).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Importe).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.KmCliente).GreaterThanOrEqualTo(0m);
    }
}

public sealed class GeneratePreInvoiceFromPendingVinsLegacyRequestValidator : AbstractValidator<GeneratePreInvoiceFromPendingVinsLegacyRequest>
{
    public GeneratePreInvoiceFromPendingVinsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClienteId).GreaterThan(0);
        RuleFor(x => x.VinIds).NotEmpty();
        RuleForEach(x => x.VinIds).GreaterThan(0);
    }
}

public sealed class RecalculatePendingVinTariffsLegacyRequestValidator : AbstractValidator<RecalculatePendingVinTariffsLegacyRequest>
{
    public RecalculatePendingVinTariffsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VinIds).NotEmpty();
        RuleFor(x => x.MultiplierFactor).GreaterThan(0m);
    }
}

public sealed class UpsertPendingStampPreInvoiceLegacyRequestValidator : AbstractValidator<UpsertPendingStampPreInvoiceLegacyRequest>
{
    public UpsertPendingStampPreInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.ClientChannel).Must(c => c is "GENERAL" or "NISSAN");
        RuleFor(x => x.Serie).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.CustomerRfc).NotEmpty().MinimumLength(12).MaximumLength(13);
        RuleFor(x => x.BaseAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.FuelAdjustmentAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class AttachSupportToPendingStampPreInvoiceLegacyRequestValidator : AbstractValidator<AttachSupportToPendingStampPreInvoiceLegacyRequest>
{
    public AttachSupportToPendingStampPreInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PreInvoiceId).GreaterThan(0);
        RuleFor(x => x.SupportFileName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.FileExtension)
            .NotEmpty()
            .Must(ext => ext.Trim('.').ToLowerInvariant() is "xls" or "xlsx" or "pdf")
            .WithMessage("Tipo de archivo no valido.");
    }
}

public sealed class UpsertSettlementCfdiReportItemLegacyRequestValidator : AbstractValidator<UpsertSettlementCfdiReportItemLegacyRequest>
{
    public UpsertSettlementCfdiReportItemLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Serie).NotEmpty().MaximumLength(20);
        RuleFor(x => x.EmployeeCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.EmployeeRfc).NotEmpty().MinimumLength(12).MaximumLength(13);
        RuleFor(x => x.GrossAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TotalDeductions).GreaterThanOrEqualTo(0m).LessThanOrEqualTo(x => x.GrossAmount);
    }
}

public sealed class StampSettlementCfdiLegacyRequestValidator : AbstractValidator<StampSettlementCfdiLegacyRequest>
{
    public StampSettlementCfdiLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementIds).NotEmpty();
    }
}

public sealed class CancelSettlementCfdiLegacyRequestValidator : AbstractValidator<CancelSettlementCfdiLegacyRequest>
{
    public CancelSettlementCfdiLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementIds).NotEmpty();
        RuleFor(x => x.CancellationReasonCode).NotEmpty().MaximumLength(10);
    }
}

public sealed class UpsertWeeklyCashFlowForecastLegacyRequestValidator : AbstractValidator<UpsertWeeklyCashFlowForecastLegacyRequest>
{
    public UpsertWeeklyCashFlowForecastLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WeekYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.WeekNumber).InclusiveBetween(1, 53);
        RuleFor(x => x.FlowType).Must(t => t is "INGRESO" or "EGRESO");
        RuleFor(x => x.Category).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ProjectedAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.RealizedAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.CertaintyLevel).Must(c => c is "ALTO" or "MEDIO" or "BAJO");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(300);
    }
}
