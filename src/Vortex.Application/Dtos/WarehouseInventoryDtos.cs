using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record CreateWarehouseStoreDto(
    long CompanyId,
    string Code,
    string Name,
    WarehouseStoreType WarehouseType,
    string StreetAddress,
    string City,
    string State,
    string Telephone,
    long? ManagerEmployeeId,
    string ManagerName,
    decimal StorageCapacityM3,
    bool IsDefault,
    string AccountingAccountCode,
    string Notes
);

public record WarehouseStoreDto(
    long Id,
    long CompanyId,
    string Code,
    string Name,
    WarehouseStoreType WarehouseType,
    string StreetAddress,
    string City,
    string State,
    string Telephone,
    long? ManagerEmployeeId,
    string ManagerName,
    decimal StorageCapacityM3,
    bool IsDefault,
    string AccountingAccountCode,
    string Notes,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateWarehouseStockItemDto(
    long CompanyId,
    long WarehouseStoreId,
    string ProductCode,
    string Description,
    string ProductCategory,
    string UnitOfMeasure,
    decimal InitialStock,
    decimal MinimumStock,
    decimal MaximumStock,
    decimal ReorderPoint,
    string Aisle,
    string Rack,
    string Shelf,
    string BinLocation,
    decimal UnitCost
);

public record AddInboundItemDto(
    string ProductCode,
    string Description,
    string UnitOfMeasure,
    decimal QuantityReceived,
    decimal UnitCost,
    string? BatchNumber,
    string? SerialNumber,
    string? TargetShelfLocation
);

public record CreateWarehouseInboundReceiptDto(
    long CompanyId,
    long WarehouseStoreId,
    string ReceiptFolio,
    long? PurchaseOrderId,
    string? PurchaseOrderFolio,
    long? SupplierId,
    string SupplierRfc,
    string SupplierName,
    string? SupplierInvoiceOrRemision,
    string ReceivedByEmployeeName,
    string Currency,
    decimal ExchangeRate,
    string? Notes,
    List<AddInboundItemDto> Items
);

public record WarehouseInboundItemDto(
    long Id,
    long WarehouseInboundReceiptId,
    string ProductCode,
    string Description,
    string UnitOfMeasure,
    decimal QuantityReceived,
    decimal UnitCost,
    decimal TotalCost,
    string BatchNumber,
    string SerialNumber,
    string TargetShelfLocation
);

public record WarehouseInboundReceiptDto(
    long Id,
    long CompanyId,
    long WarehouseStoreId,
    string ReceiptFolio,
    string PurchaseOrderFolio,
    string SupplierName,
    DateTime ReceiptDateUtc,
    string ReceivedByEmployeeName,
    decimal TotalAmount,
    WarehouseInboundStatus Status,
    string Notes,
    List<WarehouseInboundItemDto> Items
);

public record AddOutboundItemDto(
    string ProductCode,
    decimal QuantityDispatched
)
{
    public decimal Quantity => QuantityDispatched;
}

public record CreateWarehouseOutboundDispatchDto(
    long CompanyId,
    long WarehouseStoreId,
    string DispatchFolio,
    WarehouseDispatchType DispatchType,
    long? WorkOrderId,
    string? VehicleEconomicNumber,
    long? DestinationWarehouseStoreId,
    string RequestedByEmployeeName,
    string DispatchedByEmployeeName,
    string? Notes,
    List<AddOutboundItemDto> Items
);

public record WarehouseOutboundItemDto(
    long Id,
    long WarehouseOutboundDispatchId,
    string ProductCode,
    string Description,
    string UnitOfMeasure,
    decimal QuantityDispatched,
    decimal UnitCost,
    decimal TotalCost
);

public record WarehouseOutboundDispatchDto(
    long Id,
    long CompanyId,
    long WarehouseStoreId,
    string DispatchFolio,
    WarehouseDispatchType DispatchType,
    long? WorkOrderId,
    string VehicleEconomicNumber,
    string RequestedByEmployeeName,
    string DispatchedByEmployeeName,
    DateTime DispatchDateUtc,
    decimal TotalCostValue,
    WarehouseDispatchStatus Status,
    string Notes,
    List<WarehouseOutboundItemDto> Items
);

public record CreatePhysicalInventoryAuditDto(
    long CompanyId,
    long WarehouseStoreId,
    string AuditFolio,
    PhysicalAuditType AuditType,
    DateTime ScheduledDateUtc,
    string AuditorEmployeeName,
    string? Notes
);

public record RecordAuditCountItemDto(
    string ProductCode,
    decimal CountedPhysicalStock
);

public record ReconcilePhysicalAuditDto(
    long PhysicalInventoryAuditId,
    bool IsAuthorizedBySupervisor,
    string AuthorizedByUser,
    List<RecordAuditCountItemDto> CountedItems
);

public record PhysicalInventoryAuditItemDto(
    long Id,
    long PhysicalInventoryAuditId,
    string ProductCode,
    string Description,
    decimal TheoreticalStock,
    decimal CountedPhysicalStock,
    decimal DiscrepancyQuantity,
    decimal UnitCost,
    decimal DiscrepancyCost
);

public record PhysicalInventoryAuditDto(
    long Id,
    long CompanyId,
    long WarehouseStoreId,
    string AuditFolio,
    PhysicalAuditType AuditType,
    DateTime ScheduledDateUtc,
    string AuditorEmployeeName,
    PhysicalAuditStatus Status,
    int TotalSkusAudited,
    int DiscrepantItemsCount,
    decimal TotalNetCostAdjustment,
    string Notes,
    List<PhysicalInventoryAuditItemDto> Items
);

public record InventoryKardexMovementDto(
    long Id,
    long CompanyId,
    long WarehouseStoreId,
    string ProductCode,
    DateTime MovementDateUtc,
    string MovementFolio,
    KardexMovementType MovementType,
    decimal QuantityChange,
    decimal BalanceQuantity,
    decimal UnitCost,
    decimal TotalMovementCost,
    decimal BalanceTotalValue,
    string Notes
);

public record WarehouseDashboardSummaryDto(
    int TotalWarehousesCount,
    int TotalSkusTracked,
    decimal TotalInventoryValuation,
    int TotalActiveStockAlerts,
    int TotalPendingInboundReceipts = 0,
    int TotalDispatchesMonth = 0,
    decimal TotalMxFuelOilInventoryValuation = 0m
);
