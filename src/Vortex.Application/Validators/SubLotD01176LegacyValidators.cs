using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SavePendingTaskNotificationLegacyRequestValidator : AbstractValidator<SavePendingTaskNotificationLegacyRequest>
{
    public SavePendingTaskNotificationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UserLogin).NotEmpty().MaximumLength(80);
        RuleFor(x => x.PendingCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(240);
        RuleFor(x => x.LinkUrl).NotEmpty().MaximumLength(180);
        RuleFor(x => x.ScreenCode).NotEmpty().MaximumLength(80);
    }
}

public sealed class SaveMyScaniaUnitQueueLegacyRequestValidator : AbstractValidator<SaveMyScaniaUnitQueueLegacyRequest>
{
    public SaveMyScaniaUnitQueueLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ScaniaUnitId).NotEmpty().MaximumLength(30);
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Vin).NotEmpty().MaximumLength(40);
    }
}

public sealed class SavePurchaseOrderStaggeredApprovalLegacyRequestValidator : AbstractValidator<SavePurchaseOrderStaggeredApprovalLegacyRequest>
{
    public SavePurchaseOrderStaggeredApprovalLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PurchaseOrderId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.UnitImportAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePurchaseOrderPartidaMonitorLegacyRequestValidator : AbstractValidator<SavePurchaseOrderPartidaMonitorLegacyRequest>
{
    public SavePurchaseOrderPartidaMonitorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PurchaseOrderId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.OrderedQuantity).GreaterThan(0m);
        RuleFor(x => x.DeliveredQuantity).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0m);
    }
}
