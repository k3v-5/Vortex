using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.AccountsPayable.DTOs;

public record VendorInvoiceDto(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    string VendorTradeName,
    string Series,
    string Folio,
    string InvoiceNumber,
    string Uuid,
    DateTime IssueDateUtc,
    DateTime? StampedAtUtc,
    string PacProvider,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal IncomeTaxRetentionAmount,
    decimal TotalAmount,
    decimal CurrentBalance,
    string PaymentMethod,
    string PaymentForm,
    string CfdiUsage,
    string ExpenseCategory,
    string Status,
    int CreditDays,
    DateTime DueDateUtc,
    int? PurchaseOrderId,
    string PurchaseOrderFolio,
    int? WorkOrderId,
    string WorkOrderFolio,
    int? ContraReciboId,
    string ContraReciboFolio,
    bool IsThreeWayMatched,
    string MatchingNotes,
    bool IsSatCompliant,
    string SatValidationMessage,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateVendorInvoiceRequest
{
    public int VendorId { get; init; }
    public string VendorRfc { get; init; } = string.Empty;
    public string VendorLegalName { get; init; } = string.Empty;
    public string VendorTradeName { get; init; } = string.Empty;
    public string Series { get; init; } = string.Empty;
    public string Folio { get; init; } = string.Empty;
    public string Uuid { get; init; } = string.Empty;
    public DateTime IssueDateUtc { get; init; } = DateTime.UtcNow;
    public string Currency { get; init; } = "MXN";
    public decimal ExchangeRate { get; init; } = 1.0m;
    public decimal Subtotal { get; init; }
    public decimal DiscountAmount { get; init; }
    public bool IsFreightService { get; init; }
    public bool IsResicoVendor { get; init; }
    public string PaymentMethod { get; init; } = "PPD";
    public string PaymentForm { get; init; } = "03";
    public string CfdiUsage { get; init; } = "G03";
    public string ExpenseCategory { get; init; } = "REFACCIONES_TALLER";
    public int CreditDays { get; init; } = 30;
    public int? PurchaseOrderId { get; init; }
    public string PurchaseOrderFolio { get; init; } = string.Empty;
    public int? WorkOrderId { get; init; }
    public string WorkOrderFolio { get; init; } = string.Empty;
    public decimal OrderedQuantity { get; init; } = 1.0m;
    public decimal ReceivedQuantity { get; init; } = 1.0m;
    public decimal PurchaseOrderTotal { get; init; }
    public bool HasPositiveSatOpinion32D { get; init; } = true;
    public string Notes { get; init; } = string.Empty;
}

public record UpdateVendorInvoiceStatusRequest
{
    public string Status { get; init; } = string.Empty;
    public string Notes { get; init; } = string.Empty;
}

public record VendorContraReciboItemDto(
    int Id,
    int VendorContraReciboId,
    int VendorInvoiceId,
    string InvoiceSeries,
    string InvoiceFolio,
    string InvoiceUuid,
    decimal OriginalInvoiceAmount,
    decimal AmountToPay,
    decimal RemainingBalance,
    DateTime InvoiceIssueDateUtc,
    DateTime InvoiceDueDateUtc
);

public record VendorContraReciboDto(
    int Id,
    int CompanyId,
    string Folio,
    int VendorId,
    string VendorLegalName,
    string VendorRfc,
    DateTime ReceptionDateUtc,
    DateTime ScheduledPaymentDateUtc,
    int TotalInvoicesCount,
    decimal TotalAmount,
    decimal OutstandingAmount,
    string Status,
    string ReceivedBy,
    string AuthorizedBy,
    string PaymentReference,
    string Notes,
    List<VendorContraReciboItemDto> Items,
    DateTime CreatedAtUtc
);

public record CreateVendorContraReciboRequest
{
    public int VendorId { get; init; }
    public string VendorLegalName { get; init; } = string.Empty;
    public string VendorRfc { get; init; } = string.Empty;
    public DateTime ReceptionDateUtc { get; init; } = DateTime.UtcNow;
    public string ReceivedBy { get; init; } = string.Empty;
    public List<int> InvoiceIds { get; init; } = new();
    public string Notes { get; init; } = string.Empty;
}

public record AuthorizeContraReciboRequest
{
    public string AuthorizedBy { get; init; } = string.Empty;
    public string PaymentReference { get; init; } = string.Empty;
    public string Notes { get; init; } = string.Empty;
}

public record VendorPaymentScheduleDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    DateTime ScheduledDateUtc,
    DateTime? ExecutedDateUtc,
    int BankAccountId,
    string BankAccountAlias,
    int TotalInvoicesCount,
    int TotalVendorsCount,
    decimal TotalDisbursementAmountMxn,
    string Status,
    string AuthorizedBy,
    string BankSpeiBatchReference,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateVendorPaymentScheduleRequest
{
    public DateTime ScheduledDateUtc { get; init; } = DateTime.UtcNow;
    public int BankAccountId { get; init; }
    public string BankAccountAlias { get; init; } = string.Empty;
    public List<int> ContraReciboIds { get; init; } = new();
    public string AuthorizedBy { get; init; } = string.Empty;
    public string Notes { get; init; } = string.Empty;
}

public record AccountsPayableDashboardSummaryDto(
    int TotalPendingInvoicesCount,
    decimal TotalAccountsPayableBalanceMxn,
    int ActiveContraRecibosCount,
    decimal TotalScheduledPaymentsMxn,
    int TotalOverdueInvoicesCount,
    decimal TotalOverdueBalanceMxn,
    List<VendorInvoiceDto> RecentInvoices,
    List<VendorContraReciboDto> ActiveContraRecibos,
    List<VendorPaymentScheduleDto> RecentPaymentBatches
);
