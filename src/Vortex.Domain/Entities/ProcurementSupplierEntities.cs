using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public class SupplierPriceList
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ListCode { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierRfc { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal DefaultDiscountPercent { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<SupplierPriceListItem> Items { get; set; } = new List<SupplierPriceListItem>();
}

public class SupplierPriceListItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PriceListId { get; set; }
    public int SupplyItemId { get; set; }
    public string SupplyItemCode { get; set; } = string.Empty;
    public string SupplyItemName { get; set; } = string.Empty;
    public string? ManufacturerPartNumber { get; set; }
    public decimal BaseListPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal AgreedNetPrice { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public SupplierPriceList? PriceList { get; set; }
}

public class OperationalSupplyItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "REFACCIONES_MOTOR";
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal AverageCost { get; set; }
    public decimal LastPurchasePrice { get; set; }
    public decimal MinStock { get; set; }
    public decimal MaxStock { get; set; }
    public decimal CurrentStock { get; set; }
    public bool HasWarrantyCoverage { get; set; }
    public int WarrantyDays { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SupplyRequisition
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RequisitionFolio { get; set; } = string.Empty;
    public int RequestedByWorkerId { get; set; }
    public string RequestedByWorkerName { get; set; } = string.Empty;
    public string Department { get; set; } = "TALLER_MECANICO";
    public string Priority { get; set; } = "NORMAL";
    public int? TargetUnitId { get; set; }
    public string? TargetUnitEconomicNumber { get; set; }
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public DateTime RequiredDate { get; set; }
    public decimal EstimatedTotalCost { get; set; }
    public string Status { get; set; } = "SOLICITADA";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedDate { get; set; }
    public string? Justification { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<SupplyRequisitionItem> Items { get; set; } = new List<SupplyRequisitionItem>();
}

public class SupplyRequisitionItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int RequisitionId { get; set; }
    public int SupplyItemId { get; set; }
    public string SupplyItemCode { get; set; } = string.Empty;
    public string SupplyItemName { get; set; } = string.Empty;
    public decimal QuantityRequested { get; set; }
    public decimal QuantityDispensed { get; set; }
    public decimal EstimatedUnitPrice { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public SupplyRequisition? Requisition { get; set; }
}

public class DirectWarehouseReceipt
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = "Almacén Central Apodaca";
    public DateTime ReceiptDate { get; set; } = DateTime.UtcNow;
    public string ReferenceDocumentNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string ReasonForDirectEntry { get; set; } = "EMERGENCIA_AUXILIO_VIAL";
    public int? VehicleUnitId { get; set; }
    public string? VehicleEconomicNumber { get; set; }
    public string ReceivedByWorkerName { get; set; } = string.Empty;
    public string Status { get; set; } = "RECIBIDO";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SupplierInvoiceMatchRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string FiscalUuid { get; set; } = string.Empty;
    public string InvoiceSeriesFolio { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierRfc { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public int? PurchaseOrderId { get; set; }
    public string? PurchaseOrderFolio { get; set; }
    public DateTime EmissionDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public string Currency { get; set; } = "MXN";
    public string TreasuryPaymentStatus { get; set; } = "PROGRAMADO";
    public DateTime? ScheduledPaymentDate { get; set; }
    public string? ProofAttachmentFileName { get; set; }
    public string Status { get; set; } = "VALIDADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProcurementLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LookupType { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ExtraData1 { get; set; }
    public string? ExtraData2 { get; set; }
    public decimal? NumericValue1 { get; set; }
    public decimal? NumericValue2 { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
