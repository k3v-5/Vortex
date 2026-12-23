using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record TireInspectionLegacyLookupItemDto(
    int Id,
    string Name,
    string? Code = null);

public sealed record TireInspectionLegacyCatalogsDto(
    IReadOnlyList<TireInspectionLegacyLookupItemDto> Branches,
    IReadOnlyList<TireInspectionLegacyLookupItemDto> Warehouses,
    IReadOnlyList<TireInspectionLegacyLookupItemDto> Damages,
    IReadOnlyList<string> MovementTypes,
    IReadOnlyList<int> Positions,
    IReadOnlyList<int> Depths,
    bool OdometerReadOnlyByPolicy);

public sealed record TireLastSnapshotLegacyDto(
    int TireId,
    string EconomicNumber,
    string SerialNumber,
    string CurrentStatus,
    int? UnitId,
    string UnitEconomicNumber,
    int CurrentPosition,
    decimal CurrentDepthMm,
    decimal CurrentPressurePsi,
    decimal LastUnitOdometerKm,
    decimal AccumulatedKm);

public sealed record TireInspectionLegacyDetailDto(
    int Id,
    int CompanyId,
    int TireId,
    string TireEconomicNumber,
    int UnitId,
    string UnitEconomicNumber,
    string MovementType,
    int PositionNumber,
    decimal DepthValue,
    decimal PressurePsi,
    decimal UnitOdometerKm,
    decimal TireOdometerKm,
    decimal KilometersTraveled,
    int? BranchId,
    int? WarehouseId,
    int? DamageId,
    int? InspectorEmployeeId,
    string InspectorName,
    int? OperatorEmployeeId,
    int? ProviderId,
    string ProviderName,
    string Observations,
    DateTime InspectionDateUtc,
    string TireStatus);

public sealed record SaveTireInspectionLegacyRequest(
    int? Id,
    int? CompanyId,
    int TireId,
    int UnitId,
    string? UnitName,
    string MovementType,
    int PositionNumber,
    decimal DepthValue,
    decimal PressurePsi,
    decimal UnitOdometerKm,
    decimal TireOdometerKm,
    decimal KilometersTraveled,
    int? BranchId,
    int? WarehouseId,
    int? DamageId,
    int InspectorEmployeeId,
    string? InspectorName,
    int? OperatorEmployeeId,
    int? ProviderId,
    string? ProviderName,
    string? Observations,
    DateTime? InspectionDateUtc,
    string? User);

public sealed record SaveTireInspectionLegacyResultDto(
    int Id,
    string MovementType,
    string TireStatus,
    string Message,
    TireInspectionLegacyDetailDto Detail);

public sealed record PreTripFormatActivityLegacyDto(
    int ActivityId,
    int FormatNumber,
    int SequenceOrder,
    string ActivityName,
    string CategoryCode);

public sealed record PreTripChecklistRowLegacyDto(
    int Id,
    int ActivityId,
    int ActivitySequence,
    string ActivityName,
    bool IsOk,
    bool IsNotGoodNg,
    string Comments);

public sealed record PreTripInspectionLegacyDto(
    int Id,
    int CompanyId,
    string PreTripFolio,
    int UnitId,
    string UnitEconomicNumber,
    int OperatorId,
    string OperatorName,
    DateTime InspectionDateTimeUtc,
    double OdometerKm,
    int FormatNumber,
    int LegacyStatusReg,
    string SemaphoreChoice,
    string TrafficLightStatus,
    bool IsApprovedForDispatch,
    bool RequiresImmediateShopWorkOrder,
    string Comments,
    IReadOnlyList<PreTripChecklistRowLegacyDto> Items);

public sealed record SavePreTripChecklistItemLegacyRequest(
    int ActivityId,
    int? ActivitySequence,
    string? ActivityName,
    bool IsOk,
    bool IsNotGoodNg,
    string? Comments);

public sealed record SavePreTripInspectionLegacyRequest(
    int? Id,
    int? CompanyId,
    int UnitId,
    string? UnitEconomicNumber,
    int OperatorId,
    string? OperatorName,
    DateTime? InspectionDateTimeUtc,
    double OdometerKm,
    int? FormatNumber,
    string? SemaphoreChoice,
    string? Comments,
    string? User,
    IReadOnlyList<SavePreTripChecklistItemLegacyRequest> Items);

public sealed record SavePreTripInspectionLegacyResultDto(
    int Id,
    int LegacyStatusReg,
    string TrafficLightStatus,
    string Message,
    PreTripInspectionLegacyDto Detail);

public sealed record MaintenanceTaskSupplyLegacyItemDto(
    int Id,
    int TaskId,
    int PartId,
    string PartItemCode,
    string PartDescription,
    int WarehouseId,
    int MeasurementUnitId,
    string UnitOfMeasure,
    decimal Quantity,
    bool IsMandatoryReplacement,
    bool IsActive);

public sealed record MaintenanceTaskSupplyHeaderLegacyDto(
    int TaskId,
    string TaskCode,
    string TaskName,
    string Description,
    IReadOnlyList<MaintenanceTaskSupplyLegacyItemDto> Supplies);

public sealed record SaveMaintenanceTaskSupplyLegacyRequest(
    int? Id,
    int? CompanyId,
    int TaskId,
    int PartId,
    string? PartItemCode,
    string? PartDescription,
    int? WarehouseId,
    int MeasurementUnitId,
    string? UnitOfMeasure,
    decimal Quantity,
    bool IsMandatoryReplacement = true,
    string? User = null);

public sealed record SaveMaintenanceTaskSupplyLegacyResultDto(
    int Id,
    string Message,
    MaintenanceTaskSupplyLegacyItemDto Detail);
