using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Procurement.DTOs;

public record SupplierPriceListDto(
    int Id,
    int CompanyId,
    string ListCode,
    int SupplierId,
    string SupplierName,
    string SupplierRfc,
    DateTime StartDate,
    DateTime EndDate,
    string Currency,
    decimal DefaultDiscountPercent,
    string Status,
    string? Notes,
    int TotalItemsCount
);

public record CreateOrUpdateSupplierPriceListRequest(
    int? Id,
    string ListCode,
    int SupplierId,
    string SupplierName,
    string SupplierRfc,
    DateTime StartDate,
    DateTime EndDate,
    string Currency,
    decimal DefaultDiscountPercent,
    string Status,
    string? Notes
);

public record SupplierPriceListItemDto(
    int Id,
    int CompanyId,
    int PriceListId,
    int SupplyItemId,
    string SupplyItemCode,
    string SupplyItemName,
    string? ManufacturerPartNumber,
    decimal BaseListPrice,
    decimal DiscountPercent,
    decimal AgreedNetPrice,
    string Status
);

public record CreateOrUpdatePriceListItemRequest(
    int? Id,
    int PriceListId,
    int SupplyItemId,
    string SupplyItemCode,
    string SupplyItemName,
    string? ManufacturerPartNumber,
    decimal BaseListPrice,
    decimal DiscountPercent,
    string Status
);

public record OperationalSupplyItemDto(
    int Id,
    int CompanyId,
    string ItemCode,
    string Name,
    string Category,
    string UnitOfMeasure,
    decimal AverageCost,
    decimal LastPurchasePrice,
    decimal MinStock,
    decimal MaxStock,
    decimal CurrentStock,
    bool HasWarrantyCoverage,
    int WarrantyDays,
    string Status
);

public record CreateOrUpdateSupplyItemRequest(
    int? Id,
    string ItemCode,
    string Name,
    string Category,
    string UnitOfMeasure,
    decimal AverageCost,
    decimal LastPurchasePrice,
    decimal MinStock,
    decimal MaxStock,
    decimal CurrentStock,
    bool HasWarrantyCoverage,
    int WarrantyDays,
    string Status
);

public record SupplyRequisitionDto(
    int Id,
    int CompanyId,
    string RequisitionFolio,
    int RequestedByWorkerId,
    string RequestedByWorkerName,
    string Department,
    string Priority,
    int? TargetUnitId,
    string? TargetUnitEconomicNumber,
    DateTime RequestDate,
    DateTime RequiredDate,
    decimal EstimatedTotalCost,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedDate,
    string? Justification,
    int ItemsCount
);

public record CreateSupplyRequisitionRequest(
    string RequisitionFolio,
    int RequestedByWorkerId,
    string RequestedByWorkerName,
    string Department,
    string Priority,
    int? TargetUnitId,
    string? TargetUnitEconomicNumber,
    DateTime RequiredDate,
    string? Justification,
    List<CreateRequisitionItemDto>? Items
);

public record CreateRequisitionItemDto(
    int SupplyItemId,
    string SupplyItemCode,
    string SupplyItemName,
    decimal QuantityRequested,
    decimal EstimatedUnitPrice,
    string? Notes
);

public record AuthorizeRequisitionRequest(
    int RequisitionId,
    bool Approve,
    string AuthorizedBy,
    string? Justification
);

public record SupplyRequisitionItemDto(
    int Id,
    int CompanyId,
    int RequisitionId,
    int SupplyItemId,
    string SupplyItemCode,
    string SupplyItemName,
    decimal QuantityRequested,
    decimal QuantityDispensed,
    decimal EstimatedUnitPrice,
    string Status,
    string? Notes
);

public record DispenseRequisitionItemRequest(
    int ItemId,
    decimal QuantityToDispense,
    string? Notes
);

public record DirectWarehouseReceiptDto(
    int Id,
    int CompanyId,
    string ReceiptFolio,
    int SupplierId,
    string SupplierName,
    int WarehouseId,
    string WarehouseName,
    DateTime ReceiptDate,
    string ReferenceDocumentNumber,
    decimal TotalAmount,
    string ReasonForDirectEntry,
    int? VehicleUnitId,
    string? VehicleEconomicNumber,
    string ReceivedByWorkerName,
    string Status,
    string? Notes
);

public record CreateDirectWarehouseReceiptRequest(
    string ReceiptFolio,
    int SupplierId,
    string SupplierName,
    int WarehouseId,
    string WarehouseName,
    string ReferenceDocumentNumber,
    decimal TotalAmount,
    string ReasonForDirectEntry,
    int? VehicleUnitId,
    string? VehicleEconomicNumber,
    string ReceivedByWorkerName,
    string? Notes
);

public record SupplierInvoiceMatchRecordDto(
    int Id,
    int CompanyId,
    string FiscalUuid,
    string InvoiceSeriesFolio,
    int SupplierId,
    string SupplierRfc,
    string SupplierName,
    int? PurchaseOrderId,
    string? PurchaseOrderFolio,
    DateTime EmissionDate,
    decimal Subtotal,
    decimal TaxAmount,
    decimal Total,
    string Currency,
    string TreasuryPaymentStatus,
    DateTime? ScheduledPaymentDate,
    string? ProofAttachmentFileName,
    string Status
);

public record MatchSupplierInvoiceRequest(
    string FiscalUuid,
    string InvoiceSeriesFolio,
    int SupplierId,
    string SupplierRfc,
    string SupplierName,
    int? PurchaseOrderId,
    string? PurchaseOrderFolio,
    DateTime EmissionDate,
    decimal Subtotal,
    decimal TaxAmount,
    decimal Total,
    string Currency,
    string? ProofAttachmentFileName
);

public record UpdateInvoicePaymentStatusRequest(
    int InvoiceMatchId,
    string TreasuryPaymentStatus,
    DateTime? ScheduledPaymentDate
);

public record ProcurementSummaryDto(
    int ActivePriceListsCount,
    int TotalSupplyItemsCount,
    int PendingRequisitionsCount,
    int UrgentRequisitionsCount,
    decimal TotalDirectReceiptsMonth,
    int DirectReceiptsCountMonth,
    int PendingInvoicesToPayCount,
    decimal TotalInvoicesPendingPayment
);
