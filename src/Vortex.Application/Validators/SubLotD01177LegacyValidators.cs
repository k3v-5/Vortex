using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveVendorPurchaseOrderBrowseLegacyRequestValidator : AbstractValidator<SaveVendorPurchaseOrderBrowseLegacyRequest>
{
    public SaveVendorPurchaseOrderBrowseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PurchaseOrderId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SaveBillableMaintenanceOrderLegacyRequestValidator : AbstractValidator<SaveBillableMaintenanceOrderLegacyRequest>
{
    public SaveBillableMaintenanceOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MaintenanceOrderId).GreaterThan(0);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkshopName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.QuotedHours).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.LaborAndPartsTotal).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpdateMaintenanceOrderQuotedHoursLegacyRequestValidator : AbstractValidator<UpdateMaintenanceOrderQuotedHoursLegacyRequest>
{
    public UpdateMaintenanceOrderQuotedHoursLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RecordId).GreaterThan(0);
        RuleFor(x => x.QuotedHours).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SaveMassPaymentCandidateInvoiceLegacyRequestValidator : AbstractValidator<SaveMassPaymentCandidateInvoiceLegacyRequest>
{
    public SaveMassPaymentCandidateInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.TotalAmount).GreaterThan(0m);
        RuleFor(x => x.PendingBalance).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SaveDirectDepositPendingPolicyLegacyRequestValidator : AbstractValidator<SaveDirectDepositPendingPolicyLegacyRequest>
{
    public SaveDirectDepositPendingPolicyLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DepositId).GreaterThan(0);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public sealed class SaveMonitoringPanelIndicatorLegacyRequestValidator : AbstractValidator<SaveMonitoringPanelIndicatorLegacyRequest>
{
    public SaveMonitoringPanelIndicatorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SectionType).NotEmpty().MaximumLength(30);
    }
}
