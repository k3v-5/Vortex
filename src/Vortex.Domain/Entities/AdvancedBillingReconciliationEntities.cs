using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AdvancedBillingMasterInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string SatUuid { get; set; } = string.Empty;
    public string IssuerRfc { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string ReceiverBusinessName { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public string CfdiType { get; set; } = "I"; 
    public string PaymentMethod { get; set; } = "PPD"; 
    public string PaymentForm { get; set; } = "99"; 
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal SubtotalAmount { get; set; }
    public decimal TransferredIvaAmount { get; set; }
    public decimal RetainedIvaAmount { get; set; }
    public decimal RetainedIsrAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OutstandingBalanceAmount { get; set; }
    public string InvoiceStatus { get; set; } = "BORRADOR"; 
    public string? CancellationReason { get; set; }
    public string? RelatedUuid { get; set; }
    public string? RelationType { get; set; } 
    public string? BillingFrequency { get; set; } = "POR_EVENTO";
    public string? InternalNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AdvancedBillingInvoiceLineItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MasterInvoiceId { get; set; }
    public string SatProductServiceCode { get; set; } = "78101802";
    public string SatUnitCode { get; set; } = "E48";
    public string ItemDescription { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1.0m;
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TransferredIvaRate { get; set; } = 0.16m;
    public decimal TransferredIvaAmount { get; set; }
    public decimal RetainedIvaRate { get; set; } = 0.04m;
    public decimal RetainedIvaAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string TaxObjectCode { get; set; } = "02"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class XmlIngestionBatchPackage : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public string BatchType { get; set; } = "INGRESO"; 
    public string PackageFileName { get; set; } = string.Empty;
    public int TotalFilesCount { get; set; }
    public int ValidFilesCount { get; set; }
    public int RejectedFilesCount { get; set; }
    public decimal TotalBatchAmount { get; set; }
    public string ProcessingStatus { get; set; } = "COMPLETADO"; 
    public string? ProcessingNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class XmlIngestionParsedRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BatchPackageId { get; set; }
    public string SatUuid { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string IssuerRfc { get; set; } = string.Empty;
    public string IssuerName { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public string CfdiType { get; set; } = "I";
    public string CfdiVersion { get; set; } = "4.0";
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string SatValidationStatus { get; set; } = "VALIDO_VIGENTE"; 
    public string? ValidationErrorMessage { get; set; }
    public bool IsReconciled { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PendingDocumentAuditAlert : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DocumentType { get; set; } = "CARTA_PORTE_PENDIENTE"; 
    public string SourceFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime DocumentDateUtc { get; set; }
    public int ElapsedDays { get; set; }
    public decimal PendingAmount { get; set; }
    public string AlertSeverity { get; set; } = "MEDIO"; 
    public bool IsResolved { get; set; }
    public string? ResolutionActionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PaymentReconciliationApplication : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MasterInvoiceId { get; set; }
    public string PaymentComplementFolio { get; set; } = string.Empty;
    public string PaymentUuid { get; set; } = string.Empty;
    public int InstallmentNumber { get; set; } = 1;
    public decimal PreviousBalanceAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingBalanceAmount { get; set; }
    public DateTime PaymentDateUtc { get; set; }
    public string PaymentForm { get; set; } = "03"; 
    public string ReconciliationStatus { get; set; } = "APLICADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerDebitNoteItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DebitNoteFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int? RelatedInvoiceId { get; set; }
    public string RelatedInvoiceFolio { get; set; } = string.Empty;
    public string DebitReasonCategory { get; set; } = "DEMORAS_ESTADIAS"; 
    public decimal DebitAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "ACTIVA"; 
    public string? JustificationText { get; set; }
    public bool RequiresManagerApproval { get; set; }
    public bool IsApproved { get; set; }
    public string? ApprovedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingFrequencySchedule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string FrequencyCode { get; set; } = "SEMANAL_VIERNES"; 
    public string FrequencyDescription { get; set; } = string.Empty;
    public int CutoffDay { get; set; } = 5;
    public int PaymentTermsDays { get; set; } = 15;
    public string PreferredPaymentMethod { get; set; } = "PPD";
    public string PreferredPaymentForm { get; set; } = "03";
    public string BillingContactEmail { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PaymentTermsCategory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TermsCode { get; set; } = string.Empty;
    public string TermsName { get; set; } = string.Empty;
    public int CreditDays { get; set; }
    public string DefaultPaymentMethod { get; set; } = "PPD";
    public bool RequiresCreditApproval { get; set; }
    public decimal MaxCreditLimit { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorBillingObservationIncident : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VendorId { get; set; }
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string SatUuid { get; set; } = string.Empty;
    public string ObservationCategory { get; set; } = "DISCREPANCIA_MONTOS"; 
    public string ObservationDetails { get; set; } = string.Empty;
    public decimal DiscrepancyAmount { get; set; }
    public string ResolutionStatus { get; set; } = "EN_REVISION"; 
    public string? ResolutionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
