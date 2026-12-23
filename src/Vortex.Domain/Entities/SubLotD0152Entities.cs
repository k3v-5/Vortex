using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PurchaseInvoiceV2LinkExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VendorPayableInvoiceId { get; set; }
    public long? WarehouseReceiptId { get; set; }
    public int? ExternalMaintenanceOrderId { get; set; }
    public int? XmlDocumentId { get; set; }
    public int? PdfDocumentId { get; set; }
    public int? CashBoxId { get; set; }
    public int? AccountingConceptAccountId { get; set; }
    public int? PolicyId { get; set; }
    public string? PolicyFolio { get; set; }
    public string PolicyStatus { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExternalMaintenanceInvoiceExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ExternalRepairWorkOrderId { get; set; }
    public int VendorPayableInvoiceId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string WorkOrderType { get; set; } = string.Empty;
    public string WorkOrderVendorName { get; set; } = string.Empty;
    public int? PolicyId { get; set; }
    public string? PolicyFolio { get; set; }
    public string PolicyStatus { get; set; } = "PENDIENTE";
    public int? AccountingConceptAccountId { get; set; }
    public string? ConceptAccountType { get; set; }
    public int? CashBoxId { get; set; }
    public string? AuthorizerUser { get; set; }
    public string? InternalNotes { get; set; }
    public int? XmlDocumentId { get; set; }
    public int? PdfDocumentId { get; set; }
    public int? FiscalInvoiceId { get; set; }
    public DateTime DocumentDateUtc { get; set; }
    public DateTime PolicyDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BillingConceptEquipmentAccountsExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BillingConceptCatalogItemId { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "ACTIVO";
    public int? MoralAccountId { get; set; }
    public string? MoralAccountCode { get; set; }
    public int? PhysicalAccountId { get; set; }
    public string? PhysicalAccountCode { get; set; }
    public int? BoxAccountId { get; set; }
    public string? BoxAccountCode { get; set; }
    public int? CraneAccountId { get; set; }
    public string? CraneAccountCode { get; set; }
    public int? AutoCarrierAccountId { get; set; }
    public string? AutoCarrierAccountCode { get; set; }
    public int? MiniCarrierAccountId { get; set; }
    public string? MiniCarrierAccountCode { get; set; }
    public int? FlatbedAccountId { get; set; }
    public string? FlatbedAccountCode { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProductFamilyLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProductFamilyId { get; set; }
    public string FamilyType { get; set; } = string.Empty;
    public int ParentFamilyId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public int PreventiveAccountingAccountId { get; set; }
    public string? PreventiveAccountingAccountName { get; set; }
    public int CorrectiveAccountingAccountId { get; set; }
    public string? CorrectiveAccountingAccountName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeveranceReceiptLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeSeveranceSettlementId { get; set; }
    public string SubStatus { get; set; } = "PENDIENTE";
    public int YearsOfService { get; set; }
    public int VacationYearsOfService { get; set; }
    public int FiscalYearDays { get; set; }
    public int DaysSinceLastAnniversary { get; set; }
    public bool IsLiquidacion { get; set; }
    public bool IsFiscal { get; set; } = true;
    public decimal PendingPaymentDays { get; set; }
    public string IsrCalculationType { get; set; } = "TABLA";
    public string? AuthorizationPolicyFolio { get; set; }
    public string? PaymentPolicyFolio { get; set; }
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
