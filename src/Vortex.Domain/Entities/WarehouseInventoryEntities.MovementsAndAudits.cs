using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public class PhysicalInventoryAudit
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public long WarehouseStoreId { get; set; }
    public string AuditFolio { get; set; } = string.Empty;
    public PhysicalAuditType AuditType { get; set; } = PhysicalAuditType.TotalAnual;
    public DateTime ScheduledDateUtc { get; set; } = DateTime.UtcNow;
    public string AuditorEmployeeName { get; set; } = string.Empty;
    public PhysicalAuditStatus Status { get; set; } = PhysicalAuditStatus.Programado;
    public DateTime? ExecutedDateUtc { get; set; }
    public int TotalSkusAudited { get; set; }
    public int TotalItemsAudited { get => TotalSkusAudited; set => TotalSkusAudited = value; }
    public int DiscrepantItemsCount { get; set; }
    public decimal TotalNetCostAdjustment { get; set; }
    public DateTime? ReconciledDateUtc { get; set; }
    public string ReconciledByUserName { get; set; } = string.Empty;
    public bool IsSupervisorApproved { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<PhysicalInventoryAuditItem> Items { get; set; } = new List<PhysicalInventoryAuditItem>();
}

public class PhysicalInventoryAuditItem
{
    public long Id { get; set; }
    public long PhysicalInventoryAuditId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Aisle { get; set; } = string.Empty;
    public string BinLocation { get; set; } = string.Empty;
    public decimal TheoreticalStock { get; set; }
    public decimal CountedPhysicalStock { get; set; }
    public decimal DifferenceQuantity { get; set; }
    public decimal DiscrepancyQuantity { get => DifferenceQuantity; set => DifferenceQuantity = value; }
    public decimal UnitCost { get; set; }
    public decimal VarianceCostAmount { get; set; }
    public decimal DiscrepancyCost { get => VarianceCostAmount; set => VarianceCostAmount = value; }
    public string AdjustmentStatus { get; set; } = "SinDiferencia";
    public string Notes { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}

public class InventoryKardexMovement
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public long WarehouseStoreId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public string MovementFolio { get; set; } = string.Empty;
    public KardexMovementType MovementType { get; set; }
    public decimal QuantityChange { get; set; }
    public decimal BalanceQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalTransactionValue { get; set; }
    public decimal TotalMovementCost { get => TotalTransactionValue; set => TotalTransactionValue = value; }
    public decimal BalanceTotalValue { get; set; }
    public string ReferenceDocument { get; set; } = string.Empty;
    public string ReferenceWorkOrderOrInvoice { get => ReferenceDocument; set => ReferenceDocument = value; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public string CreatedByUser { get => CreatedBy; set => CreatedBy = value; }
    public string Notes { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}

public class WarehouseMaster
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public WarehouseType WarehouseType { get; set; } = WarehouseType.Central;
    public string PhysicalAddress { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public bool AllowsNegativeStock { get; set; } = false;
    public bool RequiresDualSignOffForTransfers { get; set; } = true;
    public long? ManagerEmployeeId { get; set; }
    public string ManagerEmployeeName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseMovementDocument
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public WarehouseMovementDocumentType DocumentType { get; set; } = WarehouseMovementDocumentType.ExpressWorkshopIssue;
    public long SourceWarehouseId { get; set; }
    public string SourceWarehouseCode { get; set; } = string.Empty;
    public long? TargetWarehouseId { get; set; }
    public string TargetWarehouseCode { get; set; } = string.Empty;
    public long? WorkOrderId { get; set; }
    public long? VehicleUnitId { get; set; }
    public string VehicleEcoNumber { get; set; } = string.Empty;
    public long? SupplierId { get; set; }
    public string SupplierInvoiceNumber { get; set; } = string.Empty;
    public string SupplierInvoiceUuid { get; set; } = string.Empty;
    public long? RequesterEmployeeId { get; set; }
    public string RequesterEmployeeName { get; set; } = string.Empty;
    public long? DispatcherEmployeeId { get; set; }
    public string DispatcherEmployeeName { get; set; } = string.Empty;
    public long? ReceiverEmployeeId { get; set; }
    public string ReceiverEmployeeName { get; set; } = string.Empty;
    public DateTime DocumentDateUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalCostMxn { get; set; }
    public WarehouseMovementStatus Status { get; set; } = WarehouseMovementStatus.CompletedReceived;
    public string Notes { get; set; } = string.Empty;
    public string IntegrityHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<WarehouseMovementItem> Items { get; set; } = new List<WarehouseMovementItem>();
}

public class WarehouseMovementItem
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public long MovementDocumentId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public long ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPriceMxn { get; set; }
    public decimal LineTotalMxn { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public string StorageBin { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public bool IsDeleted { get; set; }
}

public class WarehouseCyclicAudit
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string AuditFolio { get; set; } = string.Empty;
    public long WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public WarehouseAbcClassificationFilter AbcClassificationFilter { get; set; } = WarehouseAbcClassificationFilter.All;
    public DateTime ScheduledDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExecutionDateUtc { get; set; }
    public long AuditorEmployeeId { get; set; }
    public string AuditorEmployeeName { get; set; } = string.Empty;
    public long? SupervisorEmployeeId { get; set; }
    public string SupervisorEmployeeName { get; set; } = string.Empty;
    public int TotalItemsAudited { get; set; }
    public int ItemsWithDiscrepancyCount { get; set; }
    public decimal NetDiscrepancyAmountMxn { get; set; }
    public WarehouseCyclicAuditStatus Status { get; set; } = WarehouseCyclicAuditStatus.DraftScheduled;
    public string SupervisorNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<WarehouseCyclicAuditLine> Lines { get; set; } = new List<WarehouseCyclicAuditLine>();
}

public class WarehouseCyclicAuditLine
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public long CyclicAuditId { get; set; }
    public string AuditFolio { get; set; } = string.Empty;
    public long ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal TheoreticalStock { get; set; }
    public decimal CountedPhysicalStock { get; set; }
    public decimal DiscrepancyQuantity { get; set; }
    public decimal UnitCostMxn { get; set; }
    public decimal DiscrepancyAmountMxn { get; set; }
    public string DiscrepancyReason { get; set; } = string.Empty;
    public string StorageBinLocation { get; set; } = string.Empty;
    public bool IsResolved { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
}

public class WarehouseAuditLog
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public long EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string AuditHash { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public string PerformedBy { get; set; } = "SYSTEM";
}
