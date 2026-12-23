using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertTrailerAirBrakeInspectionLegacyRequestValidator : AbstractValidator<UpsertTrailerAirBrakeInspectionLegacyRequest>
{
    public UpsertTrailerAirBrakeInspectionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TrailerNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.InspectorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.StrokeMeasurementMmAxle1).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.StrokeMeasurementMmAxle2).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.LiningThicknessMmAxle1).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.LiningThicknessMmAxle2).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.AirPressureLeakPsiPerMin).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertChecklistInspectionSummaryLegacyRequestValidator : AbstractValidator<UpsertChecklistInspectionSummaryLegacyRequest>
{
    public UpsertChecklistInspectionSummaryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InspectionFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.InspectorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.PassedItemsCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FailedItemsCount).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpsertPreTripInspectionFollowUpLegacyRequestValidator : AbstractValidator<UpsertPreTripInspectionFollowUpLegacyRequest>
{
    public UpsertPreTripInspectionFollowUpLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InspectionId).GreaterThan(0);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.OperatorId).GreaterThan(0);
    }
}

public sealed class UpsertReeferThermographInventoryLegacyRequestValidator : AbstractValidator<UpsertReeferThermographInventoryLegacyRequest>
{
    public UpsertReeferThermographInventoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EquipmentCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SerialNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(60);
        RuleFor(x => x.SupportedZonesCount).GreaterThan(0);
        RuleFor(x => x.EngineHoursAccumulated).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.AuxiliaryTankCapacityLiters).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertYardUniformInventoryLegacyRequestValidator : AbstractValidator<UpsertYardUniformInventoryLegacyRequest>
{
    public UpsertYardUniformInventoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(60);
        RuleFor(x => x.YardLocation).NotEmpty().MaximumLength(120);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ReorderPoint).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0m);
    }
}

public sealed class RecordWarehouseProductKardexLegacyRequestValidator : AbstractValidator<RecordWarehouseProductKardexLegacyRequest>
{
    public RecordWarehouseProductKardexLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.WarehouseName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.MovementType).Must(t => t is "ENTRADA" or "SALIDA" or "INVENTARIO");
        RuleFor(x => x.QuantityDelta).GreaterThan(0m);
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0m);
    }
}
