using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FreightInvoiceUsaExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightInvoiceId { get; set; }
    public int BusinessUnitId { get; set; }
    public bool SinTimbreFiscal { get; set; }
    public string? CustomerAddress { get; set; }
    public string? PlaceOfIssue { get; set; }
    public string? PaymentConditions { get; set; }
    public string? PurchaseOrderFolio { get; set; }
    public string? RelationTypeCode { get; set; }
    public string? Observations { get; set; }
    public string? InternalControlUuid { get; set; }
    public string? PdfDocumentTokenSha256 { get; set; }
    public DateTime? PdfGeneratedAtUtc { get; set; }
    public DateTime? UsaCancelledAtUtc { get; set; }
    public string? UsaCancellationUser { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorPayableLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VendorPayableInvoiceId { get; set; }
    public int? PurchaseOrderId { get; set; }
    public int? MaintenanceWorkOrderId { get; set; }
    public int? PolicyId { get; set; }
    public string? PolicyFolio { get; set; }
    public DateTime PolicyDateUtc { get; set; }
    public DateTime DocumentDateUtc { get; set; }
    public DateTime? TentativePaymentDateUtc { get; set; }
    public string? VendorAccountType { get; set; }
    public int? BeneficiaryBankAccountId { get; set; }
    public decimal SubtotalModified { get; set; }
    public decimal CfdiAdjustmentAmount { get; set; }
    public bool IsPaidWithPettyCash { get; set; }
    public bool IsDeferred { get; set; }
    public bool IsNonCreditable { get; set; }
    public string XmlReadMode { get; set; } = string.Empty;
    public string AccountingStatus { get; set; } = "CAPTURADA";
    public string VendorPortalValidationStatus { get; set; } = "PENDIENTE";
    public int RelatedCfdiCount { get; set; }
    public string? ConceptNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorPayableCostCenterAllocation : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VendorPayableInvoiceId { get; set; }
    public string CostCenterCode { get; set; } = string.Empty;
    public string CostCenterName { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
