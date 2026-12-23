using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveKpiChartGroupPermissionLegacyRequestValidator : AbstractValidator<SaveKpiChartGroupPermissionLegacyRequest>
{
    public SaveKpiChartGroupPermissionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.GroupId).GreaterThan(0);
        RuleFor(x => x.GroupName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.KpiChartCode).NotEmpty().MaximumLength(100);
        RuleFor(x => x.KpiChartTitle).NotEmpty().MaximumLength(160);
    }
}

public sealed class UpsertAssignedToolLoanLegacyRequestValidator : AbstractValidator<UpsertAssignedToolLoanLegacyRequest>
{
    public UpsertAssignedToolLoanLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.ToolId).GreaterThan(0);
        RuleFor(x => x.ToolName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.AssignedQty).GreaterThan(0m);
    }
}

public sealed class ReturnAssignedToolLegacyRequestValidator : AbstractValidator<ReturnAssignedToolLegacyRequest>
{
    public ReturnAssignedToolLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.LoanId).GreaterThan(0);
        RuleFor(x => x.ReturnQty).GreaterThan(0m);
    }
}

public sealed class UpsertTripLogTrackingHistoryLegacyRequestValidator : AbstractValidator<UpsertTripLogTrackingHistoryLegacyRequest>
{
    public UpsertTripLogTrackingHistoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ChannelMode).Must(m => m is "OPERATIVA" or "LOGISTICA");
        RuleFor(x => x.BitacoraFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.OdometerKm).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertYardMovementHistoryLegacyRequestValidator : AbstractValidator<UpsertYardMovementHistoryLegacyRequest>
{
    public UpsertYardMovementHistoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.OriginLocation).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DestinationLocation).NotEmpty().MaximumLength(120);
        RuleFor(x => x.MovementType).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.BusinessUnit).NotEmpty().MaximumLength(80);
    }
}

public sealed class RecordGpsUnitPositionLegacyRequestValidator : AbstractValidator<RecordGpsUnitPositionLegacyRequest>
{
    public RecordGpsUnitPositionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Latitude).InclusiveBetween(-90m, 90m);
        RuleFor(x => x.Longitude).InclusiveBetween(-180m, 180m);
        RuleFor(x => x.IgnitionStatus).Must(s => s is "ON" or "OFF");
        RuleFor(x => x.SpeedKmh).GreaterThanOrEqualTo(0m);
    }
}
