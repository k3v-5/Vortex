using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class VendorInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }

    public int VendorId { get; set; }
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorLegalName { get; set; } = string.Empty;
    public string VendorTradeName { get; set; } = string.Empty;

    public string Series { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string InvoiceNumber => string.IsNullOrWhiteSpace(Series) ? Folio : $"{Series}-{Folio}";
    public string Uuid { get; set; } = string.Empty;
    public DateTime IssueDateUtc { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public string PacProvider { get; set; } = "SAT_OFFLINE_PAC";

    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal VatAmount { get; set; } 
    public decimal VatRetentionAmount { get; set; } 
    public decimal IncomeTaxRetentionAmount { get; set; } 
    public decimal TotalAmount { get; set; }
    public decimal CurrentBalance { get; set; }

    public string PaymentMethod { get; set; } = "PPD"; 
    public string PaymentForm { get; set; } = "03"; 
    public string CfdiUsage { get; set; } = "G03"; 
    public string ExpenseCategory { get; set; } = "REFACCIONES_TALLER"; 

    public string Status { get; set; } = "RECIBIDA"; 
    public int CreditDays { get; set; } = 30;
    public DateTime DueDateUtc { get; set; }

    public int? PurchaseOrderId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public int? WorkOrderId { get; set; }
    public string WorkOrderFolio { get; set; } = string.Empty;
    public int? ContraReciboId { get; set; }
    public string ContraReciboFolio { get; set; } = string.Empty;

    public bool IsThreeWayMatched { get; set; }
    public string MatchingNotes { get; set; } = string.Empty;

    public bool IsSatCompliant { get; set; } = true;
    public string SatValidationMessage { get; set; } = "Validación CFDI 4.0 conforme ante lista negra SAT.";

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorContraRecibo : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 

    public int VendorId { get; set; }
    public string VendorLegalName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;

    public DateTime ReceptionDateUtc { get; set; }
    public DateTime ScheduledPaymentDateUtc { get; set; }

    public int TotalInvoicesCount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OutstandingAmount { get; set; }

    public string Status { get; set; } = "EMITIDO"; 
    public string ReceivedBy { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public string PaymentReference { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public List<VendorContraReciboItem> Items { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorContraReciboItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int VendorContraReciboId { get; set; }

    public int VendorInvoiceId { get; set; }
    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string InvoiceUuid { get; set; } = string.Empty;

    public decimal OriginalInvoiceAmount { get; set; }
    public decimal AmountToPay { get; set; }
    public decimal RemainingBalance { get; set; }

    public DateTime InvoiceIssueDateUtc { get; set; }
    public DateTime InvoiceDueDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorPaymentSchedule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty; 

    public DateTime ScheduledDateUtc { get; set; }
    public DateTime? ExecutedDateUtc { get; set; }

    public int BankAccountId { get; set; }
    public string BankAccountAlias { get; set; } = string.Empty;

    public int TotalInvoicesCount { get; set; }
    public int TotalVendorsCount { get; set; }
    public decimal TotalDisbursementAmountMxn { get; set; }

    public string Status { get; set; } = "PROGRAMADO"; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public string BankSpeiBatchReference { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
