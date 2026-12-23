using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.AdvancedBilling.DTOs;

public record BillingInvoiceItemDto(
    int Id,
    int InvoiceMasterId,
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal SubtotalAmount,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal RetentionIsrAmount,
    decimal TotalAmount
);

public record BillingOrderLinkDto(
    int Id,
    int InvoiceMasterId,
    int ShippingOrderId,
    string OrderFolio,
    string TripFolio,
    string OriginLocation,
    string DestinationLocation,
    decimal BilledOrderAmount,
    DateTime LinkedAtUtc
);

public record BillingInvoiceMasterDto(
    int Id,
    int CompanyId,
    string Series,
    string Folio,
    string FiscalUuid,
    int ClientId,
    string ClientRfc,
    string ClientBusinessName,
    string PaymentMethod,
    string PaymentForm,
    string CfdiUse,
    string Currency,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal VatPercentage,
    decimal VatAmount,
    decimal RetentionVatPercentage,
    decimal RetentionVatAmount,
    decimal RetentionIsrPercentage,
    decimal RetentionIsrAmount,
    decimal TotalAmount,
    decimal PendingBalance,
    string Status,
    bool IsRetained,
    DateTime? RetainedUntilUtc,
    string? RetentionReason,
    DateTime? StampedAtUtc,
    string? PacAuthorizationNumber,
    string? DigitalStampSat,
    string? OriginalStringSat,
    string? Notes,
    DateTime CreatedAtUtc,
    IReadOnlyList<BillingInvoiceItemDto> Items,
    IReadOnlyList<BillingOrderLinkDto> OrderLinks
);

public record BillingConceptGroupDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string Name,
    string DefaultSatProductCode,
    string DefaultSatUnitCode,
    bool AppliesVatRetention4Pct,
    bool AppliesIsrRetention,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record BillingClientFrequencyConfigDto(
    int Id,
    int CompanyId,
    int ClientId,
    string ClientBusinessName,
    string FrequencyType,
    int CutoffDay,
    int CreditDaysAllowed,
    decimal MaxCreditAmount,
    bool RequiresProofOfDeliveryPod,
    bool RequiresPurchaseOrderRef,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record BillingCancellationRecordDto(
    int Id,
    int CompanyId,
    int InvoiceMasterId,
    string FiscalUuid,
    string CancellationMotive,
    string? ReplacementUuid,
    string? SatAcknowledgmentXml,
    string CancellationStatus,
    string RequestedBy,
    DateTime CancellationRequestedAtUtc,
    DateTime? CancellationConfirmedAtUtc,
    string? Notes
);

public record BillingVaultDocumentDto(
    int Id,
    int CompanyId,
    string DocumentType,
    string FiscalUuid,
    string IssuerRfc,
    string ReceiverRfc,
    decimal TotalAmount,
    string FileName,
    string StoragePath,
    string HashSha256,
    bool IsValidXmlStructure,
    DateTime IssueDateUtc,
    DateTime CreatedAtUtc
);

public record AdvancedBillingSummaryKpisDto(
    int TotalPrefacturasCount,
    decimal TotalPrefacturasAmount,
    int StampedInvoicesCount,
    decimal StampedInvoicesAmount,
    decimal OutstandingBalanceAmount,
    int CancellationsSatCount,
    int VaultDocumentsCount
);

public record CreateInvoiceItemRequest(
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal RetentionIsrAmount
);

public record CreateBillingInvoiceRequest(
    string Series,
    string Folio,
    int ClientId,
    string ClientRfc,
    string ClientBusinessName,
    string PaymentMethod,
    string PaymentForm,
    string CfdiUse,
    string Currency,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal RetentionIsrAmount,
    decimal TotalAmount,
    string? Notes,
    List<CreateInvoiceItemRequest>? Items,
    List<int>? ShippingOrderIds
);

public record AddOrdersToInvoiceRequest(
    int InvoiceId,
    List<int> ShippingOrderIds
);

public record CancelInvoiceSatRequest(
    int InvoiceId,
    string CancellationMotive,
    string? ReplacementUuid,
    string RequestedBy,
    string? Notes
);

public record CreateConceptGroupRequest(
    string GroupCode,
    string Name,
    string DefaultSatProductCode,
    string DefaultSatUnitCode,
    bool AppliesVatRetention4Pct,
    bool AppliesIsrRetention
);

public record UpdateConceptGroupRequest(
    string GroupCode,
    string Name,
    string DefaultSatProductCode,
    string DefaultSatUnitCode,
    bool AppliesVatRetention4Pct,
    bool AppliesIsrRetention,
    bool IsActive
);

public record SetClientFrequencyRequest(
    int ClientId,
    string ClientBusinessName,
    string FrequencyType,
    int CutoffDay,
    int CreditDaysAllowed,
    decimal MaxCreditAmount,
    bool RequiresProofOfDeliveryPod,
    bool RequiresPurchaseOrderRef
);

public record UploadVaultDocumentRequest(
    string DocumentType,
    string FiscalUuid,
    string IssuerRfc,
    string ReceiverRfc,
    decimal TotalAmount,
    string FileName,
    string StoragePath,
    string HashSha256,
    DateTime IssueDateUtc
);

public record ReleaseRetainedInvoiceRequest(
    int InvoiceId,
    string ReleasedBy,
    string? Notes
);
