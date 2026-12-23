using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Billing.DTOs;

public record InvoiceSummaryDto(
    int Id,
    string Folio,
    string Serie,
    int CompanyId,
    string InvoiceType,
    string Status,
    DateTime IssueDateUtc,
    string ClientRfc,
    string ClientBusinessName,
    decimal Subtotal,
    decimal TaxIvaAmount,
    decimal RetentionIvaAmount,
    decimal Total,
    string? Uuid,
    bool HasCartaPorte
);

public record InvoiceDetailsDto(
    int Id,
    string Folio,
    string Serie,
    int CompanyId,
    string InvoiceType,
    string Status,
    DateTime IssueDateUtc,
    string PaymentForm,
    string PaymentMethod,
    string Currency,
    decimal ExchangeRate,
    string ExpeditionPlace,
    int ClientId,
    string ClientRfc,
    string ClientBusinessName,
    string ClientTaxRegime,
    string ClientPostalCode,
    string CfdiUse,
    int? AssignmentOrderId,
    InvoiceTotalsDto Totals,
    IReadOnlyList<InvoiceItemDto> Items,
    InvoiceCartaPorteDto? CartaPorte,
    InvoiceTimbreDto? Timbre,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record InvoiceTotalsDto(
    decimal Subtotal,
    decimal Discount,
    decimal TaxIvaRate,
    decimal TaxIvaAmount,
    decimal RetentionIvaRate,
    decimal RetentionIvaAmount,
    decimal Total
);

public record InvoiceItemDto(
    int Id,
    string ProductServiceCode,
    string? ItemCode,
    string Description,
    string UnitCode,
    string Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    decimal TaxRate,
    decimal TaxAmount,
    decimal RetentionRate,
    decimal RetentionAmount,
    decimal Total
);

public record InvoiceCartaPorteDto(
    string Version,
    string IdCcp,
    decimal TotalDistanceKm,
    string OriginLocation,
    string OriginRfc,
    string OriginPostalCode,
    DateTime DepartureDateUtc,
    string DestinationLocation,
    string DestinationRfc,
    string DestinationPostalCode,
    DateTime ArrivalDateUtc,
    string VehiclePlate,
    string VehicleConfig,
    int VehicleModelYear,
    string SctPermitType,
    string SctPermitNumber,
    string InsuranceCompany,
    string InsurancePolicy,
    string OperatorName,
    string OperatorRfc,
    string OperatorLicense,
    string GoodsDescription,
    decimal WeightInKg
);

public record InvoiceTimbreDto(
    string Uuid,
    DateTime StampedAtUtc,
    string SatCertificateNumber,
    string CfdiDigitalStamp,
    string SatDigitalStamp,
    string SatOriginalString,
    string QrCode,
    string? CancellationMotive,
    string? CancellationStatus,
    DateTime? CancelledAtUtc
);

public record CreateInvoiceDto(
    string Folio,
    string Serie,
    int CompanyId,
    int ClientId,
    string ClientRfc,
    string ClientBusinessName,
    string ClientTaxRegime,
    string ClientPostalCode,
    string CfdiUse,
    string InvoiceType = "INGRESO",
    string PaymentForm = "99",
    string PaymentMethod = "PPD",
    string Currency = "MXN",
    string ExpeditionPlace = "01000",
    int? AssignmentOrderId = null,
    CreateCartaPorteDto? CartaPorte = null
);

public record CreateCartaPorteDto(
    string? IdCcp,
    decimal TotalDistanceKm,
    string OriginLocation,
    string OriginRfc,
    string OriginPostalCode,
    DateTime DepartureDateUtc,
    string DestinationLocation,
    string DestinationRfc,
    string DestinationPostalCode,
    DateTime ArrivalDateUtc,
    string VehiclePlate,
    string VehicleConfig,
    int VehicleModelYear,
    string SctPermitType,
    string SctPermitNumber,
    string InsuranceCompany,
    string InsurancePolicy,
    string OperatorName,
    string OperatorRfc,
    string OperatorLicense,
    string GoodsDescription,
    decimal WeightInKg
);

public record AddInvoiceItemDto(
    string ProductServiceCode,
    string Description,
    string UnitCode,
    string Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate = 0.16m,
    decimal RetentionRate = 0m,
    string? ItemCode = null
);

public record CancelInvoiceRequestDto(
    string MotivoCancelacion, 
    string? FolioSustitucion = null
);

public record InvoiceFilterDto(
    string? Status = null,
    string? ClientRfc = null,
    string? Search = null,
    int Page = 1,
    int PageSize = 10
);
