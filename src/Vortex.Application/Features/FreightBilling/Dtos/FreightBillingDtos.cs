using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.FreightBilling.Dtos;

public record FreightInvoiceSummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    string Serie,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string CustomerTaxRegime,
    string CustomerZipCode,
    string CfdiUse,
    string PaymentMethod,
    string PaymentForm,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    FreightInvoiceStatus Status,
    string? FiscalUuid,
    DateTime? TimbradoAtUtc,
    BillingPacProvider PacProvider,
    bool HasAddenda,
    CustomerAddendaType AddendaType,
    bool HasCartaPorteComplement,
    string? IdCcp,
    string SecurityHashSha256,
    DateTime CreatedAtUtc
);

public record FreightInvoiceDetailDto(
    FreightInvoiceSummaryDto Invoice,
    IReadOnlyList<FreightInvoiceItemDto> Items,
    IReadOnlyList<FreightInvoiceAddendaPayloadDto> AddendaPayloads,
    IReadOnlyList<FreightInvoiceCancellationLogDto> CancellationLogs
);

public record FreightInvoiceItemDto(
    int Id,
    int FreightInvoiceId,
    int? TripAssignmentId,
    string? TripFolio,
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    string? StretchOrigin,
    string? StretchDestination,
    decimal DistanceKm
);

public record FreightInvoiceAddendaPayloadDto(
    int Id,
    int FreightInvoiceId,
    int? CustomerAddendaDefinitionId,
    string PurchaseOrderNumber,
    string DeliveryNoteNumber,
    string CedisStoreCode,
    string PayloadXml,
    DateTime GeneratedAtUtc,
    string Status,
    string? ValidationErrorMessage
);

public record FreightInvoiceCancellationLogDto(
    int Id,
    int FreightInvoiceId,
    string FiscalUuid,
    FreightInvoiceCancellationReason ReasonCode,
    string ReasonDescription,
    string? SubstituteUuid,
    string AcuseXmlSha256,
    string RequestedByUser,
    string? AuthorizedByUser,
    string SatResponseCode,
    string SatResponseMessage,
    string Status
);

public record PendingTripToBillDto(
    int TripAssignmentId,
    string TripFolio,
    int CustomerId,
    string CustomerName,
    string OriginCity,
    string DestinationCity,
    decimal DistanceKm,
    decimal EstimatedFreightAmount,
    string VehiclePlate,
    string DriverName,
    DateTime DeliveredAtUtc
);

public record CreateFreightInvoiceCommand(
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string CustomerTaxRegime,
    string CustomerZipCode,
    string CfdiUse,
    string PaymentMethod,
    string PaymentForm,
    bool IsBorderZone,
    bool ApplyVatRetention,
    bool HasAddenda,
    CustomerAddendaType AddendaType,
    bool HasCartaPorteComplement,
    List<int> SelectedTripIds,
    List<CreateFreightInvoiceItemDto>? CustomItems
);

public record CreateFreightInvoiceItemDto(
    int? TripAssignmentId,
    string? TripFolio,
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    string? StretchOrigin,
    string? StretchDestination,
    decimal DistanceKm
);

public record StampFreightInvoiceCommand(
    int InvoiceId,
    string? RequestedByUser,
    bool ForceFailoverPac
);

public record StampFreightInvoiceResultDto(
    int InvoiceId,
    string FiscalUuid,
    string SatSeal,
    string CfdiSeal,
    DateTime TimbradoAtUtc,
    BillingPacProvider PacUsed,
    bool WasFailover,
    string SecurityHashSha256
);

public record CancelFreightInvoiceCommand(
    int InvoiceId,
    FreightInvoiceCancellationReason ReasonCode,
    string? SubstituteUuid,
    string ReasonDescription,
    string RequestedByUser,
    bool HasCounterReceipt = false,
    bool IsTripSettled = false
);

public record CancelFreightInvoiceResultDto(
    int InvoiceId,
    string FiscalUuid,
    FreightInvoiceCancellationReason ReasonCode,
    string? SubstituteUuid,
    string AcuseXmlSha256,
    DateTime CancelledAtUtc,
    string SatResponseCode,
    string SatResponseMessage
);

public record InjectAddendaCommand(
    int InvoiceId,
    int? AddendaDefinitionId,
    string PurchaseOrderNumber,
    string DeliveryNoteNumber,
    string? CedisStoreCode
);

public record InjectAddendaResultDto(
    int InvoiceId,
    int AddendaPayloadId,
    CustomerAddendaType AddendaType,
    string PurchaseOrderNumber,
    string PayloadXml,
    string Status
);

public record CustomerAddendaDefinitionDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    CustomerAddendaType AddendaType,
    string VendorCode,
    string? CustomerGln,
    string? StoreCedisCode,
    bool RequiresPurchaseOrder,
    bool RequiresDeliveryNote,
    string XmlSchemaTemplate,
    bool IsActive
);

public record FreightBillingConfigDto(
    int CompanyId,
    string DefaultSeries,
    int NextFolio,
    BillingPacProvider PrimaryPacProvider,
    string PrimaryPacUrl,
    BillingPacProvider SecondaryPacProvider,
    string SecondaryPacUrl,
    bool EnableAutomaticFailover,
    int PacTimeoutSeconds,
    string CertificateNumber,
    DateTime CertificateValidToUtc,
    string DefaultPaymentMethod,
    string DefaultPaymentForm,
    bool RequiresAddendaStrictValidation,
    bool EnforceNoCancelWithReceiptRule
);

public record UpdateFreightBillingConfigCommand(
    int CompanyId,
    string DefaultSeries,
    BillingPacProvider PrimaryPacProvider,
    string PrimaryPacUrl,
    BillingPacProvider SecondaryPacProvider,
    string SecondaryPacUrl,
    bool EnableAutomaticFailover,
    int PacTimeoutSeconds,
    string DefaultPaymentMethod,
    string DefaultPaymentForm,
    bool RequiresAddendaStrictValidation,
    bool EnforceNoCancelWithReceiptRule
);

public record FreightBillingStatsDto(
    int CompanyId,
    int TotalInvoicesCount,
    int StampedCount,
    int PendingPacCount,
    int CancelledCount,
    int AddendasCount,
    decimal TotalBilledAmount,
    decimal TotalVatRetained,
    double AveragePacResponseMs
);
