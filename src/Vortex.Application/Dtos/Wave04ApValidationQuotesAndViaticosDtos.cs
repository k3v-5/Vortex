using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record VendorInvoiceValidationRowWave04Dto(
    int InvoiceId,
    string VendorRfc,
    string VendorName,
    string InvoiceSeries,
    string InvoiceFolio,
    string? UuidFiscal,
    DateTime IssueDate,
    decimal TotalAmount,
    string Status,
    string? ApprovalNotes,
    string? AuthorizedBy);

public record DecideVendorInvoiceValidationWave04Request(
    int InvoiceId,
    string Decision,
    string? Comments);

public record VendorInvoiceValidationResultWave04Dto(
    int InvoiceId,
    string NewStatus,
    string Message);

public record QuoteExpirationRowWave04Dto(
    int RequisitionId,
    string Folio,
    string RequestedByEmployeeName,
    string Department,
    DateTime RequestDateUtc,
    DateTime RequiredDateUtc,
    string Status,
    decimal EstimatedTotal);

public record DecideQuoteExpirationWave04Request(
    int RequisitionId,
    string Action);

public record QuoteExpirationActionResultWave04Dto(
    int RequisitionId,
    string Folio,
    string NewStatus,
    string Message);

public record ViaticosRequestRowWave04Dto(
    int AdvanceRequestId,
    string AdvanceFolio,
    string AssignmentOrderFolio,
    string OperatorName,
    string UnitEconomicNumber,
    string RouteName,
    DateTime RequestDateUtc,
    decimal TotalRequestedAmount,
    decimal TotalAuthorizedAmount,
    decimal TotalDisbursedAmount,
    decimal TotalVouchedAmount,
    decimal BalanceDifferenceAmount,
    string Status,
    int ExpensesCount);

public record ViaticosBrowserResponseWave04Dto(
    string Mode,
    int TotalCount,
    decimal TotalDisbursed,
    decimal TotalVouched,
    decimal NetBalance,
    IReadOnlyList<ViaticosRequestRowWave04Dto> Items);

public record ViaticosBulkActionWave04Request(
    IReadOnlyList<int> AdvanceRequestIds,
    string Action,
    string? Notes = null);

public record MergeViaticosRequestsWave04Request(
    int TargetAdvanceRequestId,
    IReadOnlyList<int> SourceAdvanceRequestIds);

public record ViaticosActionResultWave04Dto(
    int AffectedCount,
    string Status,
    string Message);
