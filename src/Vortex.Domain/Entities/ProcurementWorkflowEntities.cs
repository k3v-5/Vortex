using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ProcurementPurchaseOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string OrderFolio { get; set; } = string.Empty; 
    public int? RequisitionId { get; set; }
    public string? RequisitionFolio { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string DestinationType { get; set; } = "ALMACEN"; 
    public int? DestinationId { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PromisedDeliveryDateUtc { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal RetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string PaymentTerms { get; set; } = "CREDITO_30_DIAS"; 
    public string ApprovalStatus { get; set; } = "PENDING"; 
    public int CurrentApprovalLevel { get; set; } = 1;
    public int RequiredApprovalLevels { get; set; } = 1;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public List<ProcurementPurchaseOrderItem> Items { get; set; } = new();
    public List<ProcurementApprovalStep> ApprovalSteps { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementPurchaseOrderItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int PurchaseOrderId { get; set; }
    public int? PartItemId { get; set; }
    public string PartNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal UnitPrice { get; set; }
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatAmount { get; set; }
    public decimal RetentionRate { get; set; } = 0.0m;
    public decimal RetentionAmount { get; set; }
    public decimal Subtotal { get; set; }
    public decimal LineTotal { get; set; }
    public decimal DeliveredQuantity { get; set; }
    public decimal PendingQuantity { get; set; }
    public string ItemStatus { get; set; } = "PENDING"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementApprovalStep : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int PurchaseOrderId { get; set; }
    public int StepOrder { get; set; } 
    public string ApproverRole { get; set; } = "JEFE_COMPRAS"; 
    public int? ApproverUserId { get; set; }
    public string ApproverUserName { get; set; } = string.Empty;
    public string Decision { get; set; } = "PENDING"; 
    public DateTime? DecisionDateUtc { get; set; }
    public string Comments { get; set; } = string.Empty;
    public decimal MaxAuthorizedAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementVendorInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? PurchaseOrderId { get; set; }
    public string? PurchaseOrderFolio { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string InvoiceSeries { get; set; } = "FAC";
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty; 
    public DateTime IssueDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime DueDateUtc { get; set; } = DateTime.UtcNow.AddDays(30);
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal RetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "REGISTERED"; 
    public string? PdfUrl { get; set; }
    public string? XmlUrl { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementPurchasePayment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int InvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int? PurchaseOrderId { get; set; }
    public decimal PaymentAmount { get; set; }
    public DateTime PaymentDateUtc { get; set; } = DateTime.UtcNow;
    public string PaymentMethod { get; set; } = "TRANSFERENCIA_SPEI"; 
    public int? BankAccountId { get; set; }
    public string BankAccountName { get; set; } = string.Empty;
    public string BankReference { get; set; } = string.Empty;
    public string Status { get; set; } = "SCHEDULED"; 
    public string? ConfirmedBy { get; set; }
    public DateTime? ConfirmedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementVendorPriceList : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string ListCode { get; set; } = string.Empty; 
    public DateTime EffectiveStartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime EffectiveEndDateUtc { get; set; } = DateTime.UtcNow.AddYears(1);
    public string Status { get; set; } = "ACTIVE"; 
    public string Notes { get; set; } = string.Empty;

    public List<ProcurementVendorPriceListItem> Items { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementVendorPriceListItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int PriceListId { get; set; }
    public string PartNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal MinimumOrderQuantity { get; set; } = 1.0m;
    public int LeadTimeDays { get; set; } = 3;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementWarrantyProvider : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string WarrantyPolicyFolio { get; set; } = string.Empty; 
    public string CoverageType { get; set; } = "REFACCIONES"; 
    public DateTime EffectiveUntilUtc { get; set; } = DateTime.UtcNow.AddYears(1);
    public decimal MaxCoverageAmount { get; set; } = 250000.0m;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
