using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Procurement.Dtos;

public record ProcurementPaymentKpisDto(
    int PendingAuthorizationsCount,
    int ApprovedAuthorizationsCount,
    int LinkedInvoicesCount,
    int ScheduledBatchesCount,
    decimal TotalScheduledAmountMxn,
    decimal TotalDisbursedAmountMxn,
    int PendingRequisitionsCount,
    int CompletedGoodsReceiptsCount
);

public record PurchaseOrderAuthorizationDto(
    int Id,
    int CompanyId,
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int SupplierId,
    string SupplierName,
    decimal TotalAmountMxn,
    string AuthorizationStatus,
    bool RequiresTieredAuthorization,
    string AuthorizedBy,
    DateTime? AuthorizationDateUtc,
    string RejectionReason,
    string OperationalBaseCode,
    DateTime CreatedAtUtc
);

public record PurchaseOrderLineItemDto(
    int Id,
    int CompanyId,
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int LineItemNumber,
    string ProductCode,
    string Description,
    decimal Quantity,
    decimal UnitPriceMxn,
    decimal SubtotalMxn,
    decimal VatRatePercentage,
    decimal VatAmountMxn,
    decimal TotalMxn,
    string UnitOfMeasure,
    string PartCategory
);

public record InvoicePurchaseOrderLinkDto(
    int Id,
    int CompanyId,
    int SupplierInvoiceId,
    string SupplierInvoiceFolio,
    string FiscalUuid,
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    decimal LinkedAmountMxn,
    decimal InvoiceTotalMxn,
    decimal PendingBalanceMxn,
    string LinkStatus,
    string Notes,
    DateTime CreatedAtUtc
);

public record InvoicePartRelationshipDto(
    int Id,
    int CompanyId,
    int SupplierInvoiceId,
    string SupplierInvoiceFolio,
    string PartCode,
    string PartName,
    int? WorkOrderId,
    decimal Quantity,
    decimal UnitCostMxn,
    decimal TotalCostMxn,
    bool IsInventoryItem,
    string WarehouseCode
);

public record PaymentSchedulingBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    DateTime ScheduledPaymentDateUtc,
    int BankAccountId,
    string BankAccountNumber,
    string CurrencyCode,
    decimal TotalBatchAmountMxn,
    int TotalItemsCount,
    string BatchStatus,
    string ApprovedBy,
    string Remarks,
    DateTime CreatedAtUtc
);

public record PaymentSchedulingItemDto(
    int Id,
    int CompanyId,
    int BatchId,
    int SupplierInvoiceId,
    string SupplierInvoiceFolio,
    int SupplierId,
    string SupplierName,
    decimal ScheduledAmountMxn,
    decimal RemainingBalanceMxn,
    decimal CommissionPercentage,
    decimal CommissionAmountMxn,
    string PaymentMethodCode,
    string PaymentStatus
);

public record MassivePaymentDisbursementDto(
    int Id,
    int CompanyId,
    string DisbursementFolio,
    int BatchId,
    int? AccountingVoucherId,
    string BankingReference,
    decimal TotalDisbursedMxn,
    DateTime DisbursementDateUtc,
    string ExecutedBy,
    string BankConfirmationSlip,
    string ExecutionNotes
);

public record WarehousePurchaseRequisitionDto(
    int Id,
    int CompanyId,
    string RequisitionFolio,
    string DepartmentCode,
    string RequestedBy,
    DateTime RequiredDateUtc,
    decimal EstimatedCostMxn,
    string Status,
    int? ConvertedToPurchaseOrderId,
    string Justification,
    DateTime CreatedAtUtc
);

public record GoodsReceiptConfirmationDto(
    int Id,
    int CompanyId,
    string ReceiptFolio,
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int WarehouseId,
    string WarehouseName,
    string ReceiverName,
    DateTime ReceiptDateUtc,
    bool HasDiscrepancy,
    string DiscrepancyNotes,
    bool IsLiberated,
    DateTime? LiberationDateUtc
);

public record CreatePurchaseOrderAuthorizationRequest(
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int SupplierId,
    string SupplierName,
    decimal TotalAmountMxn,
    string OperationalBaseCode
);

public record DecidePurchaseOrderAuthorizationRequest(
    int AuthorizationId,
    bool IsApproved,
    string AuthorizedBy,
    string RejectionReason
);

public record CreatePurchaseOrderLineItemRequest(
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int LineItemNumber,
    string ProductCode,
    string Description,
    decimal Quantity,
    decimal UnitPriceMxn,
    decimal VatRatePercentage,
    string UnitOfMeasure,
    string PartCategory
);

public record LinkInvoicePurchaseOrderRequest(
    int SupplierInvoiceId,
    string SupplierInvoiceFolio,
    string FiscalUuid,
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    decimal LinkedAmountMxn,
    decimal InvoiceTotalMxn,
    string Notes
);

public record CreateInvoicePartRelationshipRequest(
    int SupplierInvoiceId,
    string SupplierInvoiceFolio,
    string PartCode,
    string PartName,
    int? WorkOrderId,
    decimal Quantity,
    decimal UnitCostMxn,
    bool IsInventoryItem,
    string WarehouseCode
);

public record CreatePaymentSchedulingBatchRequest(
    string BatchFolio,
    DateTime ScheduledPaymentDateUtc,
    int BankAccountId,
    string BankAccountNumber,
    string CurrencyCode,
    string ApprovedBy,
    string Remarks
);

public record AddPaymentSchedulingItemRequest(
    int BatchId,
    int SupplierInvoiceId,
    string SupplierInvoiceFolio,
    int SupplierId,
    string SupplierName,
    decimal ScheduledAmountMxn,
    decimal RemainingBalanceMxn,
    decimal CommissionPercentage,
    string PaymentMethodCode
);

public record ExecuteMassivePaymentDisbursementRequest(
    int BatchId,
    string DisbursementFolio,
    int? AccountingVoucherId,
    string BankingReference,
    decimal TotalDisbursedMxn,
    string ExecutedBy,
    string BankConfirmationSlip,
    string ExecutionNotes
);

public record CreateWarehousePurchaseRequisitionRequest(
    string RequisitionFolio,
    string DepartmentCode,
    string RequestedBy,
    DateTime RequiredDateUtc,
    decimal EstimatedCostMxn,
    string Justification
);

public record CreateGoodsReceiptConfirmationRequest(
    string ReceiptFolio,
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int WarehouseId,
    string WarehouseName,
    string ReceiverName,
    bool HasDiscrepancy,
    string DiscrepancyNotes
);
