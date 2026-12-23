using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PurchaseOrderAuthorization : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PurchaseOrderId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal TotalAmountMxn { get; set; }
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; 
    public bool RequiresTieredAuthorization { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizationDateUtc { get; set; }
    public string RejectionReason { get; set; } = string.Empty;
    public string OperationalBaseCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PurchaseOrderLineItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PurchaseOrderId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public int LineItemNumber { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPriceMxn { get; set; }
    public decimal SubtotalMxn { get; set; }
    public decimal VatRatePercentage { get; set; } = 16.0m;
    public decimal VatAmountMxn { get; set; }
    public decimal TotalMxn { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public string PartCategory { get; set; } = "REFACCIONES";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InvoicePurchaseOrderLink : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SupplierInvoiceId { get; set; }
    public string SupplierInvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public int PurchaseOrderId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public decimal LinkedAmountMxn { get; set; }
    public decimal InvoiceTotalMxn { get; set; }
    public decimal PendingBalanceMxn { get; set; }
    public string LinkStatus { get; set; } = "VINCULADO"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InvoicePartRelationship : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SupplierInvoiceId { get; set; }
    public string SupplierInvoiceFolio { get; set; } = string.Empty;
    public string PartCode { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public int? WorkOrderId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCostMxn { get; set; }
    public decimal TotalCostMxn { get; set; }
    public bool IsInventoryItem { get; set; } = true;
    public string WarehouseCode { get; set; } = "ALM-CENTRAL";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PaymentSchedulingBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public DateTime ScheduledPaymentDateUtc { get; set; }
    public int BankAccountId { get; set; }
    public string BankAccountNumber { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public decimal TotalBatchAmountMxn { get; set; }
    public int TotalItemsCount { get; set; }
    public string BatchStatus { get; set; } = "PROGRAMADO"; 
    public string ApprovedBy { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PaymentSchedulingItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BatchId { get; set; }
    public int SupplierInvoiceId { get; set; }
    public string SupplierInvoiceFolio { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal ScheduledAmountMxn { get; set; }
    public decimal RemainingBalanceMxn { get; set; }
    public decimal CommissionPercentage { get; set; }
    public decimal CommissionAmountMxn { get; set; }
    public string PaymentMethodCode { get; set; } = "03"; 
    public string PaymentStatus { get; set; } = "PROGRAMADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MassivePaymentDisbursement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DisbursementFolio { get; set; } = string.Empty;
    public int BatchId { get; set; }
    public int? AccountingVoucherId { get; set; }
    public string BankingReference { get; set; } = string.Empty;
    public decimal TotalDisbursedMxn { get; set; }
    public DateTime DisbursementDateUtc { get; set; }
    public string ExecutedBy { get; set; } = string.Empty;
    public string BankConfirmationSlip { get; set; } = string.Empty;
    public string ExecutionNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehousePurchaseRequisition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RequisitionFolio { get; set; } = string.Empty;
    public string DepartmentCode { get; set; } = "TALLER";
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequiredDateUtc { get; set; }
    public decimal EstimatedCostMxn { get; set; }
    public string Status { get; set; } = "PENDIENTE"; 
    public int? ConvertedToPurchaseOrderId { get; set; }
    public string Justification { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GoodsReceiptConfirmation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public int PurchaseOrderId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public DateTime ReceiptDateUtc { get; set; }
    public bool HasDiscrepancy { get; set; }
    public string DiscrepancyNotes { get; set; } = string.Empty;
    public bool IsLiberated { get; set; } = true;
    public DateTime? LiberationDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
