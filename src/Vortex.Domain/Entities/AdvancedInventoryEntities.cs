using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AdvancedInventoryPhysicalAudit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AuditFolio { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string AuditType { get; set; } = "TOTAL_WALL_TO_WALL"; 
    public string Status { get; set; } = "DRAFT"; 
    public DateTime FreezeDateUtc { get; set; } = DateTime.UtcNow;
    public int TotalItemsCounted { get; set; }
    public decimal TotalTheoreticalCost { get; set; }
    public decimal TotalPhysicalCost { get; set; }
    public decimal TotalCostVariance { get; set; }
    public string? ApprovalSignatureToken { get; set; }
    public string? LeadAuditorName { get; set; }
    public string Remarks { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AdvancedInventoryPhysicalDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PhysicalInventoryAuditId { get; set; }
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string LocationAisleShelf { get; set; } = string.Empty;
    public decimal TheoreticalQuantity { get; set; }
    public decimal PhysicalCountQuantity { get; set; }
    public decimal VarianceQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal VarianceAmount { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public int? AuditorEmployeeId { get; set; }
    public string AuditorEmployeeName { get; set; } = string.Empty;
    public string ItemStatus { get; set; } = "PENDING"; 
    public string DiscrepancyReason { get; set; } = string.Empty;
    public int TagNumber { get; set; }
    public int CountNumber { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseStockTransfer : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TransferFolio { get; set; } = string.Empty;
    public int OriginWarehouseId { get; set; }
    public string OriginWarehouseName { get; set; } = string.Empty;
    public int DestinationWarehouseId { get; set; }
    public string DestinationWarehouseName { get; set; } = string.Empty;
    public string ShippingTrackingNumber { get; set; } = string.Empty;
    public string CarrierName { get; set; } = string.Empty;
    public string SecuritySealNumber { get; set; } = string.Empty;
    public string TransferStatus { get; set; } = "PENDING"; 
    public DateTime? ShippedAtUtc { get; set; }
    public DateTime? ReceivedAtUtc { get; set; }
    public string SentByUserName { get; set; } = string.Empty;
    public string? ReceivedByUserName { get; set; }
    public decimal TotalItemsCount { get; set; }
    public decimal TotalEstimatedCost { get; set; }
    public string TransferReasonNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseStockTransferItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WarehouseStockTransferId { get; set; }
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityShipped { get; set; }
    public decimal QuantityReceived { get; set; }
    public decimal VarianceShrinkage { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal UnitCost { get; set; }
    public string ItemStatus { get; set; } = "SHIPPED"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UreaTransferDispersion : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DispersionFolio { get; set; } = string.Empty;
    public int OriginWarehouseId { get; set; }
    public string OriginWarehouseName { get; set; } = string.Empty;
    public int DestinationWarehouseId { get; set; }
    public string DestinationWarehouseName { get; set; } = string.Empty;
    public decimal LitersDispatched { get; set; }
    public decimal LiquidDensityGramsCm3 { get; set; } = 1.09m; 
    public string ManufacturerBatchNumber { get; set; } = string.Empty;
    public string TankIdentifier { get; set; } = string.Empty;
    public string TargetVehicleEconomicNumber { get; set; } = string.Empty;
    public decimal? VehicleOdometerReading { get; set; }
    public decimal UnitPricePerLiter { get; set; }
    public decimal TotalCostAmount { get; set; }
    public string Status { get; set; } = "DISPATCHED"; 
    public string OperatorOrReceiverName { get; set; } = string.Empty;
    public string DispenserPumpReading { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InventoryValuationBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string ValuationMethod { get; set; } = "AVERAGE_COST"; 
    public int TotalProductsValuated { get; set; }
    public decimal TotalInventoryCostValue { get; set; }
    public int CriticalItemsBelowMinimum { get; set; }
    public int OverstockedItemsAboveMaximum { get; set; }
    public DateTime ValuationDateUtc { get; set; } = DateTime.UtcNow;
    public string ValuationStatus { get; set; } = "CERTIFIED"; 
    public string PerformedByUserName { get; set; } = "SYSTEM";
    public string AuditorNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseProductKit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string KitCode { get; set; } = string.Empty;
    public string KitName { get; set; } = string.Empty;
    public string MaintenanceCategory { get; set; } = "PREVENTIVE_A"; 
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedTotalCost { get; set; }
    public bool IsActive { get; set; } = true;
    public string CompatibleVehicleModels { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseKitComponent : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WarehouseProductKitId { get; set; }
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal RequiredQuantity { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal UnitCost { get; set; }
    public bool IsMandatory { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseAdjustmentReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AdjustmentFolio { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string AdjustmentType { get; set; } = "PHYSICAL_COUNT_ADJUSTMENT"; 
    public string Reason { get; set; } = string.Empty;
    public int? VendorId { get; set; }
    public string? VendorName { get; set; }
    public string? InvoiceReferenceUuid { get; set; }
    public decimal TotalAmount { get; set; }
    public string AccountingVoucherNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseEvidenceDocument : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EntityType { get; set; } = "WAREHOUSE_ENTRY"; 
    public int EntityId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string MimeType { get; set; } = "application/pdf";
    public long FileSizeBytes { get; set; }
    public string DocumentHashSha256 { get; set; } = string.Empty;
    public string StorageRelativePath { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UploadedByUserName { get; set; } = "SYSTEM";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
