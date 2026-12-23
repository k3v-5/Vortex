using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum RequisitionStatus
{
    Borrador = 1,
    Solicitada = 2,
    Aprobada = 3,
    ConvertidaAOrden = 4,
    SurtidaParcial = 5,
    SurtidaTotal = 6,
    Rechazada = 7,
    Cancelada = 8
}

public enum PurchaseOrderStatus
{
    Borrador = 1,
    PorAutorizar = 2,
    Autorizada = 3,
    EnviadaProveedor = 4,
    RecibidaParcial = 5,
    Completada = 6,
    Rechazada = 7,
    Cancelada = 8
}

public enum VendorQuotationStatus
{
    Borrador = 1,
    Enviada = 2,
    EnRevision = 3,
    Seleccionada = 4,
    Rechazada = 5
}

public enum PurchaseDestinationType
{
    Unidad = 1,
    Taller = 2,
    Almacen = 3,
    Administrativo = 4
}

public class PurchaseRequisition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int RequestedByEmployeeId { get; set; }
    public string RequestedByEmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public PurchaseDestinationType DestinationType { get; set; } = PurchaseDestinationType.Almacen;
    public string TargetUnitNumber { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime RequiredDateUtc { get; set; } = DateTime.UtcNow.AddDays(3);
    public string Justification { get; set; } = string.Empty;
    public RequisitionStatus Status { get; set; } = RequisitionStatus.Solicitada;
    public string? AuthorizedByUser { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public decimal EstimatedSubtotal { get; set; }
    public decimal EstimatedTax { get; set; }
    public decimal EstimatedTotal { get; set; }

    public List<PurchaseRequisitionItem> Items { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PurchaseRequisitionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int PurchaseRequisitionId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PartNumber { get; set; } = string.Empty;
    public decimal QuantityRequested { get; set; }
    public decimal QuantityApproved { get; set; }
    public decimal QuantityFilled { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal EstimatedUnitPrice { get; set; }
    public decimal EstimatedTotal { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorQuotation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int PurchaseRequisitionId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public DateTime QuotationDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpirationDateUtc { get; set; } = DateTime.UtcNow.AddDays(15);
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public int CreditDays { get; set; }
    public int DeliveryDays { get; set; }
    public string PaymentTerms { get; set; } = "Crédito 30 días";
    public VendorQuotationStatus Status { get; set; } = VendorQuotationStatus.EnRevision;
    public string? SelectionNotes { get; set; }
    public string? SelectedByUser { get; set; }
    public DateTime? SelectedAtUtc { get; set; }

    public List<VendorQuotationItem> Items { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorQuotationItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int VendorQuotationId { get; set; }
    public int? RequisitionItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TaxPercent { get; set; } = 16.0m;
    public decimal Subtotal { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsAvailable { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int? PurchaseRequisitionId { get; set; }
    public int? VendorQuotationId { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorEmail { get; set; } = string.Empty;
    public string VendorPhone { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime PromisedDeliveryDateUtc { get; set; } = DateTime.UtcNow.AddDays(5);
    public PurchaseDestinationType DestinationType { get; set; } = PurchaseDestinationType.Almacen;
    public string TargetUnitNumber { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentTerms { get; set; } = "Crédito 30 días";
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.PorAutorizar;
    public string Observations { get; set; } = string.Empty;

    public string? FirstApprovedByUser { get; set; }
    public DateTime? FirstApprovedAtUtc { get; set; }
    public string? SecondApprovedByUser { get; set; }
    public DateTime? SecondApprovedAtUtc { get; set; }
    public bool RequiresDualApproval { get; set; }
    public string? ApprovalDigestSha256 { get; set; }

    public string? SupplierInvoiceFolio { get; set; }
    public string? SupplierInvoiceUuid { get; set; }
    public bool IsSentToVendor { get; set; }

    public List<ProcurementOrderItem> Items { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementOrderItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ProcurementOrderId { get; set; }
    public int? RequisitionItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PartNumber { get; set; } = string.Empty;
    public decimal QuantityOrdered { get; set; }
    public decimal QuantityReceived { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TaxPercent { get; set; } = 16.0m;
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public int WarehouseId { get; set; } = 1;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
