namespace Vortex.Application.Dtos;

// =========================================================================
// L662: brwAutorizarCotizacionesProveedores.aspx
// =========================================================================

public record SupplierQuoteFilterDto(
    int CompanyId,
    int? RequisitionId = null,
    string? SupplierQuoteFolio = null,
    string? SupplierName = null,
    decimal? QuotedPrice = null,
    string? RequesterName = null,
    string? DestinationType = null,
    string? SpecificDestination = null,
    string? Status = null
);

public record SupplierQuoteItemDto(
    int Id,
    int CompanyId,
    int RequisitionId,
    string SupplierQuoteFolio,
    string SupplierName,
    string SupplierRfc,
    decimal QuotedAmount,
    string Currency,
    string RequesterName,
    string DestinationType,
    string SpecificDestination,
    string Status,
    int? GeneratedPurchaseOrderId,
    bool HasAuthorizedItems,
    string? Notes,
    DateTime CreatedAtUtc
);

public record AuthorizeSupplierQuoteRequest(
    int CompanyId,
    int QuoteId,
    string UserName
);

public record AuthorizeSupplierQuoteResponse(
    int QuoteId,
    int GeneratedPurchaseOrderId,
    string Message
);

public record DeauthorizeSupplierQuoteRequest(
    int CompanyId,
    int QuoteId,
    string UserName
);

public record DeauthorizeSupplierQuoteResponse(
    int QuoteId,
    bool Success,
    string Message
);

// =========================================================================
// L663: brwAutorizaReposicion.aspx
// =========================================================================

public record PettyCashReplenishmentFilterDto(
    int CompanyId,
    int? Id = null,
    string? UserName = null,
    string? Status = null
);

public record PettyCashReplenishmentItemDto(
    int Id,
    int CompanyId,
    string PettyCashBoxName,
    string BranchName,
    decimal ReplenishmentAmount,
    string Status,
    string RequestedBy,
    DateTime RequestDate,
    string? AuthorizerUser,
    DateTime? AuthorizationDate,
    string? RejectionReason
);

public record AuthorizePettyCashReplenishmentRequest(
    int CompanyId,
    int Id,
    int Authorize, // 1 = Authorize, 0 = Reject
    string UserName,
    string? RejectionReason = null
);

public record AuthorizePettyCashReplenishmentResponse(
    int Id,
    string Status,
    string Message
);

// =========================================================================
// L664: brwAutorizarFacturasProveedor.aspx
// =========================================================================

public record VendorInvoiceSearchFilterDto(
    int CompanyId,
    string? FiscalUuid = null,
    string? InvoiceFolio = null,
    string? InvoiceSeries = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? IssuerRfc = null,
    string? Status = null
);

public record VendorInvoiceApprovalItemDto(
    int Id,
    int CompanyId,
    string InvoiceFolio,
    string InvoiceSeries,
    string FiscalUuid,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    string ReceiverName,
    DateTime InvoiceDate,
    decimal SubtotalAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    string Currency,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc
);

public record AuthorizeVendorInvoiceBatchRequest(
    int CompanyId,
    List<int>? InvoiceIds,
    List<string>? FiscalUuids,
    string UserName
);

public record AuthorizeVendorInvoiceBatchResponse(
    int AuthorizedCount,
    List<string> ProcessedUuids,
    string Message
);

// =========================================================================
// L665: brwAutorizarGastoExtraordinario.aspx
// =========================================================================

public record ExtraordinaryExpenseFilterDto(
    int CompanyId,
    string? OperatorName = null,
    string? UserName = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null
);

public record ExtraordinaryExpenseItemDto(
    int Id,
    int CompanyId,
    string Folio,
    string OperatorName,
    string OperatorNumber,
    string UnitCode,
    string ExpenseConcept,
    decimal ExpenseAmount,
    DateTime ExpenseDate,
    string Status,
    bool HasAccountingVoucher,
    string? AccountingVoucherNumber,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc
);

public record AuthorizeExtraordinaryExpenseBatchRequest(
    int CompanyId,
    List<int> ExpenseIds,
    string UserName
);

public record AuthorizeExtraordinaryExpenseBatchResponse(
    int AuthorizedCount,
    int PolicyCreatedCount,
    string Message
);

public record RevertExtraordinaryExpenseRequest(
    int CompanyId,
    int ExpenseId,
    string UserName
);

public record RevertExtraordinaryExpenseResponse(
    int ExpenseId,
    bool Success,
    string Message
);

// =========================================================================
// L666: brwAutorizarLiquidacion.aspx
// =========================================================================

public record DriverSettlementFilterDto(
    int CompanyId,
    string? OperatorName = null,
    string? UserName = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null,
    string? BaseName = null,
    int? OperatorId = null,
    int? SettlementId = null
);

public record DriverSettlementItemDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int OperatorId,
    string OperatorName,
    string BaseName,
    string? TripFolio,
    decimal GrossAmount,
    decimal DeductionsAmount,
    decimal NetAmount,
    bool IsNegativeBalance,
    bool AgreementAuthorized,
    string Status,
    string? FiscalUuid,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    bool NotificationSent
);

public record AuthorizeDriverSettlementBatchRequest(
    int CompanyId,
    List<int> SettlementIds,
    string UserName,
    bool IsAccountingPeriodOpen = true
);

public record AuthorizeDriverSettlementBatchResponse(
    int TotalAuthorized,
    decimal NetPositiveTotal,
    decimal NetNegativeTotal,
    int NegativeAgreementsAuthorized,
    int StampedCount,
    int NotificationsSentCount,
    string Message
);

// =========================================================================
// L667: brwAutorizarPrenomina.aspx
// =========================================================================

public record PrePayrollFilterDto(
    int CompanyId,
    string ViewMode = "DETALLE", // "DETALLE" or "RESUMEN"
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null,
    int? PeriodNumber = null,
    int? PeriodType = null,
    string? EmployeeSearch = null,
    int? PayrollCatalogId = null,
    int? CategoryId = null,
    int? PrePayrollId = null
);

public record PrePayrollDetailItemDto(
    int Id,
    int CompanyId,
    int PayrollCatalogId,
    int PeriodNumber,
    int PeriodType,
    string EmployeeNumber,
    string EmployeeName,
    string CategoryName,
    decimal GrossSalary,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetSalary,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    bool PdfGenerated
);

public record PrePayrollSummaryItemDto(
    int CompanyId,
    int PeriodNumber,
    int PeriodType,
    int TotalReceipts,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal TotalNetSalary,
    string Status
);

public record AuthorizePrePayrollBatchRequest(
    int CompanyId,
    string ViewMode,
    int PeriodNumber,
    string UserName,
    List<int>? ReceiptIds = null
);

public record AuthorizePrePayrollBatchResponse(
    int PeriodNumber,
    int AuthorizedCount,
    string Message
);

public record CancelPrePayrollBatchRequest(
    int CompanyId,
    int PeriodNumber,
    string UserName
);

public record CancelPrePayrollBatchResponse(
    int PeriodNumber,
    int CanceledCount,
    string Message
);

public record RecalculatePrePayrollAmountsRequest(
    int CompanyId,
    int PeriodNumber,
    string UserName
);

public record RecalculatePrePayrollAmountsResponse(
    int PeriodNumber,
    int RecalculatedCount,
    string Message
);
