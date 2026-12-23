using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1112, L1119, L1120, L1121, L1122, L1125, L1126: Payroll & Operators
// ============================================================================

public record LasherRayaReportItemLegacyDto(
    int ReceiptId,
    int PayrollPeriodId,
    string PeriodCode,
    string PeriodType,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string JobTitle,
    string Department,
    DateTime ReceiptDateUtc,
    decimal DaysWorked,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPay,
    string Status);

public record LasherRayaReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalPerceptionsMxn,
    decimal TotalDeductionsMxn,
    decimal TotalNetPayMxn,
    IReadOnlyList<LasherRayaReportItemLegacyDto> Items);

public record PayrollConceptsReportItemLegacyDto(
    int ReceiptItemId,
    int PayrollReceiptId,
    string ReceiptFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime ReceiptDateUtc,
    string ItemType,
    string ConceptCode,
    string SatCode,
    string Description,
    decimal Amount,
    decimal TaxedAmount,
    decimal ExemptAmount);

public record PayrollConceptsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalAmountMxn,
    decimal TotalTaxedMxn,
    decimal TotalExemptMxn,
    IReadOnlyList<PayrollConceptsReportItemLegacyDto> Items);

public record PayrollScheduledDeductionItemLegacyDto(
    int RecordId,
    string SourceKind,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string ConceptOrLoanType,
    DateTime RequestOrReceiptDateUtc,
    decimal PrincipalOrTotalAmount,
    decimal InstallmentOrAppliedAmount,
    decimal TotalRepaidAmount,
    decimal RemainingBalanceAmount,
    string Status);

public record PayrollScheduledDeductionsReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalPrincipalMxn,
    decimal TotalRepaidMxn,
    decimal TotalRemainingBalanceMxn,
    IReadOnlyList<PayrollScheduledDeductionItemLegacyDto> Items);

public record PayrollSettlementIntegrationItemLegacyDto(
    int SettlementId,
    string SettlementFolio,
    int PeriodNumber,
    string MatchedPeriodCode,
    string MatchedPeriodType,
    int DriverEmployeeId,
    string DriverFullName,
    DateTime SettlementDateUtc,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPayableAmount,
    string Status);

public record PayrollSettlementIntegrationReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalPerceptionsMxn,
    decimal TotalDeductionsMxn,
    decimal TotalNetPayableMxn,
    IReadOnlyList<PayrollSettlementIntegrationItemLegacyDto> Items);

public record OperatorByTaxTypeItemLegacyDto(
    int SettlementId,
    string SettlementFolio,
    int DriverEmployeeId,
    string DriverFullName,
    string DriverRfc,
    DateTime SettlementDateUtc,
    decimal TotalPerceptions,
    decimal TaxWithholdings,
    decimal NetFiscalAmount,
    decimal NetNonFiscalAmount,
    decimal NetPayableAmount,
    string Status);

public record OperatorsByTaxTypeReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalTaxWithholdingsMxn,
    decimal TotalNetFiscalMxn,
    decimal TotalNetNonFiscalMxn,
    IReadOnlyList<OperatorByTaxTypeItemLegacyDto> Items);

public record ReceiptOriginItemLegacyDto(
    int RecordId,
    string OriginKind,
    string Folio,
    int EmployeeId,
    string EmployeeName,
    DateTime DocumentDateUtc,
    string CalculationToken,
    decimal NetAmount,
    string Status);

public record ReceiptsOriginReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalNetAmountMxn,
    IReadOnlyList<ReceiptOriginItemLegacyDto> Items);

// ============================================================================
// L1113: brwReporteLlantas.aspx (TireMaster)
// ============================================================================

public record TireMasterReportItemLegacyDto(
    int TireId,
    string Folio,
    string EconomicNumber,
    string SerialNumber,
    string WarehouseName,
    string BrandName,
    string ModelName,
    string SizeName,
    string TireType,
    string TreadPatternType,
    decimal CurrentTreadDepthMm,
    decimal TotalCostMxn,
    string Status,
    string CurrentUnitEconomicNumber,
    DateTime CreatedAtUtc);

public record TiresMasterReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalCostMxn,
    decimal AverageTreadDepthMm,
    IReadOnlyList<TireMasterReportItemLegacyDto> Items);

// ============================================================================
// L1116, L1117, L1118: WorkOrders Maintenance Reports
// ============================================================================

public record WeeklyMaintenanceDetailItemLegacyDto(
    int WorkOrderId,
    string Folio,
    string OrderType,
    string Status,
    int UnitId,
    string UnitEconomicNumber,
    string WorkshopName,
    int Mileage,
    decimal LaborCostMxn,
    decimal PartsCostMxn,
    decimal EstimatedCostMxn,
    string FailureReported,
    DateTime CreatedAtUtc);

public record WeeklyMaintenanceReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalLaborCostMxn,
    decimal TotalPartsCostMxn,
    decimal TotalEstimatedCostMxn,
    IReadOnlyList<WeeklyMaintenanceDetailItemLegacyDto> Items);

public record MaintenanceByDayItemLegacyDto(
    DateTime CalendarDateUtc,
    int WorkOrdersCount,
    decimal TotalLaborCostMxn,
    decimal TotalPartsCostMxn,
    decimal TotalCostMxn);

public record MaintenanceByDayReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    int TotalWorkOrdersCount,
    decimal GrandTotalCostMxn,
    IReadOnlyList<MaintenanceByDayItemLegacyDto> Items);

public record MaintenanceByUnitItemLegacyDto(
    int UnitId,
    string UnitEconomicNumber,
    int WorkOrdersCount,
    decimal TotalLaborCostMxn,
    decimal TotalPartsCostMxn,
    decimal TotalCostMxn,
    DateTime LastOrderDateUtc);

public record MaintenanceByUnitReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    int TotalWorkOrdersCount,
    decimal GrandTotalCostMxn,
    IReadOnlyList<MaintenanceByUnitItemLegacyDto> Items);
