using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L800: brwDetalleAsignacion.aspx
public record TripAssignmentSegmentInputLegacyDto(
    int SegmentId,
    int SegmentOrder,
    string SegmentName,
    string MovementType,
    decimal Kms,
    bool IsCriticalRoute);

public record TripAssignmentTollBoothInputLegacyDto(
    int TollBoothId,
    string TollBoothName,
    decimal TollCost,
    int? DeductedFromSegmentId);

public record TripAssignmentSegmentItemLegacyDto(
    int Id,
    int SegmentId,
    int SegmentOrder,
    string SegmentName,
    string MovementType,
    decimal Kms,
    bool IsCriticalRoute);

public record TripAssignmentTollBoothItemLegacyDto(
    int Id,
    int TollBoothId,
    string TollBoothName,
    decimal TollCost,
    int? DeductedFromSegmentId,
    bool IsActiveInSummary);

public record TripAssignmentDetailLegacyDto(
    int Id,
    int CompanyId,
    string TripNumber,
    string UnitCode,
    string? DollyCode,
    string? BusinessUnit,
    string? Trailer1Code,
    string? Trailer2Code,
    string DriverName,
    decimal DriverAdvanceAmount,
    string? AssistantName,
    decimal AssistantAdvanceAmount,
    decimal LoadedKms,
    decimal EmptyKms,
    decimal TotalKms,
    decimal DieselCost,
    decimal TotalTollsCost,
    DateTime? EstimatedDepartureUtc,
    DateTime? EstimatedArrivalUtc,
    bool IsMatchedEmpate,
    string? SpecialConsiderations,
    string? Comments,
    string Status,
    IReadOnlyList<TripAssignmentSegmentItemLegacyDto> Segments,
    IReadOnlyList<TripAssignmentTollBoothItemLegacyDto> TollBooths);

public record UpsertTripAssignmentDetailLegacyRequest(
    int CompanyId,
    string TripNumber,
    string UnitCode,
    string? DollyCode,
    string? BusinessUnit,
    string? Trailer1Code,
    string? Trailer2Code,
    string DriverName,
    decimal DriverAdvanceAmount,
    string? AssistantName,
    decimal AssistantAdvanceAmount,
    decimal DieselCost,
    DateTime? EstimatedDepartureUtc,
    DateTime? EstimatedArrivalUtc,
    bool IsMatchedEmpate,
    string? SpecialConsiderations,
    string? Comments,
    IReadOnlyList<TripAssignmentSegmentInputLegacyDto> Segments,
    IReadOnlyList<TripAssignmentTollBoothInputLegacyDto> TollBooths,
    string User);

public record ContainerSizeCatalogLegacyDto(
    int Id,
    int CompanyId,
    string SizeCode,
    string Description,
    bool IsActive);

public record UpsertContainerSizeCatalogLegacyRequest(
    int CompanyId,
    string SizeCode,
    string Description,
    bool IsActive,
    string User);

// L801: brwDetalleDeAuxiliar.aspx
public record AuxiliaryAccountingLedgerEntryLegacyDto(
    int Id,
    int CompanyId,
    string AccountNumber,
    string AccountName,
    string PolicyNumber,
    string PolicyType,
    string PolicyStatus,
    string OriginSystem,
    string? BeneficiaryName,
    string? Reference,
    string? Concept,
    DateTime EntryDateUtc,
    decimal DebitAmount,
    decimal CreditAmount,
    decimal RunningBalance,
    int? SettlementId,
    int? AdvanceDepositId,
    int? JournalVoucherDetailId);

public record AuxiliaryAccountingLedgerReportLegacyDto(
    decimal TotalDebits,
    decimal TotalCredits,
    decimal NetBalance,
    IReadOnlyList<AuxiliaryAccountingLedgerEntryLegacyDto> Entries);

public record UpsertAuxiliaryAccountingLedgerEntryLegacyRequest(
    int CompanyId,
    string AccountNumber,
    string AccountName,
    string PolicyNumber,
    string PolicyType,
    string PolicyStatus,
    string OriginSystem,
    string? BeneficiaryName,
    string? Reference,
    string? Concept,
    DateTime EntryDateUtc,
    decimal DebitAmount,
    decimal CreditAmount,
    int? SettlementId,
    int? AdvanceDepositId,
    int? JournalVoucherDetailId,
    string User);

public record AuxiliaryAccountLookupResultLegacyDto(
    string AccountNumber,
    string AccountName);

// L802: brwDetalleDeCorridaCajaAhorro.aspx
public record SavingsFundInstallmentLineLegacyDto(
    int InstallmentNumber,
    DateTime DueDateUtc,
    decimal CapitalAmount,
    decimal InterestAmount,
    decimal TotalInstallmentAmount,
    decimal RemainingBalance);

