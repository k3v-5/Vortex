using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L734: brwConciliacionCFDIgastos.aspx
public record CfdiExpenseInvoiceSearchLegacyRequest(
    int CompanyId,
    string? CfdiInvoiceFolio,
    string? CfdiUuid,
    int? VendorId,
    string? VendorRfc,
    string? VendorName,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc);

public record ExpenseLiquidationLinkItemLegacyDto(
    string LiquidationFolio,
    string TripFolio,
    string EmployeeName,
    string ExpenseConcept,
    decimal ExpenseAmount);

public record ReconcileCfdiWithExpensesLegacyRequest(
    int CompanyId,
    string CfdiInvoiceFolio,
    string CfdiUuid,
    int VendorId,
    string VendorRfc,
    string VendorName,
    DateTime InvoiceDateUtc,
    decimal CfdiNetAmount,
    bool ValidateTollAmount,
    decimal TolerancePercent,
    List<ExpenseLiquidationLinkItemLegacyDto> Expenses,
    string? DocumentFileName,
    string User);

public record DeleteCfdiExpenseReconciliationLegacyRequest(
    int CompanyId,
    int? LinkRecordId,
    string? CfdiUuid,
    bool DeleteAllForCfdi,
    string User);

public record CfdiExpenseReconciliationLinkLegacyDto(
    int Id,
    int CompanyId,
    string CfdiInvoiceFolio,
    string CfdiUuid,
    int VendorId,
    string VendorRfc,
    string VendorName,
    DateTime InvoiceDateUtc,
    decimal CfdiNetAmount,
    string LiquidationFolio,
    string TripFolio,
    string EmployeeName,
    string ExpenseConcept,
    decimal ExpenseAmount,
    bool ValidateTollAmount,
    decimal TolerancePercent,
    decimal VarianceAmount,
    string Status,
    string DocumentFileName,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CfdiExpenseReconciliationBatchResultDto(
    string CfdiUuid,
    decimal CfdiNetAmount,
    decimal TotalLinkedExpenses,
    decimal VarianceAmount,
    int LinksSaved,
    string Status);

// L735: brwconciliacioncombustiblecxp.aspx
public record FuelPeriodCxPReconciliationFilterRequest(
    int CompanyId,
    string? ReconciliationStatus,
    string? VendorName,
    int? VendorId,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc);

public record ExecuteFuelPeriodCxPReconciliationRequest(
    int CompanyId,
    string ReconciliationFolio,
    int VendorId,
    string VendorName,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    int InvoicedVouchersCount,
    decimal TotalInvoicedLiters,
    decimal TotalInvoicedAmount,
    decimal? VoucherLitersOverride,
    decimal? VoucherAmountOverride,
    string? ResolutionNotes,
    string User);

public record ApproveFuelPeriodCxPReconciliationRequest(
    int CompanyId,
    int ReconciliationId,
    bool OverrideDeviationWithNotes,
    string? ResolutionNotes,
    string User);

public record FuelPeriodCxPReconciliationLegacyDto(
    int Id,
    int CompanyId,
    string ReconciliationFolio,
    int VendorId,
    string VendorName,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    int TotalVouchersCount,
    decimal TotalInvoicedLiters,
    decimal TotalVoucherLiters,
    decimal LitersDiscrepancy,
    decimal TotalInvoicedAmount,
    decimal TotalVoucherAmount,
    decimal AmountDiscrepancy,
    string ReconciliationStatus,
    string ResolutionNotes,
    DateTime CreatedAtUtc);

// L736: brwConciliaciondeCasetasIave.aspx
public record IaveTollReconciliationFilterRequest(
    int CompanyId,
    string? TagNumber,
    string? VehicleUnitNumber,
    string? TollBoothName,
    string? ReconciliationStatus,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc);

public record ReconcileIaveCrossingMatchRequest(
    int CompanyId,
    int IaveTagTransactionId,
    int? TripAssignmentId,
    string TripFolio,
    string? OperatorName,
    decimal ExpectedAmount,
    string User);

public record ChargeIaveCrossingToOperatorRequest(
    int CompanyId,
    int IaveTagTransactionId,
    string OperatorName,
    decimal ChargeAmount,
    string Notes,
    string User);

public record UpdateIaveCrossingBoothOrAmountRequest(
    int CompanyId,
    int IaveTagTransactionId,
    decimal? NewDebitedAmount,
    string? NewTollBoothName,
    string User);

public record CancelIaveCrossingReconciliationRequest(
    int CompanyId,
    int MatchRecordId,
    string User);

public record AutoReconcileIaveCrossingsRequest(
    int CompanyId,
    string? TagNumber,
    string? VehicleUnitNumber,
    decimal ToleranceAmount,
    string User);

public record IaveTollReconciliationItemLegacyDto(
    int MatchId,
    int IaveTagTransactionId,
    int CompanyId,
    string TagNumber,
    string VehicleUnitNumber,
    int? TripAssignmentId,
    string TripFolio,
    string OperatorName,
    string TollBoothName,
    DateTime CrossingDateTimeUtc,
    decimal DebitedAmount,
    decimal ExpectedAmount,
    decimal VarianceAmount,
    string ConciliationMode,
    bool ChargedToOperator,
    decimal OperatorChargeAmount,
    string Status);

public record IaveAutoReconcileBatchSummaryDto(
    int EvaluatedCount,
    int MatchedCount,
    int UnmatchedCount,
    List<IaveTollReconciliationItemLegacyDto> Matches);

// L737: brwConciliacionDevolucion.aspx
public record CreditNotePayableFilterRequest(
    int CompanyId,
    int? CreditNoteId,
    int? SupplierId,
    string? Status);

public record ApplyCreditNoteToPayableInvoiceRequest(
    int CompanyId,
    int CreditNoteId,
    string CreditNoteFolio,
    int SupplierId,
    string SupplierName,
    int PayableInvoiceId,
    string PayableInvoiceFolio,
    DateTime ApplicationDateUtc,
    decimal AppliedAmount,
    string? SpeiTrackingReference,
    string? Notes,
    string User);

public record DeleteCreditNotePayableApplicationRequest(
    int CompanyId,
    int ApplicationId,
    DateTime ReversalDateUtc,
    string User);

public record CreditNotePayableApplicationLegacyDto(
    int Id,
    int CompanyId,
    int CreditNoteId,
    string CreditNoteFolio,
    int SupplierId,
    string SupplierName,
    int PayableInvoiceId,
    string PayableInvoiceFolio,
    DateTime InvoiceDueDateUtc,
    DateTime ApplicationDateUtc,
    decimal AppliedAmount,
    decimal CreditNoteBalanceBefore,
    decimal CreditNoteBalanceAfter,
    decimal InvoiceBalanceBefore,
    decimal InvoiceBalanceAfter,
    string AgingBucket,
    string SpeiTrackingReference,
    string Status,
    string Notes);

public record CreditNotePayableAgingSummaryDto(
    int VigentesCount,
    decimal VigentesTotal,
    int VencidasCount,
    decimal VencidasTotal,
    decimal CreditNoteRemainingBalance);

// L738: brwConciliacionSupervisorTractores.aspx
public record SupervisorUnitsUniverseFilterRequest(
    int CompanyId,
    int SupervisorId,
    string? EconomicNumber,
    string? Plate,
    string? UnitType);

public record AssignSupervisorTractorCellRequest(
    int CompanyId,
    int SupervisorId,
    string SupervisorName,
    string CellCode,
    int UnitId,
    string EconomicNumber,
    string TractorPlate,
    string FleetSegment,
    string User);

public record RemoveSupervisorTractorCellRequest(
    int CompanyId,
    int AssignmentId,
    string User);

public record SupervisorUniverseTractorDto(
    int UnitId,
    int CompanyId,
    string EconomicNumber,
    string TractorPlate,
    string UnitType,
    string Status);

public record SupervisorCellTractorLegacyDto(
    int AssignmentId,
    int CompanyId,
    int SupervisorId,
    string SupervisorName,
    string CellCode,
    int UnitId,
    string EconomicNumber,
    string TractorPlate,
    string FleetSegment,
    DateTime AssignmentDateUtc,
    string Status);

// L739: brwconciliaciontarjetacredito.aspx
public record CorporateCardStatementFilterRequest(
    int CompanyId,
    int? CorporateExpenseCardId,
    string? StatementPeriod,
    string? ReconciliationStatus,
    string? SearchText);

public record RegisterCorporateCardStatementLineRequest(
    int CompanyId,
    int CorporateExpenseCardId,
    string StatementPeriod,
    DateTime TransactionDateUtc,
    string MerchantName,
    string AuthorizationCode,
    decimal ChargedAmount,
    string CurrencyCode,
    string User);

public record ReconcileCorporateCardStatementLineRequest(
    int CompanyId,
    int StatementLineId,
    string MatchedExpenseFolio,
    decimal MatchedExpenseAmount,
    string? Notes,
    string User);

public record CorporateCardStatementLineLegacyDto(
    int Id,
    int CompanyId,
    int CorporateExpenseCardId,
    string CardNumberMasked,
    string StatementPeriod,
    DateTime TransactionDateUtc,
    string MerchantName,
    string AuthorizationCode,
    decimal ChargedAmount,
    string MatchedExpenseFolio,
    decimal MatchedExpenseAmount,
    decimal VarianceAmount,
    string CurrencyCode,
    string ReconciliationStatus,
    string Notes);
