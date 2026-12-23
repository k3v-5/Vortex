using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// L872: brwLiberarFacturaConFechaInicio.aspx
// =================================================================================================

public record InvoiceStartDateReleaseLegacyDto(
    int Id,
    int CompanyId,
    int InvoiceId,
    string Serie,
    int Folio,
    int CustomerId,
    string CustomerName,
    DateTime RouteStartDateUtc,
    int CartaPorteId,
    int OrderId,
    string Currency,
    decimal TotalAmount,
    bool IsReleased,
    string? LastActionBy,
    DateTime? LastActionAtUtc);

public record UpsertInvoiceStartDateReleaseLegacyRequest(
    int Id,
    int CompanyId,
    int InvoiceId,
    string Serie,
    int Folio,
    int CustomerId,
    string CustomerName,
    DateTime RouteStartDateUtc,
    int CartaPorteId,
    int OrderId,
    string Currency,
    decimal TotalAmount,
    bool IsReleased,
    string User = "SYSTEM");

public record ToggleInvoiceReleaseStatusLegacyRequest(
    int CompanyId,
    int InvoiceId,
    bool Release,
    string User = "SYSTEM");

// =================================================================================================
// L873: brwLibroMayor.aspx
// =================================================================================================

public record GeneralLedgerMayorEntryLegacyDto(
    int Id,
    int CompanyId,
    int MajorAccountId,
    string AccountCode,
    string AccountDescription,
    string VoucherNumber,
    string VoucherType,
    DateTime VoucherDateUtc,
    string CostCenterCode,
    decimal OpeningBalance,
    decimal DebitAmount,
    decimal CreditAmount,
    decimal RunningBalance);

public record GeneralLedgerMayorSummaryLegacyDto(
    int EntryCount,
    decimal TotalOpeningBalance,
    decimal TotalDebits,
    decimal TotalCredits,
    decimal ClosingBalance,
    string ExportFileName,
    List<GeneralLedgerMayorEntryLegacyDto> Items);

public record UpsertGeneralLedgerMayorEntryLegacyRequest(
    int Id,
    int CompanyId,
    int MajorAccountId,
    string AccountCode,
    string AccountDescription,
    string VoucherNumber,
    string VoucherType,
    DateTime VoucherDateUtc,
    string CostCenterCode,
    decimal OpeningBalance,
    decimal DebitAmount,
    decimal CreditAmount,
    string User = "SYSTEM");

// =================================================================================================
// L874: brwLigarVinesMadrina.aspx
// =================================================================================================

public record CarrierRigVinBitacoraLinkLegacyDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string VinCode,
    string ReferenceCode,
    int? BitacoraId,
    bool IsLinked,
    string LinkReason,
    string Status);

public record UpsertCarrierRigVinLegacyRequest(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string VinCode,
    string ReferenceCode,
    string User = "SYSTEM");

public record LinkVinToBitacoraLegacyRequest(
    int CompanyId,
    int VinRecordId,
    int BitacoraId,
    string LinkReason,
    string User = "SYSTEM");

// =================================================================================================
// L875: brwLiquidacion.aspx
// =================================================================================================

public record DriverTripSettlementControlLegacyDto(
    int Id,
    int CompanyId,
    int SettlementId,
    int OperatorId,
    string OperatorName,
    int BitacoraId,
    string BitacoraFolio,
    int BaseLocationId,
    decimal CalculatedSalaryAmount,
    decimal EstimatedKm,
    decimal RealKm,
    bool IsExcludedFromSettlement,
    bool AdvanceExpenseSettled,
    bool TramosLinked);

public record UpsertDriverTripSettlementControlLegacyRequest(
    int Id,
    int CompanyId,
    int SettlementId,
    int OperatorId,
    string OperatorName,
    int BitacoraId,
    string BitacoraFolio,
    int BaseLocationId,
    decimal CalculatedSalaryAmount,
    decimal EstimatedKm,
    decimal RealKm,
    string User = "SYSTEM");

public record UpdateSettlementBitacoraRealKmLegacyRequest(
    int CompanyId,
    int ControlRecordId,
    decimal RealKm,
    string User = "SYSTEM");

// =================================================================================================
// L876: brwLiquidacionAnterioraConvenio.aspx
// =================================================================================================

public record PriorSettlementAgreementBalanceLegacyDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerName,
    string SettlementFolio,
    decimal PendingBalanceAmount,
    string AgreementConcept,
    string PaymentFrequency,
    int PromissoryNotesCount,
    DateTime? StartDateUtc,
    string GroupedAgreementFolio,
    string Status);

public record PriorSettlementAgreementSummaryLegacyDto(
    int RecordCount,
    decimal TotalPendingBalance,
    List<PriorSettlementAgreementBalanceLegacyDto> Items);

public record UpsertPriorSettlementBalanceLegacyRequest(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerName,
    string SettlementFolio,
    decimal PendingBalanceAmount,
    string User = "SYSTEM");

public record GenerateGroupedAgreementLegacyRequest(
    int CompanyId,
    int WorkerId,
    List<int> BalanceRecordIds,
    string Concept,
    string PaymentFrequency,
    int PromissoryNotesCount,
    DateTime StartDateUtc,
    string User = "SYSTEM");

public record GenerateGroupedAgreementLegacyResultDto(
    string GroupedAgreementFolio,
    int GroupedCount,
    decimal TotalAgreedAmount,
    decimal InstallmentAmount);

// =================================================================================================
// L877: brwliquidacionbonocombustible.aspx
// =================================================================================================

public record SettlementFuelBonusAuditLegacyDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int OperatorId,
    string OperatorName,
    decimal TotalDistanceKm,
    decimal TotalDieselLitersReal,
    decimal TotalDieselLitersExpected,
    decimal TargetKmPerLiter,
    decimal AverageFuelEconomyKmPerLiter,
    decimal FuelBonusOrPenaltyAmount);

public record UpsertSettlementFuelBonusAuditLegacyRequest(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int OperatorId,
    string OperatorName,
    decimal TotalDistanceKm,
    decimal TotalDieselLitersReal,
    decimal TotalDieselLitersExpected,
    decimal TargetKmPerLiter,
    decimal UnitBonusRatePerLiter,
    string User = "SYSTEM");