public record SavingsFundAmortizationScheduleLegacyDto(
    int Id,
    int CompanyId,
    string EmployeeNumber,
    string EmployeeName,
    string PayrollPeriodType,
    decimal MaxAllowedAmount,
    decimal RequestedAmount,
    decimal InterestRatePercent,
    int InstallmentsCount,
    decimal CapitalPerInstallment,
    decimal TotalInterestAmount,
    decimal TotalPayableAmount,
    decimal InstallmentAmount,
    DateTime FirstDiscountDateUtc,
    IReadOnlyList<SavingsFundInstallmentLineLegacyDto> Installments);

public record CalculateSavingsFundAmortizationLegacyRequest(
    int CompanyId,
    string EmployeeNumber,
    string EmployeeName,
    string PayrollPeriodType,
    decimal MaxAllowedAmount,
    decimal RequestedAmount,
    decimal InterestRatePercent,
    int InstallmentsCount,
    DateTime FirstDiscountDateUtc,
    string User);

// L803: brwDetallepolizas.aspx
public record VoucherOriginDrilldownLegacyDto(
    int Id,
    int CompanyId,
    string OriginSystem,
    int ReferenceId,
    int? DepositId,
    string FolioOrSeries,
    string AccountCode,
    string BeneficiaryNumber,
    string BeneficiaryName,
    DateTime DocumentDateUtc,
    string DocumentStatus,
    string? ValidityStatus,
    DateTime? ScheduledPayDateUtc,
    DateTime? PaidDateUtc,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal BalanceAmount,
    bool IsCritical,
    int? PdfDocumentId,
    int? XmlDocumentId,
    bool HasPdf,
    bool HasXml);

public record UpsertVoucherOriginDrilldownLegacyRequest(
    int CompanyId,
    string OriginSystem,
    int ReferenceId,
    int? DepositId,
    string FolioOrSeries,
    string AccountCode,
    string BeneficiaryNumber,
    string BeneficiaryName,
    DateTime DocumentDateUtc,
    string DocumentStatus,
    string? ValidityStatus,
    DateTime? ScheduledPayDateUtc,
    DateTime? PaidDateUtc,
    decimal TotalAmount,
    decimal PaidAmount,
    bool IsCritical,
    int? PdfDocumentId,
    int? XmlDocumentId,
    string User);

// L804: brwdetallerendimientothermo.aspx
public record ReeferEfficiencyDetailRowLegacyDto(
    int Id,
    string VoucherFolio,
    string ReeferEquipmentCode,
    string TrailerEconomicNumber,
    string OperatorName,
    decimal InitialEngineHours,
    decimal FinalEngineHours,
    decimal TotalOperatingHours,
    decimal LoadedLiters,
    decimal ExpectedConsumptionLiters,
    decimal ActualRateLitersPerHour,
    decimal DifferenceLiters,
    decimal FuelUnitPrice,
    decimal TotalCostAmount,
    decimal ExcessiveConsumptionPenaltyAmount,
    string EfficiencyStatus,
    DateTime CreatedAtUtc);

public record ReeferEfficiencyDetailSummaryLegacyDto(
    int TotalVouchersCount,
    decimal TotalOperatingHours,
    decimal TotalLoadedLiters,
    decimal TotalExpectedLiters,
    decimal WeightedActualRateLitersPerHour,
    decimal TotalFuelCostAmount,
    decimal TotalPenaltyAmount,
    IReadOnlyList<ReeferEfficiencyDetailRowLegacyDto> Rows);

// L805: brwDetalleReposicion.aspx
public record PettyCashReplenishmentMovementLegacyDto(
    int Id,
    int CompanyId,
    string ReplenishmentFolio,
    string PettyCashName,
    int MovementFolio,
    DateTime MovementDateUtc,
    decimal RequestedAmount,
    decimal NetAmount,
    string WorkerName,
    string MovementStatus,
    string VoucherType,
    string VoucherFolio,
    string SupplierName,
    string? Observations,
    bool HasPdf,
    bool HasXml);

public record PettyCashReplenishmentSummaryLegacyDto(
    string ReplenishmentFolio,
    decimal RequestedAmount,
    decimal VouchedAmount,
    decimal RemainingBalance,
    IReadOnlyList<PettyCashReplenishmentMovementLegacyDto> Movements);

public record UpsertPettyCashReplenishmentMovementLegacyRequest(
    int CompanyId,
    string ReplenishmentFolio,
    string PettyCashName,
    int MovementFolio,
    DateTime MovementDateUtc,
    decimal RequestedAmount,
    decimal NetAmount,
    string WorkerName,
    string MovementStatus,
    string VoucherType,
    string VoucherFolio,
    string SupplierName,
    string? Observations,
    int? PdfDocumentId,
    int? XmlDocumentId,
    string User);
