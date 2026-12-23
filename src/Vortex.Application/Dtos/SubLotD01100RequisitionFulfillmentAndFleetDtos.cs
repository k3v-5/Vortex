using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record FulfillmentWarehouseOptionDto(
    long Id,
    string Code,
    string Name);

public sealed record RequisitionFulfillmentItemDto(
    int Id,
    int RequisitionId,
    int SupplyItemId,
    string ItemCode,
    string Description,
    long WarehouseId,
    string WarehouseName,
    string UnitOfMeasure,
    decimal QuantityRequested,
    decimal QuantityDispensed,
    decimal PendingQuantity,
    decimal AvailableStock,
    decimal EstimatedUnitPrice,
    bool RequiresSerialTracking,
    string Status,
    string Observations,
    DateTime? AuthorizedAtUtc,
    string? AuthorizedBy);

public sealed record RequisitionFulfillmentHistoryDto(
    int Id,
    int RequisitionId,
    int RequisitionItemId,
    long WarehouseId,
    string WarehouseName,
    string ItemDescription,
    decimal QuantityDispatched,
    decimal UnitPrice,
    decimal TotalAmount,
    string SerialNumbersCsv,
    string DispatchedBy,
    DateTime DispatchedAtUtc,
    string Notes,
    string Status);

public sealed record RequisitionFulfillmentDetailDto(
    int RequisitionId,
    int CompanyId,
    string Folio,
    string RequestDateText,
    string RequiredDateText,
    string RequesterName,
    string Observations,
    string Status,
    IReadOnlyList<FulfillmentWarehouseOptionDto> Warehouses,
    IReadOnlyList<RequisitionFulfillmentItemDto> Items,
    IReadOnlyList<RequisitionFulfillmentHistoryDto> DispatchHistory);

public sealed record AuthorizeRequisitionItemFulfillmentRequest(
    int CompanyId,
    int RequisitionItemId,
    string? Comments,
    string? User);

public sealed record DispatchRequisitionItemRequest(
    int CompanyId,
    int RequisitionId,
    int RequisitionItemId,
    long WarehouseId,
    decimal QuantityToDispatch,
    string? StagingToken,
    string? SerialNumbersCsv,
    string? Notes,
    string? User);

public sealed record DispatchRequisitionItemResultDto(
    bool RequiresSerialCapture,
    string? StagingToken,
    string Message,
    RequisitionFulfillmentHistoryDto? Dispatch,
    RequisitionFulfillmentDetailDto? Detail);

public sealed record SaveSuspensionCalibrationLegacyRequest(
    long? Id,
    long CompanyId,
    long? TrailerBrakeOrderId,
    string TrailerNumber,
    string SuspensionType,
    decimal RideHeightTargetMm,
    decimal RideHeightActualMm,
    string AirBagCondition,
    string ShockAbsorberStatus,
    decimal AxleAlignmentDeviationDegrees,
    string CalibratedBy);

public sealed record SaveSuspensionCalibrationLegacyResultDto(
    int ActionResult,
    string Message,
    SuspensionCalibrationDto Calibration);

public sealed record OperatorWageScaleLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    string ScaleType,
    DateTime EffectiveDate,
    bool IsActive,
    int MatrixRuleCount);

public sealed record SaveOperatorWageScaleLegacyRequest(
    int? Id,
    int CompanyId,
    string Name,
    string Description,
    string? Code,
    string? ScaleType,
    DateTime? EffectiveDate,
    string? User);

public sealed record SaveOperatorWageScaleLegacyResultDto(
    int ActionResult,
    string Message,
    OperatorWageScaleLegacyDto WageScale);

public sealed record TirePatchRepairTypeDto(
    int Id,
    int CompanyId,
    string Name,
    string Description,
    decimal DefaultCost,
    string Status);

public sealed record SaveTirePatchRepairTypeRequest(
    int? Id,
    int CompanyId,
    string Name,
    string? Description,
    decimal DefaultCost,
    string? User);

public sealed record TireRoadsideRepairLegacyDto(
    int Id,
    int CompanyId,
    string ServiceFolio,
    int? SupplierId,
    string SupplierName,
    int? OperatorId,
    string OperatorName,
    string TireCode,
    string UnitPlate,
    int PositionNumber,
    string PositionCode,
    string RouteLocation,
    DateTime ServiceDateUtc,
    int? RepairTypeCatalogId,
    string RepairTypeName,
    decimal Cost,
    string EvidenceFileName,
    bool HasEvidencePhoto,
    bool OperatorReimbursement,
    bool SupplierPayment,
    string Status,
    string? DigitalSealSha256);

public sealed record SaveTireRoadsideRepairLegacyRequest(
    int? Id,
    int CompanyId,
    int? SupplierId,
    string? SupplierName,
    int? OperatorId,
    string? OperatorName,
    string? TireCode,
    string? UnitPlate,
    int PositionNumber,
    string RouteLocation,
    DateTime ServiceDateUtc,
    int? RepairTypeCatalogId,
    string? RepairTypeName,
    decimal Cost,
    string? EvidenceFileName,
    string? EvidenceContentBase64,
    bool OperatorReimbursement,
    bool SupplierPayment,
    string? User);

public sealed record SaveTireRoadsideRepairLegacyResultDto(
    int ActionResult,
    string Message,
    TireRoadsideRepairLegacyDto Repair);
