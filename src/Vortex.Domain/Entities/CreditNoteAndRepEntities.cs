using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum CreditNoteStatus
{
    Draft = 1,
    ReadyToStamp = 2,
    Stamped = 3,
    PartiallyApplied = 4,
    FullyApplied = 5,
    Cancelled = 6
}

public enum CreditNoteConceptType
{
    CommercialDiscount = 1,
    FreightDamageClaim = 2,
    RateOrFuelAdjustment = 3,
    VolumeRebate = 4,
    AdministrativeCorrection = 5
}

public enum PaymentReceiptStatus
{
    Draft = 1,
    PendingPac = 2,
    Stamped = 3,
    Cancelled = 4,
    Rejected = 5
}

public enum CollectionForecastRiskLevel
{
    LowRisk = 1,
    MediumRisk = 2,
    HighRisk = 3,
    InDefault = 4
}

public class CreditNote : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Serie { get; set; } = "NC";
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public string CustomerTaxRegime { get; set; } = "601";
    public string CustomerZipCode { get; set; } = string.Empty;
    public string CfdiUse { get; set; } = "G02"; 
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public decimal Subtotal { get; set; }
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatAmount { get; set; }
    public decimal RetentionVatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AvailableBalance { get; set; }

    public CreditNoteStatus Status { get; set; } = CreditNoteStatus.Draft;
    public CreditNoteConceptType ConceptType { get; set; } = CreditNoteConceptType.CommercialDiscount;
    public string ReasonNotes { get; set; } = string.Empty;

    public string? FiscalUuid { get; set; }
    public DateTime? TimbradoAtUtc { get; set; }
    public BillingPacProvider PacProvider { get; set; } = BillingPacProvider.Edicom;
    public string? SatSeal { get; set; }
    public string? CfdiSeal { get; set; }
    public string SecurityHashSha256 { get; set; } = string.Empty;

    public bool RequiresDualApproval { get; set; }
    public bool IsApproved { get; set; }
    public string? ApprovedByUser { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }

    public ICollection<CreditNoteItem> Items { get; set; } = new List<CreditNoteItem>();
    public ICollection<CreditNoteApplication> Applications { get; set; } = new List<CreditNoteApplication>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SISTEMA";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CreditNoteItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CreditNoteId { get; set; }
    public CreditNote? CreditNote { get; set; }

    public string SatProductCode { get; set; } = "84111506"; 
    public string SatUnitCode { get; set; } = "ACT";
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1.0m;
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal RetentionVatAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public int? RelatedFreightInvoiceId { get; set; }
    public string? RelatedInvoiceFolio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SISTEMA";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CreditNoteApplication : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CreditNoteId { get; set; }
    public CreditNote? CreditNote { get; set; }

    public int FreightInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string? InvoiceFiscalUuid { get; set; }

    public decimal PreviousInvoiceBalance { get; set; }
    public decimal AppliedAmount { get; set; }
    public decimal RemainingInvoiceBalance { get; set; }
    public int InstallmentNumber { get; set; } = 1;
    public DateTime AppliedAtUtc { get; set; } = DateTime.UtcNow;
    public string AppliedByUser { get; set; } = "SISTEMA";
    public string ApplicationNotes { get; set; } = string.Empty;
    public string SecurityTokenSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SISTEMA";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PaymentReceiptComplement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Serie { get; set; } = "REP";
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public string CustomerTaxRegime { get; set; } = "601";
    public string CustomerZipCode { get; set; } = string.Empty;

    public DateTime PaymentDateUtc { get; set; }
    public string PaymentFormSat { get; set; } = "03"; 
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal TotalAmountPaid { get; set; }

    public string? OperationReference { get; set; }
    public string? SenderBankName { get; set; }
    public string? SenderRfc { get; set; }
    public string? SenderAccountOrClabe { get; set; }
    public string? ReceiverBankName { get; set; }
    public string? ReceiverRfc { get; set; }
    public string? ReceiverAccountOrClabe { get; set; }

    public decimal TotalTaxBaseIva16 { get; set; }
    public decimal TotalTaxAmountIva16 { get; set; }
    public decimal TotalTaxBaseIva8 { get; set; }
    public decimal TotalTaxAmountIva8 { get; set; }
    public decimal TotalTaxBaseIva0 { get; set; }
    public decimal TotalTaxRetentionIva { get; set; }

    public PaymentReceiptStatus Status { get; set; } = PaymentReceiptStatus.Draft;
    public bool IsReconciled { get; set; }
    public string? FiscalUuid { get; set; }
    public DateTime? TimbradoAtUtc { get; set; }
    public BillingPacProvider PacProvider { get; set; } = BillingPacProvider.Edicom;
    public string? SatSeal { get; set; }
    public string? CfdiSeal { get; set; }
    public string SecurityHashSha256 { get; set; } = string.Empty;

    public ICollection<PaymentReceiptDocRelated> RelatedDocuments { get; set; } = new List<PaymentReceiptDocRelated>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SISTEMA";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PaymentReceiptDocRelated : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int PaymentReceiptComplementId { get; set; }
    public PaymentReceiptComplement? PaymentReceiptComplement { get; set; }

    public int FreightInvoiceId { get; set; }
    public string InvoiceFiscalUuid { get; set; } = string.Empty;
    public string InvoiceSerie { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string InvoiceCurrency { get; set; } = "MXN";
    public decimal InvoiceExchangeRateEquivalence { get; set; } = 1.0m;

    public int InstallmentNumber { get; set; } = 1;
    public decimal PreviousBalanceAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingBalanceAmount { get; set; }

    public string TaxObjectCode { get; set; } = "02"; 
    public decimal BaseAmountIva { get; set; }
    public decimal TaxRateIva { get; set; } = 0.16m;
    public decimal TaxAmountIva { get; set; }
    public decimal RetentionBaseAmount { get; set; }
    public decimal RetentionRate { get; set; } = 0.04m;
    public decimal RetentionTaxAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SISTEMA";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CollectionForecastRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int FreightInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public DateTime InvoiceIssueDateUtc { get; set; }
    public DateTime DueDateUtc { get; set; }
    public int OverdueDays { get; set; }

    public decimal TotalInvoiceAmount { get; set; }
    public decimal TotalAppliedCreditNotes { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal CurrentBalance { get; set; }

    public decimal ProjectedCollectionAmount { get; set; }
    public DateTime? CustomerPromiseDateUtc { get; set; }
    public CollectionForecastRiskLevel RiskLevel { get; set; } = CollectionForecastRiskLevel.LowRisk;
    public string CollectorNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SISTEMA";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
