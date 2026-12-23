using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.AdvancedInventory.Dtos;

public record AdvancedInventoryDashboardKpis(
    int TotalPhysicalAuditsCount,
    int AuditsPendingReconciliationCount,
    int ActiveTransfersInTransitCount,
    decimal TotalInventoryValuationMxn,
    int CriticalItemsBelowMinimumCount,
    decimal MonthlyUreaDispersedLiters
);

public record PhysicalInventoryAuditDto(
    int Id,
    int CompanyId,
    string AuditFolio,
    int WarehouseId,
    string WarehouseName,
    string AuditType,
    string Status,
    DateTime FreezeDateUtc,
    int TotalItemsCounted,
    decimal TotalTheoreticalCost,
    decimal TotalPhysicalCost,
    decimal TotalCostVariance,
    string? ApprovalSignatureToken,
    string? LeadAuditorName,
    string Remarks,
    DateTime CreatedAtUtc
);

public record CreatePhysicalInventoryAuditRequest(
    int WarehouseId,
    string WarehouseName,
    string AuditType, 
    string? LeadAuditorName,
    string? Remarks
);

public record ReconcileAuditRequest(
    int AuditId,
    string? AuditorNotes
);

public record ApplyAuditAdjustmentRequest(
    int AuditId,
    string ApprovedByUserName,
    string? ApprovalSignatureToken
);

public record PhysicalInventoryDetailDto(
    int Id,
    int CompanyId,
    int PhysicalInventoryAuditId,
    int ProductId,
    string ProductCode,
    string ProductName,
    string LocationAisleShelf,
    decimal TheoreticalQuantity,
    decimal PhysicalCountQuantity,
    decimal VarianceQuantity,
    decimal UnitCost,
    decimal VarianceAmount,
    string UnitOfMeasure,
    int? AuditorEmployeeId,
    string AuditorEmployeeName,
    string ItemStatus,
    string DiscrepancyReason
);

public record RecordPhysicalCountItemRequest(
    int AuditId,
    int ProductId,
    string ProductCode,
    string ProductName,
    string LocationAisleShelf,
    decimal TheoreticalQuantity,
    decimal PhysicalCountQuantity,
    decimal UnitCost,
    string UnitOfMeasure,
    int? AuditorEmployeeId,
    string? AuditorEmployeeName,
    string? DiscrepancyReason
);

public record WarehouseStockTransferDto(
    int Id,
    int CompanyId,
    string TransferFolio,
    int OriginWarehouseId,
    string OriginWarehouseName,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    string ShippingTrackingNumber,
    string CarrierName,
    string SecuritySealNumber,
    string TransferStatus,
    DateTime? ShippedAtUtc,
    DateTime? ReceivedAtUtc,
    string SentByUserName,
    string? ReceivedByUserName,
    decimal TotalItemsCount,
    decimal TotalEstimatedCost,
    string TransferReasonNotes,
    DateTime CreatedAtUtc,
    List<WarehouseStockTransferItemDto> Items
);

public record WarehouseStockTransferItemDto(
    int Id,
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal QuantityShipped,
    decimal QuantityReceived,
    decimal VarianceShrinkage,
    string UnitOfMeasure,
    decimal UnitCost,
    string ItemStatus
);

public record CreateStockTransferItemRequest(
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal QuantityShipped,
    string UnitOfMeasure,
    decimal UnitCost
);

public record CreateStockTransferRequest(
    int OriginWarehouseId,
    string OriginWarehouseName,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    string CarrierName,
    string? ShippingTrackingNumber,
    string? SecuritySealNumber,
    string SentByUserName,
    string? TransferReasonNotes,
    List<CreateStockTransferItemRequest> Items
);

public record ReceiveStockTransferItemRequest(
    int ProductId,
    decimal QuantityReceived,
    string? ItemNotes
);

public record ReceiveStockTransferRequest(
    int TransferId,
    string ReceivedByUserName,
    string? SecuritySealVerificationStatus,
    List<ReceiveStockTransferItemRequest> ReceivedItems
);

public record UreaTransferDispersionDto(
    int Id,
    int CompanyId,
    string DispersionFolio,
    int OriginWarehouseId,
    string OriginWarehouseName,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    decimal LitersDispatched,
    decimal LiquidDensityGramsCm3,
    string ManufacturerBatchNumber,
    string TankIdentifier,
    string TargetVehicleEconomicNumber,
    decimal? VehicleOdometerReading,
    decimal UnitPricePerLiter,
    decimal TotalCostAmount,
    string Status,
    string OperatorOrReceiverName,
    string DispenserPumpReading,
    DateTime CreatedAtUtc
);

