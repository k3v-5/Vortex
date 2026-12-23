using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.WorkshopAndWarehouse.DTOs;

public record WorkshopWorkOrderDto(
    int Id,
    int CompanyId,
    string WorkOrderNumber,
    string UnitCode,
    string? TrailerCode,
    string WorkOrderType,
    string Priority,
    string Status,
    int OdometerReading,
    DateTime EntryDateUtc,
    DateTime? EstimatedCompletionUtc,
    DateTime? CompletedDateUtc,
    decimal TotalLaborCost,
    decimal TotalPartsCost,
    decimal TotalCost,
    string DiagnosticNotes,
    string? ResolutionNotes,
    string CreatedByMechanic,
    string? SupervisorSignatureHash,
    bool IsDeleted,
    DateTime CreatedAtUtc
);

public record CreateWorkshopWorkOrderPayload(
    string UnitCode,
    string? TrailerCode,
    string WorkOrderType,
    string Priority,
    int OdometerReading,
    DateTime? EstimatedCompletionUtc,
    string DiagnosticNotes,
    string CreatedByMechanic
);

public record WorkOrderPartRequisitionDto(
    int Id,
    int CompanyId,
    int WorkOrderId,
    int ProductPartId,
    string ProductCode,
    string PartDescription,
    decimal QuantityRequested,
    decimal QuantityDispatched,
    decimal UnitCost,
    decimal TotalCost,
    string Status,
    string WarehouseLocationCode,
    string? BatchNumber,
    DateTime RequisitionDateUtc,
    string DispatchedBy
);

public record CreatePartRequisitionPayload(
    int WorkOrderId,
    int ProductPartId,
    string ProductCode,
    string PartDescription,
    decimal QuantityRequested,
    decimal UnitCost,
    string WarehouseLocationCode
);

public record MechanicLaborActionDto(
    int Id,
    int CompanyId,
    int WorkOrderId,
    int MechanicEmployeeId,
    string MechanicName,
    string ActionDescription,
    string Category,
    decimal HoursSpent,
    decimal HourlyRate,
    decimal TotalLaborAmount,
    DateTime ActionDateUtc,
    bool IsApprovedBySupervisor
);

public record CreateMechanicLaborActionPayload(
    int WorkOrderId,
    int MechanicEmployeeId,
    string MechanicName,
    string ActionDescription,
    string Category,
    decimal HoursSpent,
    decimal? HourlyRate
);

public record WarehouseStorageLocationDto(
    int Id,
    int CompanyId,
    string WarehouseCode,
    string WarehouseName,
    string Aisle,
    string Rack,
    string Shelf,
    string Bin,
    decimal CapacityVolumeM3,
    bool IsHazardousMaterialStorage,
    bool IsActive,
    string ResponsiblePerson
);

public record CreateWarehouseStorageLocationPayload(
    string WarehouseCode,
    string WarehouseName,
    string Aisle,
    string Rack,
    string Shelf,
    string Bin,
    decimal CapacityVolumeM3,
    bool IsHazardousMaterialStorage,
    string ResponsiblePerson
);

public record CatalogPartProductItemDto(
    int Id,
    int CompanyId,
    string PartCode,
    string PartName,
    string BrandName,
    string SatProductServiceCode,
    string SatUnitCode,
    string BarcodeSku,
    decimal CurrentStock,
    decimal MinimumStock,
    decimal ReorderPoint,
    decimal UnitCost,
    decimal SalePrice,
    bool IsKit,
    bool IsActive
);

public record CreateCatalogPartProductPayload(
    string PartCode,
    string PartName,
    string BrandName,
    string SatProductServiceCode,
    string SatUnitCode,
    string BarcodeSku,
    decimal CurrentStock,
    decimal MinimumStock,
    decimal ReorderPoint,
    decimal UnitCost,
    decimal SalePrice,
    bool IsKit
);

public record PreconfiguredMaintenanceKitDto(
    int Id,
    int CompanyId,
    string KitCode,
    string KitName,
    string MaintenanceServiceType,
    decimal EstimatedLaborHours,
    decimal StandardKitCost,
    string IncludedItemsSummary,
    bool IsActive
);

public record CreateMaintenanceKitPayload(
    string KitCode,
    string KitName,
    string MaintenanceServiceType,
    decimal EstimatedLaborHours,
    decimal StandardKitCost,
    string IncludedItemsSummary
);

public record WorkshopAndWarehouseKpisDto(
    int ActiveWorkOrdersCount,
    decimal TotalMaintenanceCostMonth,
    int LowStockCriticalAlertsCount,
    decimal TotalMechanicLaborHoursMonth,
    int AvailableKitsCount
);

public record CompleteWorkOrderRequest(string ResolutionNotes);
public record DispatchPartRequest(decimal QuantityToDispatch, string DispatchedBy);
