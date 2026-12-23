using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record DeathBenefitSupportLegacyRowDto(
    int Id,
    int CompanyId,
    decimal TotalAmount,
    int OperatorsCount,
    decimal AmountPerOperator,
    DateTime EffectiveDateUtc,
    string CreatedBy,
    DateTime CreatedAtUtc,
    string Status,
    bool CanCancel);

public record GenerateDeathBenefitSupportLegacyRequest(
    int CompanyId,
    decimal TotalAmount,
    int? OperatorsCountOverride,
    DateTime EffectiveDateUtc,
    int OperatorId,
    string OperatorName,
    string BeneficiaryName,
    string User);

public record CancelDeathBenefitSupportLegacyRequest(
    int CompanyId,
    int Id,
    int MaintenanceOrderDetailId,
    string User);

public record CompanyOperationalAlertItemLegacyDto(
    int Id,
    string AlertCode,
    string TripFolio,
    string UnitCode,
    string AlertCategory,
    string AlertSeverity,
    string Description,
    DateTime CreatedAtUtc);

public record CompanyOperationalAlertBannerLegacyDto(
    int CompanyId,
    string Title,
    string RedAlertMessage,
    bool IsCompanyBlocked,
    bool ShowContinueAction,
    bool ShowSignOutAction,
    bool ForceSessionSignOut,
    IReadOnlyList<CompanyOperationalAlertItemLegacyDto> ActiveAlerts);

public record EvaluateCompanyAlertBannerLegacyRequest(
    int CompanyId,
    string? TitleOverride,
    string? RedAlertMessageOverride);

public record CyclicAuditSessionLegacyRowDto(
    long Id,
    long CompanyId,
    string AuditFolio,
    long WarehouseId,
    string WarehouseCode,
    DateTime ScheduledDateUtc,
    DateTime? ExecutionDateUtc,
    string AuditorEmployeeName,
    string StatusText,
    bool CanStartCount);

public record StartCyclicAuditCountLegacyRequest(
    int CompanyId,
    long AuditId,
    string User);

public record CyclicAuditDetailLineLegacyDto(
    long Id,
    long CyclicAuditId,
    long ProductId,
    string ProductCode,
    string ProductDescription,
    string FamilyName,
    string UnitOfMeasure,
    string BinLocation,
    decimal TheoreticalStock,
    decimal Count1,
    decimal Count2,
    decimal CountedQuantity,
    decimal Difference,
    string DifferenceColorIndicator,
    decimal UnitCostMxn);

public record CyclicAuditDetailHeaderLegacyDto(
    long Id,
    long CompanyId,
    string AuditFolio,
    long WarehouseId,
    string WarehouseDescription,
    DateTime GeneratedDateUtc,
    string StatusText,
    string ResponsibleFullName,
    DateTime? ClosedDateUtc,
    string Comments,
    bool EnableInventoryCountCardsPdf,
    bool CanEditCounts,
    bool CanCloseAudit,
    bool CanExportClosingExcel,
    IReadOnlyList<CyclicAuditDetailLineLegacyDto> Lines);

public record UpdateCyclicAuditSingleLineLegacyRequest(
    int CompanyId,
    long AuditId,
    long LineId,
    decimal CountedQuantity,
    string User);

public record BulkImportCyclicAuditCountRowDto(
    long LineId,
    long ProductId,
    decimal Count1,
    decimal Count2,
    decimal CountedQuantity);

public record BulkImportCyclicAuditCountsLegacyRequest(
    int CompanyId,
    long AuditId,
    IReadOnlyList<BulkImportCyclicAuditCountRowDto> Items,
    string User);

public record CloseCyclicAuditLegacyRequest(
    int CompanyId,
    long AuditId,
    string Comments,
    string User);

public record CyclicAuditProductCardPdfItemDto(
    long LineId,
    long ProductId,
    string ProductCode,
    string ProductName,
    string BinLocation,
    decimal TheoreticalStock,
    string AuditFolio);

public record SimulateAltaPrestamoLegacyRequest(
    int CompanyId,
    decimal RequestedAmount,
    int InstallmentsCount,
    string Frequency,
    DateTime RequestDateUtc,
    decimal? InterestRatePercentageOverride);

public record AltaPrestamoSimulatedInstallmentRowDto(
    int Item,
    DateTime DueDateUtc,
    decimal OpeningBalance,
    decimal DeductionAmount,
    decimal EndingBalance);

public record AltaPrestamoSimulationResultLegacyDto(
    int CompanyId,
    decimal RequestedAmount,
    decimal ConfiguredMonthlyInterestRatePct,
    int TotalDays,
    decimal MonthlyInterestAmount,
    decimal TotalInterestRatio,
    decimal TotalInterestAmount,
    decimal TotalPayableWithInterest,
    decimal PeriodicDeductionAmount,
    int InstallmentsCount,
    string Frequency,
    DateTime FirstInstallmentDateUtc,
    DateTime LastInstallmentDateUtc,
    IReadOnlyList<AltaPrestamoSimulatedInstallmentRowDto> Installments);

public record SaveAltaPrestamoLegacyRequest(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeRfc,
    DateTime RequestDateUtc,
    decimal RequestedAmount,
    int InstallmentsCount,
    string Frequency,
    decimal? InterestRatePercentageOverride,
    string User);

public record TrafficExpenseAuthorizationFilterLegacyDto(
    int CompanyId,
    string? TripBitacoraFolio,
    string? OperatorSearch,
    string? CreatedByUser,
    string? UnitCode,
    string? StatusFilter,
    string? CoordinatorSearch);

public record TrafficExpenseAuthorizationRowLegacyDto(
    int Id,
    int OperatorId,
    string OriginCode,
    int ItemNumber,
    string OperatorName,
    decimal Amount,
    string VoucherCode,
    string ConceptName,
    string TripBitacoraFolio,
    string UnitCode,
    DateTime ExpenseDateUtc,
    string Observations,
    string DetailedObservations,
    string Status,
    string CreatedBy,
    DateTime CreatedAtUtc,
    int? SettlementReceiptId,
    int? DepositId,
    bool IsCritical,
    bool CanEditCritical,
    DateTime? AuthorizedAtUtc,
    string? AuthorizedBy);

public record TrafficExpenseAuthorizationSelectionItemDto(
    int Id,
    string OriginCode,
    bool IsCritical);

public record AuthorizeOrCancelTrafficExpensesLegacyRequest(
    int CompanyId,
    IReadOnlyList<TrafficExpenseAuthorizationSelectionItemDto> Items,
    string User);

public record TrafficExpenseBatchActionResultLegacyDto(
    int ProcessedCount,
    string Message);
