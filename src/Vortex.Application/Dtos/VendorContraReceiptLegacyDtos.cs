using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record PendingPayableInvoiceLegacyDto(
    int InvoiceId,
    string InvoiceSeries,
    string InvoiceFolio,
    string UuidFiscal,
    DateTime IssueDate,
    string Currency,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxRetIva,
    decimal TaxRetIsr,
    decimal TotalAmount,
    decimal CurrentBalance
);

public record SaveVendorContraReceiptHeaderLegacyRequest(
    int CompanyId,
    int? ContraReceiptId,
    int VendorId,
    string? DraftToken,
    DateTime ReceptionDateUtc,
    DateTime ScheduledPaymentDateUtc,
    string ReceptionNotes,
    string ReceivedByEmployeeName,
    bool CommitFinal
);

public record BatchInvoicesToContraReceiptLegacyRequest(
    int CompanyId,
    int ContraReceiptId,
    string? DraftToken,
    List<int> VendorPayableInvoiceIds,
    string User
);

public record ContraReceiptCurrencyTotalsDto(
    string CurrencyCode,
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetainedAmount,
    decimal IsrRetainedAmount,
    decimal TotalAmount
);

public record VendorContraReceiptDualCurrencyTotalsLegacyDto(
    int ContraReceiptId,
    string ContraReceiptFolio,
    ContraReceiptCurrencyTotalsDto MxnTotals,
    ContraReceiptCurrencyTotalsDto UsdTotals,
    int ItemCount
);

public record UpdateContraReceiptDateLegacyRequest(
    int CompanyId,
    int ContraReceiptId,
    DateTime NewReceptionDateUtc,
    string User
);

public record VendorContraReceiptLegacyOperationDto(
    VendorContraReceiptDto? ContraReceipt,
    string Message,
    bool DateUpdated = false
);
