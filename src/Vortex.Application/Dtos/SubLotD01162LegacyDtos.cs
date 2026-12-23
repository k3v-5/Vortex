using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// L854: brwHistorialTrazabilidadUnidades.aspx
// =================================================================================================

public record UnitTraceabilityMovementLegacyDto(
    int Id,
    int CompanyId,
    int SourceMovementId,
    string ActionCategory,
    string UnitNumber,
    string MovementType,
    string UnitCategory,
    DateTime MovementDateUtc,
    string OriginLocation,
    string DestinationLocation,
    string OperatorName,
    string Observations,
    bool HasFollowUpObservations,
    string FollowUpPickerKey);

public record UpsertUnitTraceabilityMovementLegacyRequest(
    int Id,
    int CompanyId,
    int SourceMovementId,
    string ActionCategory,
    string UnitNumber,
    string MovementType,
    string UnitCategory,
    DateTime MovementDateUtc,
    string OriginLocation,
    string DestinationLocation,
    string OperatorName,
    string Observations,
    string User = "SYSTEM");

public record UnitTraceabilityFollowUpRouteLegacyDto(
    int Id,
    int SourceMovementId,
    string ActionCategory,
    bool HasFollowUpPicker,
    string PickerKey,
    string Message);

// =================================================================================================
// L855: brwHistoricoAccesorios.aspx
// =================================================================================================

public record UnitAccessoryHistoryLegacyDto(
    int Id,
    int CompanyId,
    string TransactionFolio,
    string UnitNumber,
    string OperatorName,
    string AccessoriesSummary,
    DateTime AssignedDateUtc,
    string CreatedByUser,
    string QrPayload);

public record UpsertUnitAccessoryHistoryLegacyRequest(
    int Id,
    int CompanyId,
    string TransactionFolio,
    string UnitNumber,
    string OperatorName,
    string AccessoriesSummary,
    DateTime AssignedDateUtc,
    string User = "SYSTEM");

// =================================================================================================
// L856: brwHistoricoComprobantesViaticos.aspx
// =================================================================================================

public record TravelExpenseReceiptHistoryLegacyDto(
    int Id,
    int CompanyId,
    int VoucherFolio,
    string WorkerName,
    string Destination,
    DateTime ReceiptDateUtc,
    string Concept,
    decimal ReceiptAmount,
    decimal AuthorizedAmount,
    string Status);

public record TravelExpenseReceiptHistorySummaryLegacyDto(
    int TotalCount,
    decimal TotalReceiptAmount,
    decimal TotalAuthorizedAmount,
    List<TravelExpenseReceiptHistoryLegacyDto> Items);

public record UpsertTravelExpenseReceiptHistoryLegacyRequest(
    int Id,
    int CompanyId,
    int VoucherFolio,
    string WorkerName,
    string Destination,
    DateTime ReceiptDateUtc,
    string Concept,
    decimal ReceiptAmount,
    decimal AuthorizedAmount,
    string Status,
    string User = "SYSTEM");

// =================================================================================================
// L857: brwHistoricoEntradasAlmacen.aspx
// =================================================================================================

public record WarehouseStockEntryHistoryLegacyDto(
    int Id,
    int CompanyId,
    int WarehouseId,
    string WarehouseName,
    string ItemCode,
    string ItemName,
    decimal StockBefore,
    decimal Quantity,
    decimal StockAfter,
    decimal UnitPrice,
    DateTime EntryDateUtc,
    string Status,
    string AuthorizedBy);

public record UpsertWarehouseStockEntryHistoryLegacyRequest(
    int Id,
    int CompanyId,
    int WarehouseId,
    string WarehouseName,
    string ItemCode,
    string ItemName,
    decimal StockBefore,
    decimal Quantity,
    decimal UnitPrice,
    DateTime EntryDateUtc,
    string User = "SYSTEM");

public record AuthorizeWarehouseStockEntryLegacyRequest(
    int CompanyId,
    int EntryId,
    bool Approve,
    string User = "SYSTEM");

// =================================================================================================
// L858: brwhistoricosuspensionesremolque.aspx
// =================================================================================================

public record TrailerSuspensionHistoryLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    string TrailerNumber,
    string SuspensionType,
    decimal RideHeightTargetMm,
    decimal RideHeightActualMm,
    decimal RideHeightVarianceMm,
    string AirBagCondition,
    string ShockAbsorberStatus,
    decimal AxleAlignmentDeviationDegrees,
    bool RequiresAdjustment,
    string CalibratedBy,
    DateTime InspectionDateUtc,
    string Status);

public record UpsertTrailerSuspensionHistoryLegacyRequest(
    int Id,
    int CompanyId,
    string Folio,
    string TrailerNumber,
    string SuspensionType,
    decimal RideHeightTargetMm,
    decimal RideHeightActualMm,
    string AirBagCondition,
    string ShockAbsorberStatus,
    decimal AxleAlignmentDeviationDegrees,
    string CalibratedBy,
    DateTime InspectionDateUtc,
    string Status,
    string User = "SYSTEM");

// =================================================================================================
// L859: brwHomeOfficeAutoriza.aspx
// =================================================================================================

public record HomeOfficeAuthorizationLegacyDto(
    int Id,
    int CompanyId,
    string PayrollNumber,
    int WorkerId,
    string WorkerName,
    DateTime RequestDateUtc,
    string StartTime,
    string EndTime,
    decimal Hours,
    bool SupervisorApproved,
    DateTime? SupervisorApprovedAtUtc,
    string? SupervisorApprovedBy,
    bool HrApproved,
    DateTime? HrApprovedAtUtc,
    string? HrApprovedBy,
    bool CanSupervisorApprove,
    bool CanSupervisorRevoke,
    bool CanHrApprove,
    bool CanHrRevoke);

public record UpsertHomeOfficeRequestLegacyRequest(
    int Id,
    int CompanyId,
    string PayrollNumber,
    int WorkerId,
    string WorkerName,
    DateTime RequestDateUtc,
    string StartTime,
    string EndTime,
    decimal Hours,
    string User = "SYSTEM");

public record ProcessHomeOfficeAuthorizationLegacyRequest(
    int CompanyId,
    int RequestId,
    string ApprovalStage,
    bool Approve,
    string User = "SYSTEM");
