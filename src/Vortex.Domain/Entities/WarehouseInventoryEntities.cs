using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum WarehouseStoreType
{
    GeneralRefacciones = 1,
    TallerMantenimiento = 2,
    LlantasYNeumaticos = 3,
    LlantasNeumaticos = 3,
    AceitesYLubricantes = 4,
    PatioManiobras = 5
}

public enum WarehouseType
{
    Central = 1,
    WorkshopSatellite = 2,
    ToolCrib = 3,
    YardMobile = 4,
    QuarantineDamaged = 5
}

public enum WarehouseInboundStatus
{
    Pendiente = 1,
    Recibido = 2,
    Rechazado = 3
}

public enum WarehouseDispatchStatus
{
    Pendiente = 1,
    Despachado = 2,
    Cancelado = 3
}

public enum WarehouseDispatchType
{
    MantenimientoOrdenTrabajo = 1,
    TraspasoEntreBodegas = 2,
    AjusteMerma = 3,
    ConsumoInterno = 4
}

public enum PhysicalAuditType
{
    TotalAnual = 1,
    CiclicoPorFamilia = 2,
    AleatorioSorpresivo = 3
}

public enum PhysicalAuditStatus
{
    Programado = 1,
    EnConteo = 2,
    ConciliadoAjustado = 3,
    Cancelado = 4
}

public enum KardexMovementType
{
    EntradaCompra = 1,
    SalidaConsumoOT = 2,
    SalidaMantenimiento = 2,
    TraspasoSalida = 3,
    TraspasoEntrada = 4,
    AjusteFisicoAlta = 5,
    AjusteFisicoBaja = 6
}

public enum WarehouseMovementDocumentType
{
    ReceiptPurchaseOrder = 1,
    ExpressWorkshopIssue = 2,
    InterWarehouseTransferOut = 3,
    InterWarehouseTransferIn = 4,
    ReturnFromWorkshop = 5,
    CyclicAuditAdjustment = 6
}

public enum WarehouseMovementStatus
{
    Draft = 1,
    DispatchedInTransit = 2,
    CompletedReceived = 3,
    Cancelled = 4
}

public enum WarehouseAbcClassificationFilter
{
    All = 1,
    CategoryA_HighValue = 2,
    CategoryB_MediumRotation = 3,
    CategoryC_Consumables = 4
}

public enum WarehouseCyclicAuditStatus
{
    DraftScheduled = 1,
    CountingInProgress = 2,
    UnderSupervisionReview = 3,
    ReconciledClosed = 4,
    Cancelled = 5
}

public class WarehouseStore
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public WarehouseStoreType WarehouseType { get; set; } = WarehouseStoreType.GeneralRefacciones;
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public long? ManagerEmployeeId { get; set; }
    public string ManagerName { get; set; } = string.Empty;
    public decimal StorageCapacityM3 { get; set; }
    public bool IsDefault { get; set; }
    public string AccountingAccountCode { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public virtual ICollection<WarehouseStockItem> StockItems { get; set; } = new List<WarehouseStockItem>();
    public virtual ICollection<WarehouseInboundReceipt> InboundReceipts { get; set; } = new List<WarehouseInboundReceipt>();
    public virtual ICollection<WarehouseOutboundDispatch> OutboundDispatches { get; set; } = new List<WarehouseOutboundDispatch>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseStockItem
{
    public long Id { get; set; }
    public long CompanyId { get; set; }

    public long WarehouseStoreId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ProductCategory { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = "PZA";
    public string Aisle { get; set; } = string.Empty;
    public string Rack { get; set; } = string.Empty;
    public string Shelf { get; set; } = string.Empty;
    public string BinLocation { get; set; } = string.Empty;

    public decimal CurrentPhysicalStock { get; set; }
    public decimal ReservedStock { get; set; }
    public decimal AvailableStock { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal MaximumStock { get; set; }
    public decimal ReorderPoint { get; set; }
    public decimal AverageUnitCost { get; set; }
    public decimal LastPurchaseCost { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public bool IsActive { get; set; } = true;

    public long WarehouseId { get => WarehouseStoreId; set => WarehouseStoreId = value; }
    public string WarehouseCode { get; set; } = string.Empty;
    public long ProductId { get; set; }
    public string ProductName { get => Description; set => Description = value; }
    public string FamilyCategory { get => ProductCategory; set => ProductCategory = value; }
    public decimal CurrentStock { get => CurrentPhysicalStock; set => CurrentPhysicalStock = value; }
    public decimal AllocatedStock { get => ReservedStock; set => ReservedStock = value; }
    public decimal MinStock { get => MinimumStock; set => MinimumStock = value; }
    public decimal MaxStock { get => MaximumStock; set => MaximumStock = value; }
    public decimal AverageCostMxn { get => AverageUnitCost; set => AverageUnitCost = value; }
    public decimal LastCostMxn { get => LastPurchaseCost; set => LastPurchaseCost = value; }
    public string StorageBinLocation { get => BinLocation; set => BinLocation = value; }
    public DateTime? LastRestockedAtUtc { get; set; }
    public DateTime? LastMovementAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseInboundReceipt
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public long WarehouseStoreId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public long? PurchaseOrderId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public long? SupplierId { get; set; }
    public string SupplierRfc { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierInvoiceOrRemision { get; set; } = string.Empty;
    public DateTime ReceiptDateUtc { get; set; } = DateTime.UtcNow;
    public string ReceivedByEmployeeName { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal SubtotalAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public WarehouseInboundStatus Status { get; set; } = WarehouseInboundStatus.Pendiente;
    public string QualityInspectionNotes { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<WarehouseInboundItem> Items { get; set; } = new List<WarehouseInboundItem>();
}

public class WarehouseInboundItem
{
    public long Id { get; set; }
    public long WarehouseInboundReceiptId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal QuantityReceived { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string TargetShelfLocation { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}

public class WarehouseOutboundDispatch
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public long WarehouseStoreId { get; set; }
    public string DispatchFolio { get; set; } = string.Empty;
    public WarehouseDispatchType DispatchType { get; set; } = WarehouseDispatchType.MantenimientoOrdenTrabajo;
    public long? WorkOrderId { get; set; }
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public long? DestinationWarehouseStoreId { get; set; }
    public string TransferTrackingToken { get; set; } = string.Empty;
    public string RequestedByEmployeeName { get; set; } = string.Empty;
    public string DispatchedByEmployeeName { get; set; } = string.Empty;
    public DateTime DispatchDateUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalCostValue { get; set; }
    public WarehouseDispatchStatus Status { get; set; } = WarehouseDispatchStatus.Pendiente;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<WarehouseOutboundItem> Items { get; set; } = new List<WarehouseOutboundItem>();
}

public class WarehouseOutboundItem
{
    public long Id { get; set; }
    public long WarehouseOutboundDispatchId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal QuantityDispatched { get; set; }
    public decimal UnitCost { get; set; }
    public decimal UnitCostValuation { get => UnitCost; set => UnitCost = value; }
    public decimal TotalCost { get; set; }
    public decimal TotalCostValuation { get => TotalCost; set => TotalCost = value; }
    public decimal PreviousStock { get; set; }
    public decimal PostStock { get; set; }
    public string SourceShelfLocation { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}