public record DispatchUreaRequest(
    int OriginWarehouseId,
    string OriginWarehouseName,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    decimal LitersDispatched,
    decimal LiquidDensityGramsCm3,
    string ManufacturerBatchNumber,
    string TankIdentifier,
    string TargetVehicleEconomicNumber,
    decimal? VehicleOdometerReading,
    decimal UnitPricePerLiter,
    string OperatorOrReceiverName,
    string DispenserPumpReading
);

public record InventoryValuationBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    int WarehouseId,
    string WarehouseName,
    string ValuationMethod,
    int TotalProductsValuated,
    decimal TotalInventoryCostValue,
    int CriticalItemsBelowMinimum,
    int OverstockedItemsAboveMaximum,
    DateTime ValuationDateUtc,
    string ValuationStatus,
    string PerformedByUserName,
    string AuditorNotes,
    List<InventoryValuationItemDto> ValuationItems
);

public record InventoryValuationItemDto(
    int ProductId,
    string ProductCode,
    string ProductName,
    string Category,
    decimal CurrentStockQuantity,
    decimal UnitAverageCost,
    decimal TotalValuationAmount,
    decimal MinimumStockAlert,
    decimal MaximumStockLimit,
    bool IsBelowMinimum,
    bool IsOverMaximum
);

public record RunInventoryValuationRequest(
    int WarehouseId,
    string WarehouseName,
    string? ValuationMethod, 
    string PerformedByUserName,
    string? AuditorNotes
);

public record WarehouseProductKitDto(
    int Id,
    int CompanyId,
    string KitCode,
    string KitName,
    string MaintenanceCategory,
    string Description,
    decimal EstimatedTotalCost,
    bool IsActive,
    string CompatibleVehicleModels,
    DateTime CreatedAtUtc,
    List<WarehouseKitComponentDto> Components
);

public record WarehouseKitComponentDto(
    int Id,
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal RequiredQuantity,
    string UnitOfMeasure,
    decimal UnitCost,
    bool IsMandatory
);

public record CreateKitComponentRequest(
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal RequiredQuantity,
    string UnitOfMeasure,
    decimal UnitCost,
    bool IsMandatory
);

public record CreateProductKitRequest(
    string KitCode,
    string KitName,
    string MaintenanceCategory,
    string Description,
    string? CompatibleVehicleModels,
    List<CreateKitComponentRequest> Components
);

public record WarehouseAdjustmentReceiptDto(
    int Id,
    int CompanyId,
    string AdjustmentFolio,
    int WarehouseId,
    string WarehouseName,
    string AdjustmentType,
    string Reason,
    int? VendorId,
    string? VendorName,
    string? InvoiceReferenceUuid,
    decimal TotalAmount,
    string AccountingVoucherNumber,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime CreatedAtUtc
);

public record CreateAdjustmentReceiptRequest(
    int WarehouseId,
    string WarehouseName,
    string AdjustmentType, 
    string Reason,
    int? VendorId,
    string? VendorName,
    string? InvoiceReferenceUuid,
    decimal TotalAmount,
    string? AccountingVoucherNumber
);

public record WarehouseEvidenceDocumentDto(
    int Id,
    int CompanyId,
    string EntityType,
    int EntityId,
    string FileName,
    string MimeType,
    long FileSizeBytes,
    string DocumentHashSha256,
    string StorageRelativePath,
    string Description,
    string UploadedByUserName,
    DateTime CreatedAtUtc
);

public record AttachEvidenceDocumentRequest(
    string EntityType, 
    int EntityId,
    string FileName,
    string MimeType,
    long FileSizeBytes,
    string? Description,
    string UploadedByUserName,
    string FileContentBase64
);

public record StockReorderSimulationRequest(
    decimal CurrentStock,
    decimal MinimumStock,
    decimal MaximumStock,
    decimal AverageDailyConsumption,
    int SupplierLeadTimeDays
);

public record StockReorderSimulationResult(
    decimal SuggestedReorderQuantity,
    int EstimatedDaysUntilStockout,
    bool ReorderRecommended,
    string UrgencyLevel, 
    string PolicyEvaluationDetails
);
