using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertUnitTraceabilityMovementLegacyRequestValidator : AbstractValidator<UpsertUnitTraceabilityMovementLegacyRequest>
{
    public UpsertUnitTraceabilityMovementLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SourceMovementId).GreaterThan(0);
        RuleFor(x => x.ActionCategory).Must(a => a is "MTTO" or "PATIO" or "TRANSFER" or "BITACORA");
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.MovementType).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UnitCategory).NotEmpty().MaximumLength(30);
    }
}

public sealed class UpsertUnitAccessoryHistoryLegacyRequestValidator : AbstractValidator<UpsertUnitAccessoryHistoryLegacyRequest>
{
    public UpsertUnitAccessoryHistoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TransactionFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.AccessoriesSummary).NotEmpty().MaximumLength(400);
    }
}

public sealed class UpsertTravelExpenseReceiptHistoryLegacyRequestValidator : AbstractValidator<UpsertTravelExpenseReceiptHistoryLegacyRequest>
{
    public UpsertTravelExpenseReceiptHistoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VoucherFolio).GreaterThan(0);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(160);
        RuleFor(x => x.ReceiptAmount).GreaterThan(0m);
        RuleFor(x => x.AuthorizedAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertWarehouseStockEntryHistoryLegacyRequestValidator : AbstractValidator<UpsertWarehouseStockEntryHistoryLegacyRequest>
{
    public UpsertWarehouseStockEntryHistoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.WarehouseName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ItemName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.Quantity).GreaterThan(0m);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertTrailerSuspensionHistoryLegacyRequestValidator : AbstractValidator<UpsertTrailerSuspensionHistoryLegacyRequest>
{
    public UpsertTrailerSuspensionHistoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TrailerNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SuspensionType).NotEmpty().MaximumLength(60);
        RuleFor(x => x.RideHeightTargetMm).GreaterThan(0m);
        RuleFor(x => x.RideHeightActualMm).GreaterThan(0m);
        RuleFor(x => x.AirBagCondition).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ShockAbsorberStatus).NotEmpty().MaximumLength(40);
        RuleFor(x => x.AxleAlignmentDeviationDegrees).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertHomeOfficeRequestLegacyRequestValidator : AbstractValidator<UpsertHomeOfficeRequestLegacyRequest>
{
    public UpsertHomeOfficeRequestLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PayrollNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.StartTime).NotEmpty().MaximumLength(10);
        RuleFor(x => x.EndTime).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Hours).GreaterThan(0m);
    }
}

public sealed class ProcessHomeOfficeAuthorizationLegacyRequestValidator : AbstractValidator<ProcessHomeOfficeAuthorizationLegacyRequest>
{
    public ProcessHomeOfficeAuthorizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestId).GreaterThan(0);
        RuleFor(x => x.ApprovalStage).Must(s => s is "JEFE" or "RH");
    }
}
