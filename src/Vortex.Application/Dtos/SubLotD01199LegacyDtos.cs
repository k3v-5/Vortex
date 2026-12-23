using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1076: brwReporteDeComprobacionCajaChica.aspx
// ============================================================================

public record PettyCashClearanceReportItemLegacyDto(
    int Id,
    string MovementFolio,
    int PettyCashBoxId,
    string PettyCashBoxName,
    string ApplicantName,
    string ConceptName,
    decimal RequestedAmount,
    decimal VerifiedAmount,
    decimal PendingBalance,
    DateTime MovementDateUtc,
    string Status,
    string PayrollAdjustmentType,
    string PolicyNumber,
    string ClearanceActionNote);

public record PettyCashClearanceReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalRequestedAmount,
    decimal TotalVerifiedAmount,
    decimal TotalPendingBalance,
    IReadOnlyList<PettyCashClearanceReportItemLegacyDto> Items);

// ============================================================================
// L1077: brwReporteDeEnvios.aspx & L1078: brwreportedepositosviaticos.aspx
// ============================================================================

public record DispatchShipmentReportItemLegacyDto(
    int AdvanceId,
    string AdvanceFolio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string OperatorName,
    string UnitEconomicNumber,
    string RouteName,
    DateTime RequestDateUtc,
    decimal RequestedAmount,
    decimal DisbursedAmount,
    string Currency,
    string Status,
    string Observations);

public record DispatchShipmentsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalAmount,
    IReadOnlyList<DispatchShipmentReportItemLegacyDto> Items);

public record ChangeDispatchShipmentDateLegacyRequest(
    int CompanyId,
    int AdvanceId,
    string OriginType,
    DateTime NewDateUtc,
    string? PerformedBy = null);

public record ChangeDispatchShipmentDateResultLegacyDto(
    int AdvanceId,
    DateTime UpdatedDateUtc,
    string Message);

public record TravelExpenseDepositReportItemLegacyDto(
    int DepositId,
    string Folio,
    int OperatorEmployeeId,
    string OperatorName,
    string UnitEconomicNumber,
    string RouteName,
    string OriginCity,
    string DestinationCity,
    DateTime RequestDateUtc,
    DateTime? DisbursedAtUtc,
    decimal RequestedAmount,
    decimal AuthorizedAmount,
    decimal DisbursedAmount,
    decimal BalanceAmount,
    string BankDepositReference,
    string Status);

public record TravelExpenseDepositsReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalAuthorizedAmount,
    decimal TotalDisbursedAmount,
    IReadOnlyList<TravelExpenseDepositReportItemLegacyDto> Items);

// ============================================================================
// L1079: brwReporteDepreciacionUnidad.aspx
// ============================================================================

public record UnitDepreciationReportItemLegacyDto(
    int LedgerRecordId,
    int FiscalYear,
    int FiscalPeriodMonth,
    int AssetId,
    string AssetIdentifier,
    string AssetDescription,
    decimal AcquisitionCostMoi,
    decimal PriorAccumulatedDepreciation,
    decimal MonthlyDepreciationAmount,
    decimal NewAccumulatedDepreciation,
    decimal CurrentBookValue,
    decimal AppliedMonthlyPercentage,
    int AccountingPolicyId,
    string AccountingPolicyFolio,
    string PolicyStatus,
    bool HasPolicy,
    bool CanCancel,
    bool CanGenerateThisMonth);

public record GenerateUnitDepreciationPolicyLegacyRequest(
    int CompanyId,
    int AssetId,
    string AssetIdentifier,
    string AssetDescription,
    decimal AcquisitionCostMoi,
    decimal AnnualRatePercentage,
    int? FiscalYear = null,
    int? FiscalPeriodMonth = null,
    string? PerformedBy = null);

public record UnitDepreciationPolicyActionResultLegacyDto(
    int LedgerRecordId,
    int AccountingPolicyId,
    string PolicyStatus,
    string Message);

// ============================================================================
// L1080: brwReportedeReorden.aspx
// ============================================================================

public record ReorderPointItemLegacyDto(
    long StockItemId,
    long WarehouseStoreId,
    string WarehouseCode,
    long ProductId,
    string ProductCode,
    string Description,
    string UnitOfMeasure,
    decimal CurrentPhysicalStock,
    decimal MinimumStock,
    decimal MaximumStock,
    decimal ReorderPoint,
    decimal SuggestedOrderQuantity,
    decimal LastPurchaseCost);

public record ReorderPointRequisitionLineLegacyRequest(
    long StockItemId,
    decimal Quantity);

public record GenerateReorderRequisitionLegacyRequest(
    int CompanyId,
    int RequesterId,
    string RequesterName,
    string DestinationType,
    string CostCenterOrUnit,
    bool ChargeToOperator,
    IReadOnlyList<ReorderPointRequisitionLineLegacyRequest> Lines,
    string? Observations = null,
    string? PerformedBy = null);

public record GenerateReorderRequisitionResultLegacyDto(
    int RequisitionId,
    string Folio,
    int IncludedLinesCount,
    IReadOnlyList<string> IncludedProductCodes,
    string Message);

// ============================================================================
// L1081: brwreportedesgastefrenosremolque.aspx
// ============================================================================

public record TrailerBrakeWearItemLegacyDto(
    int InspectionId,
    string Folio,
    string TrailerNumber,
    DateTime InspectionDateUtc,
    string InspectorName,
    decimal StrokeMeasurementMmAxle1,
    decimal StrokeMeasurementMmAxle2,
    decimal LiningThicknessMmAxle1,
    decimal LiningThicknessMmAxle2,
    decimal AirPressureLeakPsiPerMin,
    bool Nom068Compliant,
    bool IsCriticalWear,
    string Verdict);

public record TrailerBrakeWearReportResultLegacyDto(
    int CompanyId,
    int TotalInspections,
    int CriticalBrakeWearCount,
    int Nom068NonCompliantCount,
    decimal LiningWearThresholdMm,
    IReadOnlyList<TrailerBrakeWearItemLegacyDto> Items);
