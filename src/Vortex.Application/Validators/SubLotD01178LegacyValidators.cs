using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveMonitoringPanelV3IndicatorLegacyRequestValidator : AbstractValidator<SaveMonitoringPanelV3IndicatorLegacyRequest>
{
    public SaveMonitoringPanelV3IndicatorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SectionType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.TimerRefreshIntervalMs).GreaterThan(0);
    }
}

public sealed class SaveAccountingParameterConfigLegacyRequestValidator : AbstractValidator<SaveAccountingParameterConfigLegacyRequest>
{
    public SaveAccountingParameterConfigLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.GroupName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.ParameterKey).NotEmpty().MaximumLength(120);
    }
}

public sealed class SaveVolumetricControlHeaderLegacyRequestValidator : AbstractValidator<SaveVolumetricControlHeaderLegacyRequest>
{
    public SaveVolumetricControlHeaderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AverageUnitFreightCostPerKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ContemplatedDestinationValue).NotEmpty().MaximumLength(200);
    }
}

public sealed class AddVolumetricControlSatProductLegacyRequestValidator : AbstractValidator<AddVolumetricControlSatProductLegacyRequest>
{
    public AddVolumetricControlSatProductLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ParameterId).GreaterThan(0);
        RuleFor(x => x.SatProductCode).NotEmpty().MaximumLength(15);
        RuleFor(x => x.ProductDescription).NotEmpty().MaximumLength(160);
    }
}

public sealed class SaveCxpInvoiceInstallmentLegacyRequestValidator : AbstractValidator<SaveCxpInvoiceInstallmentLegacyRequest>
{
    public SaveCxpInvoiceInstallmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CxpInvoiceId).GreaterThan(0);
        RuleFor(x => x.DeferredAmount).GreaterThan(0m);
        RuleFor(x => x.DebitAccountCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.CreditAccountCode).NotEmpty().MaximumLength(60);
    }
}

public sealed class SavePurchaseOrderLineReportLegacyRequestValidator : AbstractValidator<SavePurchaseOrderLineReportLegacyRequest>
{
    public SavePurchaseOrderLineReportLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderNumber).GreaterThan(0);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0m);
    }
}
