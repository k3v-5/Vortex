using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.WarehousePartsRequisition.Dtos;

public record WarehouseLocationDto(
    int Id,
    int CompanyId,
    string WarehouseCode,
    string WarehouseName,
    string WarehouseType,
    string Address,
    string City,
    string State,
    bool IsWorkshop,
    bool IsConsignment,
    bool IsTransitTransfer,
    bool IsDieselDispenser,
    bool IsUreaDispenser,
    string Status
);

public record WarehousePartItemDto(
    int Id,
    int CompanyId,
    int WarehouseId,
    string WarehouseCode,
    string PartNumber,
    string Description,
    string Category,
    decimal CurrentStock,
    decimal MinimumStock,
    decimal MaximumStock,
    decimal ReorderPoint,
    decimal AverageUnitCost,
    decimal LastPurchasePrice,
    string Currency,
    string BinLocation,
    string UnitOfMeasure,
    bool IsConsignment,
    int? ConsignmentVendorId,
    string? ConsignmentVendorName,
    bool RequiresSerialNumberTracking,
    bool IsBelowMinimumAlert
);

public record WarehouseRequisitionDto(
    int Id,
    int CompanyId,
    string RequisitionFolio,
    int WarehouseId,
    int? WorkOrderId,
    string? WorkOrderFolio,
    string? UnitEconomicNumber,
    string RequestedBy,
    string Priority,
    string RequisitionStatus,
    decimal TotalEstimatedCost,
    string Notes,
    string? AuthorizedBy,
    DateTime? AuthorizationDateUtc,
    DateTime CreatedAtUtc,
    List<WarehouseRequisitionItemDto> Items
);

public record WarehouseRequisitionItemDto(
    int Id,
    int RequisitionId,
    int PartItemId,
    string PartNumber,
    string Description,
    decimal RequestedQuantity,
    decimal DispatchedQuantity,
    decimal UnitCost,
    decimal LineTotal,
    string ItemStatus
);

public record WarehouseStockMovementDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    int WarehouseId,
    string MovementType,
    int PartItemId,
    string PartNumber,
    string Description,
    decimal Quantity,
    decimal UnitCost,
    decimal TotalAmount,
    string ReferenceFolio,
    string? SerialNumber,
    string RecipientPerson,
    DateTime MovementDateUtc,
    string Notes
);

public record WarehouseMaterialRecoveryDto(
    int Id,
    int CompanyId,
    string RecoveryFolio,
    int WarehouseId,
    string OriginalPartNumber,
    string RecoveredDescription,
    int? OriginWorkOrderId,
    string? OriginUnitEconomicNumber,
    string RecoveryCondition,
    decimal AssignedValuationAmount,
    string Status,
    string? InspectionTechnician,
    string Notes
);

public record WarehouseInterTransferDto(
    int Id,
    int CompanyId,
    string TransferFolio,
    int SourceWarehouseId,
    string SourceWarehouseName,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    string TransferStatus,
    string CarrierPersonOrUnit,
    DateTime DepartureDateUtc,
    DateTime? ReceivedDateUtc,
    int TotalItemsCount,
    decimal TotalTransferCost,
    string Notes
);

public record WarehouseConsignmentReconciliationDto(
    int Id,
    int CompanyId,
    string ReconciliationFolio,
    int WarehouseId,
    int VendorId,
    string VendorName,
    int? VendorInvoiceId,
    string? VendorInvoiceFolio,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    decimal TotalPartsConsumed,
    decimal TotalAmountPayable,
    string ReconciliationStatus,
    string Notes
);

public record WarehousePartsKpiSummaryDto(
    decimal TotalInventoryValuation,
    int ActiveWarehousesCount,
    int ItemsBelowMinimumCount,
    int PendingRequisitionsCount,
    int InTransitTransfersCount,
    int RecoveredPartsCount
);

public record CreateWarehouseLocationRequest(
    string WarehouseCode,
    string WarehouseName,
    string WarehouseType,
    string Address,
    string City,
    string State,
    bool IsWorkshop,
    bool IsConsignment,
    bool IsTransitTransfer,
    bool IsDieselDispenser,
    bool IsUreaDispenser
);

public record CreatePartItemRequest(
    int WarehouseId,
    string WarehouseCode,
    string PartNumber,
    string Description,
    string Category,
    decimal CurrentStock,
    decimal MinimumStock,
    decimal MaximumStock,
    decimal ReorderPoint,
    decimal AverageUnitCost,
    decimal LastPurchasePrice,
    string Currency,
    string BinLocation,
    string UnitOfMeasure,
    bool IsConsignment,
    int? ConsignmentVendorId,
    string? ConsignmentVendorName,
    bool RequiresSerialNumberTracking
);

public record CreateWarehouseRequisitionRequest(
    int WarehouseId,
    int? WorkOrderId,
    string? WorkOrderFolio,
    string? UnitEconomicNumber,
    string RequestedBy,
    string Priority,
    string Notes,
    List<CreateWarehouseRequisitionItemRequest> Items
);

public record CreateWarehouseRequisitionItemRequest(
    int PartItemId,
    string PartNumber,
    string Description,
    decimal RequestedQuantity,
    decimal UnitCost
);

public record RegisterStockMovementRequest(
    int WarehouseId,
    string MovementType,
    int PartItemId,
    string PartNumber,
    string Description,
    decimal Quantity,
    decimal UnitCost,
    string ReferenceFolio,
    string? SerialNumber,
    string RecipientPerson,
    string Notes
);

public record RegisterMaterialRecoveryRequest(
    int WarehouseId,
    string OriginalPartNumber,
    string RecoveredDescription,
    int? OriginWorkOrderId,
    string? OriginUnitEconomicNumber,
    string RecoveryCondition,
    decimal AssignedValuationAmount,
    string? InspectionTechnician,
    string Notes
);

public record CreateInterTransferRequest(
    int SourceWarehouseId,
    string SourceWarehouseName,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    string CarrierPersonOrUnit,
    int TotalItemsCount,
    decimal TotalTransferCost,
    string Notes
);

public record CreateConsignmentReconciliationRequest(
    int WarehouseId,
    int VendorId,
    string VendorName,
    int? VendorInvoiceId,
    string? VendorInvoiceFolio,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    decimal TotalPartsConsumed,
    decimal TotalAmountPayable,
    string Notes
);
