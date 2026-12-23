using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class WorkshopWorkOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public string UnitCode { get; set; } = string.Empty;
    public string? TrailerCode { get; set; }
    public string WorkOrderType { get; set; } = "Preventivo"; 
    public string Priority { get; set; } = "Media"; 
    public string Status { get; set; } = "Abierta"; 
    public int OdometerReading { get; set; }
    public DateTime EntryDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EstimatedCompletionUtc { get; set; }
    public DateTime? CompletedDateUtc { get; set; }
    public decimal TotalLaborCost { get; set; }
    public decimal TotalPartsCost { get; set; }
    public decimal TotalCost { get; set; }
    public string DiagnosticNotes { get; set; } = string.Empty;
    public string? ResolutionNotes { get; set; }
    public string CreatedByMechanic { get; set; } = "OperarioTaller";
    public string? SupervisorSignatureHash { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkOrderPartRequisition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkOrderId { get; set; }
    public int ProductPartId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string PartDescription { get; set; } = string.Empty;
    public decimal QuantityRequested { get; set; }
    public decimal QuantityDispatched { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public string Status { get; set; } = "Pendiente"; 
    public string WarehouseLocationCode { get; set; } = "BOD-CENTRAL";
    public string? BatchNumber { get; set; }
    public DateTime RequisitionDateUtc { get; set; } = DateTime.UtcNow;
    public string DispatchedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MechanicLaborAction : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkOrderId { get; set; }
    public int MechanicEmployeeId { get; set; }
    public string MechanicName { get; set; } = string.Empty;
    public string ActionDescription { get; set; } = string.Empty;
    public string Category { get; set; } = "Mecanica"; 
    public decimal HoursSpent { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal TotalLaborAmount { get; set; }
    public DateTime ActionDateUtc { get; set; } = DateTime.UtcNow;
    public bool IsApprovedBySupervisor { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarehouseStorageLocation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string Aisle { get; set; } = "A-01";
    public string Rack { get; set; } = "R-01";
    public string Shelf { get; set; } = "N-01";
    public string Bin { get; set; } = "G-01";
    public decimal CapacityVolumeM3 { get; set; } = 5.0m;
    public bool IsHazardousMaterialStorage { get; set; }
    public bool IsActive { get; set; } = true;
    public string ResponsiblePerson { get; set; } = "JefeAlmacen";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CatalogPartProductItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PartCode { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string BrandName { get; set; } = "Generico";
    public string SatProductServiceCode { get; set; } = "25171700"; 
    public string SatUnitCode { get; set; } = "H87"; 
    public string BarcodeSku { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal MinimumStock { get; set; } = 5.0m;
    public decimal ReorderPoint { get; set; } = 10.0m;
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsKit { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreconfiguredMaintenanceKit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string KitCode { get; set; } = string.Empty;
    public string KitName { get; set; } = string.Empty;
    public string MaintenanceServiceType { get; set; } = "AfinacionMayor"; 
    public decimal EstimatedLaborHours { get; set; } = 4.0m;
    public decimal StandardKitCost { get; set; }
    public string IncludedItemsSummary { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
