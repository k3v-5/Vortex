using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveCrmCompanyDirectoryLegacyRequestValidator : AbstractValidator<SaveCrmCompanyDirectoryLegacyRequest>
{
    public SaveCrmCompanyDirectoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CommercialName).NotEmpty().WithMessage("Nombre comercial es obligatorio.").MaximumLength(180);
        RuleFor(x => x.CompanyTypeId).GreaterThan(0);
        RuleFor(x => x.CompanyTypeName).NotEmpty().WithMessage("Tipo de empresa es obligatorio.").MaximumLength(80);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertWarehousePurchaseEntryLegacyRequestValidator : AbstractValidator<UpsertWarehousePurchaseEntryLegacyRequest>
{
    public UpsertWarehousePurchaseEntryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PurchaseOrderFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.PartDescription).NotEmpty().MaximumLength(200);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.WarehouseName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.OrderedQty).GreaterThan(0m);
        RuleFor(x => x.ReceivedQty).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertSettlementReceiptEmailLegacyRequestValidator : AbstractValidator<UpsertSettlementReceiptEmailLegacyRequest>
{
    public UpsertSettlementReceiptEmailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementId).GreaterThan(0);
        RuleFor(x => x.SettlementFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SendSettlementReceiptsEmailLegacyRequestValidator : AbstractValidator<SendSettlementReceiptsEmailLegacyRequest>
{
    public SendSettlementReceiptsEmailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementIds).NotEmpty().WithMessage("Debe seleccionar al menos un recibo para poder enviar por correo.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertPermitCarrierEquipmentLegacyRequestValidator : AbstractValidator<UpsertPermitCarrierEquipmentLegacyRequest>
{
    public UpsertPermitCarrierEquipmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.LicensePlate).NotEmpty().MaximumLength(30);
        RuleFor(x => x.DriverFullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DriverLicenseNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.InsuranceCarrier).NotEmpty().MaximumLength(120);
        RuleFor(x => x.InsurancePolicyNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertCostCenterSpecificationLegacyRequestValidator : AbstractValidator<UpsertCostCenterSpecificationLegacyRequest>
{
    public UpsertCostCenterSpecificationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SpecCategory)
            .Must(c => c?.Trim().ToUpperInvariant() is "BASE" or "MADRINA" or "TRABAJADOR")
            .WithMessage("SpecCategory debe ser BASE, MADRINA o TRABAJADOR.");
        RuleFor(x => x.EntityName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.CostCenterCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertIncomeStatementLineLegacyRequestValidator : AbstractValidator<UpsertIncomeStatementLineLegacyRequest>
{
    public UpsertIncomeStatementLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReportConfigId).GreaterThan(0);
        RuleFor(x => x.PeriodYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.PeriodMonth).InclusiveBetween(1, 12);
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
