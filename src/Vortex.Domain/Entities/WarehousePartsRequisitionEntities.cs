using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class WarehouseLocation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty; 
    public string WarehouseName { get; set; } = string.Empty;
    public string WarehouseType { get; set; } = "CENTRAL"; 
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public bool IsWorkshop { get; set; }
    public bool IsConsignment { get; set; }
    public bool IsTransitTransfer { get; set; }
    public bool IsDieselDispenser { get; set; }
    public bool IsUreaDispenser { get; set; }
    public string Status { get; set; } = "ACTIVE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehousePartItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string PartNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = "GENERAL"; 
    public decimal CurrentStock { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal MaximumStock { get; set; }
    public decimal ReorderPoint { get; set; }
    public decimal AverageUnitCost { get; set; }
    public decimal LastPurchasePrice { get; set; }
    public string Currency { get; set; } = "MXN";
    public string BinLocation { get; set; } = string.Empty; 
    public string UnitOfMeasure { get; set; } = "PZA"; 
    public bool IsConsignment { get; set; }
    public int? ConsignmentVendorId { get; set; }
    public string? ConsignmentVendorName { get; set; }
    public bool RequiresSerialNumberTracking { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseRequisition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string RequisitionFolio { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public int? WorkOrderId { get; set; }
    public string? WorkOrderFolio { get; set; }
    public string? UnitEconomicNumber { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public string Priority { get; set; } = "NORMAL"; 
    public string RequisitionStatus { get; set; } = "PENDING_APPROVAL"; 
    public decimal TotalEstimatedCost { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizationDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseRequisitionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int RequisitionId { get; set; }
    public int PartItemId { get; set; }
    public string PartNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal RequestedQuantity { get; set; }
    public decimal DispatchedQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
    public string ItemStatus { get; set; } = "PENDING"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseStockMovement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string MovementType { get; set; } = "ENTRY_PURCHASE"; 
    public int PartItemId { get; set; }
    public string PartNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalAmount { get; set; }
    public string ReferenceFolio { get; set; } = string.Empty; 
    public string? SerialNumber { get; set; } 
    public string RecipientPerson { get; set; } = string.Empty;
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseMaterialRecovery : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string RecoveryFolio { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string OriginalPartNumber { get; set; } = string.Empty;
    public string RecoveredDescription { get; set; } = string.Empty;
    public int? OriginWorkOrderId { get; set; }
    public string? OriginUnitEconomicNumber { get; set; }
    public string RecoveryCondition { get; set; } = "REMANUFACTURABLE"; 
    public decimal AssignedValuationAmount { get; set; }
    public string Status { get; set; } = "REGISTERED"; 
    public string? InspectionTechnician { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseInterTransfer : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TransferFolio { get; set; } = string.Empty;
    public int SourceWarehouseId { get; set; }
    public string SourceWarehouseName { get; set; } = string.Empty;
    public int DestinationWarehouseId { get; set; }
    public string DestinationWarehouseName { get; set; } = string.Empty;
    public string TransferStatus { get; set; } = "REQUESTED"; 
    public string CarrierPersonOrUnit { get; set; } = string.Empty;
    public DateTime DepartureDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReceivedDateUtc { get; set; }
    public int TotalItemsCount { get; set; }
    public decimal TotalTransferCost { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseConsignmentReconciliation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ReconciliationFolio { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public int? VendorInvoiceId { get; set; }
    public string? VendorInvoiceFolio { get; set; }
    public DateTime PeriodStartDateUtc { get; set; }
    public DateTime PeriodEndDateUtc { get; set; }
    public decimal TotalPartsConsumed { get; set; }
    public decimal TotalAmountPayable { get; set; }
    public string ReconciliationStatus { get; set; } = "DRAFT"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
