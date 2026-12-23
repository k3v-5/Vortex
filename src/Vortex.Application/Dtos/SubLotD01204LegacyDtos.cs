using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1106: brwReporteImprimirPolizasEnProceso.aspx & L1109: brwreportelibrodediario.aspx
// ============================================================================

public record InProcessPolicyReportItemLegacyDto(
    int JournalEntryId,
    string Folio,
    string Series,
    string EntryType,
    string OriginSource,
    int FiscalYear,
    int FiscalMonth,
    string BeneficiaryName,
    DateTime EntryDateUtc,
    string Concept,
    decimal TotalDebits,
    decimal TotalCredits,
    string SourceSystem,
    string Status,
    string CreatedBy,
    DateTime CreatedAtUtc,
    bool IsFiscalModeEnabled,
    int VoucherCount);

public record InProcessPoliciesReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    bool FiscalAccountingMode,
    int RowCount,
    decimal SumDebits,
    decimal SumCredits,
    IReadOnlyList<string> AvailableOrigins,
    IReadOnlyList<string> AvailableSourceSystems,
    IReadOnlyList<string> AvailableStatuses,
    IReadOnlyList<InProcessPolicyReportItemLegacyDto> Items);

public record BatchPrintPoliciesLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> JournalEntryIds,
    bool FiscalAccountingMode = false,
    string? PerformedBy = null);

public record BatchPrintPoliciesResultLegacyDto(
    int PrintedCount,
    decimal TotalDebits,
    decimal TotalCredits,
    string ManifestReference,
    string Message);

public record DailyJournalBookLineLegacyDto(
    int JournalEntryId,
    int LineId,
    string Folio,
    string EntryType,
    DateTime EntryDateUtc,
    string AccountCode,
    string AccountName,
    string CostCenterCode,
    string OriginSource,
    string BeneficiaryName,
    string Reference,
    string Concept,
    decimal Debit,
    decimal Credit);

public record DailyJournalBookReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalDebits,
    decimal TotalCredits,
    bool IsBalanced,
    IReadOnlyList<string> AvailableOrigins,
    IReadOnlyList<DailyJournalBookLineLegacyDto> Items);

// ============================================================================
// L1107: brwReporteIncidencias.aspx (stp_reporteVacaciones_list)
// ============================================================================

public record VacationIncidentReportItemLegacyDto(
    int RecordId,
    string RecordKind,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string CategoryOrType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int DaysCount,
    string Status,
    decimal BonusAmount,
    string Notes);

public record VacationIncidentsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    int VacationCount,
    int IncidentCount,
    int TotalDaysCount,
    IReadOnlyList<VacationIncidentReportItemLegacyDto> Items);

// ============================================================================
// L1108: brwReporteInspecciones.aspx (stp_InspeccionesReporte_Llantas_List_v2)
// ============================================================================

public record TireInspectionReportItemLegacyDto(
    int InspectionId,
    int UnitId,
    string UnitCode,
    int TireId,
    string TireEconomicNumber,
    string PositionCode,
    decimal PressurePsi,
    decimal AverageDepthMm,
    decimal DepthInternalMm,
    decimal DepthCenterMm,
    decimal DepthExternalMm,
    string WearStatus,
    bool HasDamage,
    string DamageNotes,
    string InspectorName,
    DateTime InspectionDateUtc);

public record TireInspectionsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    int DamagedCount,
    int CriticalWearCount,
    IReadOnlyList<TireInspectionReportItemLegacyDto> Items);

// ============================================================================
// L1110: brwReporteliquidacion.aspx & L1111: brwReporteLiquidacionesTimbradas.aspx
// ============================================================================

public record DriverSettlementReportItemLegacyDto(
    int SettlementId,
    string Folio,
    int PeriodNumber,
    int DriverEmployeeId,
    string DriverFullName,
    string DriverRfc,
    string TractorUnitCode,
    DateTime SettlementDateUtc,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPayableAmount,
    string Status,
    string CfdiUuid,
    DateTime? CfdiStampedAtUtc,
    string BankLayoutToken,
    string SpeiTrackingKey,
    bool EmailNotificationSent,
    string CancellationReason);

public record DriverSettlementsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string StatusFilter,
    int RowCount,
    decimal TotalPerceptionsMxn,
    decimal TotalDeductionsMxn,
    decimal TotalNetPayableMxn,
    IReadOnlyList<DriverSettlementReportItemLegacyDto> Items);

public record BatchSettlementOperationLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> SettlementIds,
    string ActionMode = "STAMP",
    string? CancellationReason = null,
    string? PerformedBy = null);

public record BatchSettlementOperationResultLegacyDto(
    int ProcessedCount,
    int FailedCount,
    IReadOnlyList<string> ProcessedFolios,
    string ManifestOrMessage);

public record StampedOrNegativeSettlementItemLegacyDto(
    int RecordId,
    string OriginKind,
    string Folio,
    int EmployeeId,
    string EmployeeName,
    DateTime DocumentDateUtc,
    decimal NetAmountMxn,
    string Status,
    string CfdiUuid,
    bool HasAccountingEntry,
    string AccountingEntryRef);

public record StampedOrNegativeSettlementsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string ModeFilter,
    int RowCount,
    int PendingCount,
    int StampedCount,
    decimal TotalNetAmountMxn,
    IReadOnlyList<StampedOrNegativeSettlementItemLegacyDto> Items);

public record BatchStampOriginItemLegacyDto(
    int RecordId,
    string OriginKind);

public record BatchStampPositiveNegativeLegacyRequest(
    int CompanyId,
    IReadOnlyList<BatchStampOriginItemLegacyDto> Items,
    bool GenerateMissingAccountingPolicy = true,
    string? PerformedBy = null);

public record BatchStampPositiveNegativeResultLegacyDto(
    int StampedCount,
    int AccountingPoliciesCreatedCount,
    IReadOnlyList<string> AssignedUuids,
    string Message);
