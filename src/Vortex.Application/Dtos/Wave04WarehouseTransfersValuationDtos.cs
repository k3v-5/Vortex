using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record FulfillRequisitionItemWave04Row(
    int RequisitionItemId,
    decimal DispatchQuantity);

public record FulfillRequisitionWave04Request(
    int RequisitionId,
    IReadOnlyList<FulfillRequisitionItemWave04Row> Items);

public record FulfillRequisitionBrowserRowWave04Dto(
    int RequisitionId,
    string RequisitionFolio,
    int WarehouseId,
    string? WorkOrderFolio,
    string? UnitEconomicNumber,
    string RequestedBy,
    string Priority,
    string RequisitionStatus,
    decimal TotalEstimatedCost,
    int TotalItemsCount,
    int PendingItemsCount);

public record FulfillRequisitionResultWave04Dto(
    int RequisitionId,
    string RequisitionFolio,
    string NewStatus,
    int UpdatedItemsCount,
    string Message);

public record InterWarehouseTransferRowWave04Dto(
    int Id,
    string TransferFolio,
    int SourceWarehouseId,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    string ProductName,
    decimal SentQuantity,
    decimal ConfirmedQuantity,
    DateTime TransferDateUtc,
    string Status);

public record InterWarehouseTransferLineWave04(
    long StockItemId,
    decimal Quantity);

public record CreateInterWarehouseTransferWave04Request(
    int SourceWarehouseId,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    int? EmployeeId,
    IReadOnlyList<InterWarehouseTransferLineWave04> Lines);

public record InterWarehouseTransferResultWave04Dto(
    string TransferFolio,
    int CreatedLinesCount,
    decimal TotalQuantityTransferred,
    string Message);

public record InventoryValuationRowWave04Dto(
    long StockItemId,
    long WarehouseStoreId,
    string WarehouseName,
    string ProductCode,
    string Description,
    string ProductCategory,
    string UnitOfMeasure,
    decimal CurrentPhysicalStock,
    decimal ReservedStock,
    decimal AvailableStock,
    decimal AverageUnitCost,
    decimal TotalValue);

public record InventoryValuationResponseWave04Dto(
    int TotalItems,
    decimal TotalUnitsInStock,
    decimal TotalValuationAmount,
    IReadOnlyList<InventoryValuationRowWave04Dto> Items);
