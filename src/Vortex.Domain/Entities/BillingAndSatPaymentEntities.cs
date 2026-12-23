using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CommercialCreditDebitNote : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string NoteType { get; set; } = "NotaCredito"; 
    public int CustomerId { get; set; }
    public string CustomerRfc { get; set; } = string.Empty;
    public string CustomerBusinessName { get; set; } = string.Empty;
    public string RelatedInvoiceUuid { get; set; } = string.Empty;
    public string RelatedInvoiceFolio { get; set; } = string.Empty;
    public string CfdiRelationType { get; set; } = "01"; 
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal Subtotal { get; set; }
    public decimal TaxVatAmount { get; set; }
    public decimal TaxRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string ConceptReason { get; set; } = string.Empty;
    public string Status { get; set; } = "Borrador"; 
    public string? PacUuid { get; set; }
    public DateTime? PacStampDateUtc { get; set; }
    public string DigitalSealSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingConceptCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public string ConceptGroupName { get; set; } = "Fletes"; 
    public string SatProductServiceCode { get; set; } = "78101802";
    public string SatUnitCode { get; set; } = "E48";
    public decimal DefaultUnitPrice { get; set; }
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatRetentionRate { get; set; } = 0.04m;
    public bool IsCashBillable { get; set; }
    public bool IsActive { get; set; } = true;
    public int? AccountingAccountId { get; set; }
    public string? AccountingAccountCode { get; set; }
    public int? ProvisionAccountId { get; set; }
    public string? ProvisionAccountCode { get; set; }
    public int? ConceptGroupId { get; set; }
    public string? SapConceptCode { get; set; }
    public bool IsIncome { get; set; } = true;
    public bool IsExpense { get; set; } = false;
    public bool AppliesToPaymentComplement { get; set; } = false;
    public string? TaxObjectCode { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SatPaymentMethodTerm : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public string TermType { get; set; } = "FormaPago"; 
    public bool IsElectronic { get; set; } = true;
    public bool RequiresVoucher { get; set; }
    public int DefaultDays { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ClientBillingSchedulePolicy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerRfc { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string BillingFrequency { get; set; } = "PorViaje"; 
    public bool EnforceStampBeforeDispatch { get; set; } = true;
    public bool EnforceCartaPorteXml { get; set; } = true;
    public int PaymentTermsDays { get; set; } = 30;
    public string? InvoiceCustomNotes { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FiscalCancellationNotice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DocumentUuid { get; set; } = string.Empty;
    public string DocumentFolio { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "Factura"; 
    public string CancellationReasonSatCode { get; set; } = "02"; 
    public string? ReplacementUuid { get; set; }
    public string CancellationStatus { get; set; } = "Solicitada"; 
    public string RequestedBy { get; set; } = "System";
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ResponseReceivedAtUtc { get; set; }
    public string DigitalSignatureHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InvoiceComplementAttachmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string InvoiceUuid { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string? RelatedContraReceiptFolio { get; set; }
    public string ComplementType { get; set; } = "RecepcionPagosREP"; 
    public string? ComplementUuid { get; set; }
    public decimal AmountApplied { get; set; }
    public string Currency { get; set; } = "MXN";
    public DateTime AttachmentDateUtc { get; set; } = DateTime.UtcNow;
    public string AttachedBy { get; set; } = "System";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingConceptExternalSystemMapping : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BillingConceptCatalogItemId { get; set; }
    public int ExternalSystemId { get; set; }
    public string ExternalCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
