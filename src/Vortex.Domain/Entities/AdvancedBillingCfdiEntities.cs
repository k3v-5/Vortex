using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BillingInvoiceMaster : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string Series { get; set; } = "F";
    public string Folio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientRfc { get; set; } = string.Empty;
    public string ClientBusinessName { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "PPD"; 
    public string PaymentForm { get; set; } = "99"; 
    public string CfdiUse { get; set; } = "G03"; 
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal SubtotalAmount { get; set; }
    public decimal VatPercentage { get; set; } = 16.0m;
    public decimal VatAmount { get; set; }
    public decimal RetentionVatPercentage { get; set; } = 4.0m;
    public decimal RetentionVatAmount { get; set; }
    public decimal RetentionIsrPercentage { get; set; } = 0.0m;
    public decimal RetentionIsrAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PendingBalance { get; set; }
    public string Status { get; set; } = "PREFACTURA"; 
    public bool IsRetained { get; set; }
    public DateTime? RetainedUntilUtc { get; set; }
    public string? RetentionReason { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public string? PacAuthorizationNumber { get; set; }
    public string? DigitalStampSat { get; set; }
    public string? OriginalStringSat { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<BillingInvoiceItem> Items { get; set; } = new List<BillingInvoiceItem>();
    public ICollection<BillingOrderLink> OrderLinks { get; set; } = new List<BillingOrderLink>();
}

public class BillingInvoiceItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int InvoiceMasterId { get; set; }
    public string SatProductCode { get; set; } = "78101800"; 
    public string SatUnitCode { get; set; } = "E48"; 
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1.0m;
    public decimal UnitPrice { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal RetentionVatAmount { get; set; }
    public decimal RetentionIsrAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingOrderLink : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int InvoiceMasterId { get; set; }
    public int ShippingOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public decimal BilledOrderAmount { get; set; }
    public DateTime LinkedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingConceptGroup : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string GroupCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DefaultSatProductCode { get; set; } = "78101800";
    public string DefaultSatUnitCode { get; set; } = "E48";
    public bool AppliesVatRetention4Pct { get; set; } = true;
    public bool AppliesIsrRetention { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingClientFrequencyConfig : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int ClientId { get; set; }
    public string ClientBusinessName { get; set; } = string.Empty;
    public string FrequencyType { get; set; } = "SEMANAL"; 
    public int CutoffDay { get; set; } = 5; 
    public int CreditDaysAllowed { get; set; } = 30;
    public decimal MaxCreditAmount { get; set; } = 500000.0m;
    public bool RequiresProofOfDeliveryPod { get; set; } = true;
    public bool RequiresPurchaseOrderRef { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingCancellationRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int InvoiceMasterId { get; set; }
    public string FiscalUuid { get; set; } = string.Empty;
    public string CancellationMotive { get; set; } = "02"; 
    public string? ReplacementUuid { get; set; }
    public string? SatAcknowledgmentXml { get; set; }
    public string CancellationStatus { get; set; } = "SOLICITADA"; 
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime CancellationRequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CancellationConfirmedAtUtc { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingVaultDocument : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string DocumentType { get; set; } = "INGRESO"; 
    public string FiscalUuid { get; set; } = string.Empty;
    public string IssuerRfc { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public string HashSha256 { get; set; } = string.Empty;
    public bool IsValidXmlStructure { get; set; } = true;
    public DateTime IssueDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingLookupItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string Category { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? AdditionalValue { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
