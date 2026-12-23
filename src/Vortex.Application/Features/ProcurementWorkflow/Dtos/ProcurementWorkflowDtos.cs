using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ProcurementWorkflow.Dtos;

public record ProcurementPurchaseOrderItemDto(
    int Id,
    int PurchaseOrderId,
    int? PartItemId,
    string PartNumber,
    string Description,
    int? WarehouseId,
    string WarehouseName,
    decimal Quantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal VatRate,
    decimal VatAmount,
    decimal RetentionRate,
    decimal RetentionAmount,
    decimal Subtotal,
    decimal LineTotal,
    decimal DeliveredQuantity,
    decimal PendingQuantity,
    string ItemStatus
);

public record ProcurementApprovalStepDto(
    int Id,
    int PurchaseOrderId,
    int StepOrder,
    string ApproverRole,
    int? ApproverUserId,
    string ApproverUserName,
    string Decision,
    DateTime? DecisionDateUtc,
    string Comments,
    decimal MaxAuthorizedAmount
);

public record ProcurementPurchaseOrderDto(
    int Id,
    int CompanyId,
    string OrderFolio,
    int? RequisitionId,
    string? RequisitionFolio,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string DestinationType,
    int? DestinationId,
    string DestinationName,
    DateTime OrderDateUtc,
    DateTime? PromisedDeliveryDateUtc,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetentionAmount,
    decimal TotalAmount,
    string Currency,
    string PaymentTerms,
    string ApprovalStatus,
    int CurrentApprovalLevel,
    int RequiredApprovalLevels,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string Notes,
    DateTime CreatedAtUtc,
    List<ProcurementPurchaseOrderItemDto> Items,
    List<ProcurementApprovalStepDto> ApprovalSteps
);

public record ProcurementVendorInvoiceDto(
    int Id,
    int CompanyId,
    int? PurchaseOrderId,
    string? PurchaseOrderFolio,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string InvoiceSeries,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime IssueDateUtc,
    DateTime DueDateUtc,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetentionAmount,
    decimal TotalAmount,
    string Currency,
    string Status,
    string? PdfUrl,
    string? XmlUrl,
    string Notes,
    DateTime CreatedAtUtc
);

public record ProcurementPurchasePaymentDto(
    int Id,
    int CompanyId,
    int InvoiceId,
    string InvoiceFolio,
    int? PurchaseOrderId,
    decimal PaymentAmount,
    DateTime PaymentDateUtc,
    string PaymentMethod,
    int? BankAccountId,
    string BankAccountName,
    string BankReference,
    string Status,
    string? ConfirmedBy,
    DateTime? ConfirmedAtUtc,
    string Notes,
    DateTime CreatedAtUtc
);

public record ProcurementVendorPriceListItemDto(
    int Id,
    int PriceListId,
    string PartNumber,
    string Description,
    decimal UnitPrice,
    string Currency,
    decimal MinimumOrderQuantity,
    int LeadTimeDays
);

public record ProcurementVendorPriceListDto(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorName,
    string ListCode,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    string Status,
    string Notes,
    List<ProcurementVendorPriceListItemDto> Items
);

public record ProcurementWarrantyProviderDto(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorName,
    string WarrantyPolicyFolio,
    string CoverageType,
    DateTime EffectiveUntilUtc,
    decimal MaxCoverageAmount,
    string ContactPhone,
    string ContactEmail,
    string Status
);

public record ProcurementKpiSummaryDto(
    decimal TotalPurchaseOrdersAmount,
    int PendingApprovalOrdersCount,
    int RegisteredInvoicesCount,
    decimal ScheduledPaymentsTotalAmount,
    int ActiveWarrantyProvidersCount,
    int ActivePriceListsCount
);

public record CreateProcurementWorkflowOrderItemRequest(
    int? PartItemId,
    string PartNumber,
    string Description,
    int? WarehouseId,
    string WarehouseName,
    decimal Quantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal VatRate,
    decimal RetentionRate
);

public record CreateProcurementWorkflowOrderRequest(
    int? RequisitionId,
    string? RequisitionFolio,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string DestinationType,
    int? DestinationId,
    string DestinationName,
    DateTime? PromisedDeliveryDateUtc,
    string Currency,
    string PaymentTerms,
    string Notes,
    List<CreateProcurementWorkflowOrderItemRequest> Items
);

public record AuthorizePurchaseOrderRequest(
    int ApproverUserId,
    string ApproverUserName,
    string ApproverRole,
    string Decision, 
    string Comments
);

public record RegisterProcurementInvoiceRequest(
    int? PurchaseOrderId,
    string? PurchaseOrderFolio,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string InvoiceSeries,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime IssueDateUtc,
    DateTime DueDateUtc,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetentionAmount,
    decimal TotalAmount,
    string Currency,
    string? PdfUrl,
    string? XmlUrl,
    string Notes
);

public record RegisterPurchasePaymentRequest(
    int InvoiceId,
    string InvoiceFolio,
    int? PurchaseOrderId,
    decimal PaymentAmount,
    DateTime PaymentDateUtc,
    string PaymentMethod,
    int? BankAccountId,
    string BankAccountName,
    string BankReference,
    string Notes
);

public record CreateVendorPriceListRequest(
    int VendorId,
    string VendorName,
    string ListCode,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    string Notes,
    List<CreateVendorPriceListItemRequest> Items
);

public record CreateVendorPriceListItemRequest(
    string PartNumber,
    string Description,
    decimal UnitPrice,
    string Currency,
    decimal MinimumOrderQuantity,
    int LeadTimeDays
);

public record RegisterWarrantyProviderRequest(
    int VendorId,
    string VendorName,
    string WarrantyPolicyFolio,
    string CoverageType,
    DateTime EffectiveUntilUtc,
    decimal MaxCoverageAmount,
    string ContactPhone,
    string ContactEmail
);
