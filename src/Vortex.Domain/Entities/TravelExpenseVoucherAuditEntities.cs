using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ExpenseVoucherAuditHeader : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public int? AuthorizedById { get; set; }
    public string AuthorizedByName { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public DateTime? AuthorizationDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public DateTime? VerificationDate { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string VehicleCode { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public decimal DisbursedAmount { get; set; }
    public decimal VerifiedAmount { get; set; }
    public decimal BalanceRefundAmount { get; set; }
    public string Status { get; set; } = "REGISTRADA"; 
    public string Comments { get; set; } = string.Empty;
    public string CancellationReason { get; set; } = string.Empty;
    public bool IsConsolidated { get; set; }
    public int? ConsolidatedBatchId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<ExpenseVoucherAuditDetail> VoucherDetails { get; set; } = new List<ExpenseVoucherAuditDetail>();
    public virtual ICollection<ExpenseDigitalAttachment> Attachments { get; set; } = new List<ExpenseDigitalAttachment>();
}

public class ExpenseVoucherAuditDetail : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ExpenseHeaderId { get; set; }
    public virtual ExpenseVoucherAuditHeader? ExpenseHeader { get; set; }

    public string DocumentType { get; set; } = "FACTURA_CFDI"; 
    public string DocumentFolio { get; set; } = string.Empty;
    public string DocumentSeries { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public string SupplierRfc { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; } = DateTime.UtcNow;

    public string ExpenseCategory { get; set; } = string.Empty; 
    public bool IsTaxDeductible { get; set; } = true;
    public decimal SubtotalAmount { get; set; }
    public decimal VatPercentage { get; set; } = 16.0m;
    public decimal VatAmount { get; set; }
    public decimal VatRetainedAmount { get; set; }
    public decimal OtherTaxesAmount { get; set; }
    public decimal NetTotalAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }

    public string ImmediateBossAuditor { get; set; } = string.Empty;
    public DateTime? ImmediateBossAuditDate { get; set; }
    public string AccountingAuditor { get; set; } = string.Empty;
    public DateTime? AccountingAuditDate { get; set; }

    public string Status { get; set; } = "REGISTRADO"; 
    public string Notes { get; set; } = string.Empty;
    public int? XmlFileId { get; set; }
    public int? PdfFileId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseDigitalAttachment : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ExpenseHeaderId { get; set; }
    public virtual ExpenseVoucherAuditHeader? ExpenseHeader { get; set; }
    public int? VoucherDetailId { get; set; }

    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public string HashSha256 { get; set; } = string.Empty;
    public string AttachmentCategory { get; set; } = "CFDI_XML"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseConsolidatedBatch : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public int ConsolidatedRequestsCount { get; set; }
    public decimal TotalRequestedAmount { get; set; }
    public decimal TotalVerifiedAmount { get; set; }
    public decimal ConsolidatedNetBalance { get; set; }
    public string Status { get; set; } = "CONSOLIDADO"; 
    public string ConsolidationReason { get; set; } = string.Empty;
    public string ProcessedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExtraordinaryExpenseAuthorization : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string IncidentFolio { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string ExpenseConcept { get; set; } = string.Empty; 
    public decimal AmountRequested { get; set; }
    public decimal AmountApproved { get; set; }
    public string Justification { get; set; } = string.Empty;
    public string LocationHighway { get; set; } = string.Empty;
    public string ApprovalStatus { get; set; } = "PENDIENTE"; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? ApprovalDate { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseVoucherLookupItem
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExtraInfo { get; set; } = string.Empty;
    public decimal NumericValue { get; set; }
    public bool IsActive { get; set; } = true;
}
