using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1070: brwReporteContraReciboFactura.aspx
// ============================================================================

public record ContraReceiptInvoiceReportItemLegacyDto(
    int ContraReceiptId,
    string ContraReceiptFolio,
    int CustomerId,
    string CustomerName,
    DateTime ReceiptDateUtc,
    int FreightInvoiceId,
    string InvoiceSeries,
    string InvoiceFolio,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    string Status);

public record ContraReceiptInvoiceReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal GrandTotalAmount,
    IReadOnlyList<ContraReceiptInvoiceReportItemLegacyDto> Items);

// ============================================================================
// L1071-L1072: brwReporteConvenios.aspx & brwReporteConveniosApoyos.aspx
// ============================================================================

public record SupportAgreementItemLegacyDto(
    int SupportId,
    string SupportCode,
    int WorkerId,
    string WorkerFullName,
    string SupportType,
    DateTime ApprovalDateUtc,
    string ApprovedBy,
    decimal TotalAmountApproved,
    decimal RecoveredAmount,
    decimal BalanceDue,
    decimal MonthlyRecoveryAmount,
    string Status,
    string Justification);

public record SupportAgreementReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalApprovedAmount,
    decimal TotalRecoveredAmount,
    decimal TotalBalanceDue,
    IReadOnlyList<SupportAgreementItemLegacyDto> Items);

public record DeleteSupportAgreementResultLegacyDto(
    int SupportId,
    string Message);

// ============================================================================
// L1073: brwReporteCostoMttoSemana.aspx
// ============================================================================

public record WeeklyMaintenanceCostRowLegacyDto(
    string WeekKey,
    int WorkOrdersCount,
    decimal LaborCost,
    decimal PartsCost,
    decimal EstimatedBudgetCost,
    decimal ActualTotalCost,
    decimal BudgetVarianceAmount,
    decimal BudgetUsagePercent);

public record WeeklyMaintenanceCostReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int WeeksCount,
    int WorkOrdersCount,
    decimal GrandEstimatedBudgetCost,
    decimal GrandActualTotalCost,
    decimal GrandVarianceAmount,
    decimal OverallUsagePercent,
    IReadOnlyList<WeeklyMaintenanceCostRowLegacyDto> Weeks);

// ============================================================================
// L1074: brwReporteCXPAplicacion.aspx
// ============================================================================

public record CxpPaymentApplicationReportItemLegacyDto(
    int ApplicationId,
    int PayableInvoiceId,
    int BeneficiaryId,
    string VendorName,
    string InvoiceSeriesFolio,
    string PaymentReference,
    DateTime PaymentDateUtc,
    decimal AppliedAmount,
    decimal ExchangeRate,
    decimal AppliedAmountMxn,
    string PaymentType,
    int? BankLayoutId,
    string? TreasuryTransactionFolio,
    string Status);

public record CxpPaymentApplicationReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalAppliedAmount,
    decimal TotalAppliedAmountMxn,
    IReadOnlyList<CxpPaymentApplicationReportItemLegacyDto> Items);

// ============================================================================
// L1075: brwReporteDeAnticipos.aspx
// ============================================================================

public record TripAdvancesReportItemLegacyDto(
    int AdvanceId,
    string AdvanceFolio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int OperatorEmployeeId,
    string OperatorName,
    string UnitEconomicNumber,
    string RouteName,
    DateTime RequestDateUtc,
    decimal TotalRequestedAmount,
    decimal TotalAuthorizedAmount,
    decimal TotalDisbursedAmount,
    string Currency,
    string Status,
    string CreatedBy);

public record TripAdvancesReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalRequestedAmount,
    decimal TotalAuthorizedAmount,
    decimal TotalDisbursedAmount,
    IReadOnlyList<TripAdvancesReportItemLegacyDto> Items);
