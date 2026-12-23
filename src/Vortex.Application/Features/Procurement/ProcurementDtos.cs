using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.Procurement;

public record PurchaseRequisitionItemDto(
    int Id,
    int PurchaseRequisitionId,
    string ItemCode,
    string Description,
    string PartNumber,
    decimal QuantityRequested,
    decimal QuantityApproved,
    decimal QuantityFilled,
    string UnitOfMeasure,
    decimal EstimatedUnitPrice,
    decimal EstimatedTotal,
    string Notes
);

public record PurchaseRequisitionDto(
    int Id,
    int CompanyId,
    string Folio,
    int RequestedByEmployeeId,
    string RequestedByEmployeeName,
    string Department,
    PurchaseDestinationType DestinationType,
    string TargetUnitNumber,
    string CostCenterCode,
    DateTime RequestDateUtc,
    DateTime RequiredDateUtc,
    string Justification,
    RequisitionStatus Status,
    string? AuthorizedByUser,
    DateTime? AuthorizedAtUtc,
    decimal EstimatedSubtotal,
    decimal EstimatedTax,
    decimal EstimatedTotal,
    List<PurchaseRequisitionItemDto> Items
);

public record CreatePurchaseRequisitionRequest(
    int CompanyId,
    int RequestedByEmployeeId,
    string RequestedByEmployeeName,
    string Department,
    PurchaseDestinationType DestinationType,
    string TargetUnitNumber,
    string CostCenterCode,
    DateTime RequiredDateUtc,
    string Justification,
    List<CreatePurchaseRequisitionItemRequest> Items
);

public record CreatePurchaseRequisitionItemRequest(
    string ItemCode,
    string Description,
    string PartNumber,
    decimal QuantityRequested,
    string UnitOfMeasure,
    decimal EstimatedUnitPrice,
    string Notes
);

public record VendorQuotationItemDto(
    int Id,
    int VendorQuotationId,
    int? RequisitionItemId,
    string ItemCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal DiscountPercent,
    decimal TaxPercent,
    decimal Subtotal,
    decimal TotalAmount,
    bool IsAvailable
);

public record VendorQuotationDto(
    int Id,
    int CompanyId,
    int PurchaseRequisitionId,
    string Folio,
    int VendorId,
    string VendorName,
    string VendorRfc,
    DateTime QuotationDateUtc,
    DateTime ExpirationDateUtc,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal TaxAmount,
    decimal TotalAmount,
    int CreditDays,
    int DeliveryDays,
    string PaymentTerms,
    VendorQuotationStatus Status,
    string? SelectionNotes,
    string? SelectedByUser,
    DateTime? SelectedAtUtc,
    List<VendorQuotationItemDto> Items
);

public record CreateVendorQuotationRequest(
    int CompanyId,
    int PurchaseRequisitionId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    DateTime ExpirationDateUtc,
    string Currency,
    decimal ExchangeRate,
    int CreditDays,
    int DeliveryDays,
    string PaymentTerms,
    List<CreateVendorQuotationItemRequest> Items
);

public record CreateVendorQuotationItemRequest(
    int? RequisitionItemId,
    string ItemCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal DiscountPercent,
    decimal TaxPercent,
    bool IsAvailable
);

public record SelectVendorQuotationRequest(
    int QuotationId,
    string SelectedByUser,
    string SelectionNotes
);

public record ProcurementOrderItemDto(
    int Id,
    int ProcurementOrderId,
    int? RequisitionItemId,
    string ItemCode,
    string Description,
    string PartNumber,
    decimal QuantityOrdered,
    decimal QuantityReceived,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal DiscountPercent,
    decimal TaxPercent,
    decimal Subtotal,
    decimal TaxAmount,
    decimal TotalAmount,
    int WarehouseId,
    string Notes
);

public record ProcurementOrderDto(
    int Id,
    int CompanyId,
    string Folio,
    int? PurchaseRequisitionId,
    int? VendorQuotationId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string VendorEmail,
    string VendorPhone,
    DateTime OrderDateUtc,
    DateTime PromisedDeliveryDateUtc,
    PurchaseDestinationType DestinationType,
    string TargetUnitNumber,
    string CostCenterCode,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal TaxAmount,
    decimal TotalAmount,
    string PaymentTerms,
    PurchaseOrderStatus Status,
    string Observations,
    string? FirstApprovedByUser,
    DateTime? FirstApprovedAtUtc,
    string? SecondApprovedByUser,
    DateTime? SecondApprovedAtUtc,
    bool RequiresDualApproval,
    string? ApprovalDigestSha256,
    string? SupplierInvoiceFolio,
    string? SupplierInvoiceUuid,
    bool IsSentToVendor,
    List<ProcurementOrderItemDto> Items
);

public record CreateProcurementOrderRequest(
    int CompanyId,
    int? PurchaseRequisitionId,
    int? VendorQuotationId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string VendorEmail,
    string VendorPhone,
    DateTime PromisedDeliveryDateUtc,
    PurchaseDestinationType DestinationType,
    string TargetUnitNumber,
    string CostCenterCode,
    string Currency,
    decimal ExchangeRate,
    string PaymentTerms,
    string Observations,
    List<CreateProcurementOrderItemRequest> Items
);

public record CreateProcurementOrderItemRequest(
    int? RequisitionItemId,
    string ItemCode,
    string Description,
    string PartNumber,
    decimal QuantityOrdered,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal DiscountPercent,
    decimal TaxPercent,
    int WarehouseId,
    string Notes
);

public record ApproveProcurementOrderRequest(
    int OrderId,
    string ApprovedByUser,
    bool IsSecondApproval,
    string? Notes
);

public record ConvertRequisitionToOrderRequest(
    int RequisitionId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string VendorEmail,
    string VendorPhone,
    DateTime PromisedDeliveryDateUtc,
    string PaymentTerms,
    string Observations,
    string CreatedBy
);

public record FulfillRequisitionItemsRequest(
    int RequisitionId,
    List<FulfillItemEntry> Items,
    string WarehouseUser
);

public record FulfillItemEntry(
    int RequisitionItemId,
    decimal QuantityToFulfill
);

public record ProcurementDashboardSummaryDto(
    int OpenRequisitionsCount,
    int PendingQuotesCount,
    int OrdersAwaitingApprovalCount,
    decimal MonthlyPurchasesTotalMxn,
    decimal PendingDeliveryAmountMxn,
    int ActiveSuppliersCount
);
