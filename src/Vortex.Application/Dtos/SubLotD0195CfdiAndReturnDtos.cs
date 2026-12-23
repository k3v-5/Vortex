using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record RetentionPaymentLegacyCatalogsDto(
    IReadOnlyList<AutomaticReportCatalogItemDto> TaxTypes,
    IReadOnlyList<AutomaticReportCatalogItemDto> RetentionPaymentTypes,
    IReadOnlyList<AutomaticReportCatalogItemDto> DividendTypes,
    IReadOnlyList<AutomaticReportCatalogItemDto> SocietyTypes,
    IReadOnlyList<AutomaticReportCatalogItemDto> Periods,
    IReadOnlyList<AutomaticReportCatalogItemDto> FiscalYears,
    IReadOnlyList<AutomaticReportCatalogItemDto> Shareholders);

public record RetentionPaymentDetailLineDto(
    int Id,
    decimal BaseAmount,
    string TaxTypeCode,
    decimal WithheldAmount,
    string PaymentTypeCode,
    string Status);

public record RetentionDividendComplementDto(
    int Id,
    string DividendTypeCode,
    decimal MexicanWithheldIsrAmount,
    decimal ForeignWithheldIsrAmount,
    bool FromCufin,
    string DistributionSocietyTypeCode,
    decimal NationalCreditedIsrAmount,
    decimal NationalAccumulableDividendAmount,
    string Status);

public record RetentionPaymentLegacyDetailDto(
    long Id,
    int CompanyId,
    string FolioInt,
    string? UuidSat,
    bool IsStamped,
    DateTime FechaExpedicion,
    string CveRetenc,
    string DescRetenc,
    int MesIni,
    int MesFin,
    int Ejercicio,
    int ShareholderId,
    string ShareholderName,
    string RfcReceptor,
    string NombreReceptor,
    string DomicilioFiscalReceptorCp,
    decimal MontoTotOperacion,
    decimal MontoTotGrav,
    decimal MontoTotExent,
    decimal MontoTotRet,
    string EstadoTimbrado,
    DateTime? PdfGeneratedUtc,
    string? PdfSha256,
    string Message,
    IReadOnlyList<RetentionPaymentDetailLineDto> Details,
    RetentionDividendComplementDto? DividendComplement);

public record SaveRetentionHeaderLegacyRequest(
    long? Id,
    string? FolioInt,
    int ShareholderId,
    DateTime FechaExpedicion,
    string CveRetenc,
    string DescRetenc,
    int MesIni,
    int MesFin,
    int Ejercicio,
    string? DomicilioFiscalReceptorCp);

public record AddRetentionDetailLineRequest(
    long RetentionId,
    int? DetailId,
    decimal BaseAmount,
    string TaxTypeCode,
    decimal WithheldAmount,
    string PaymentTypeCode);

public record SaveRetentionDividendComplementRequest(
    long RetentionId,
    string DividendTypeCode,
    decimal MexicanWithheldIsrAmount,
    decimal ForeignWithheldIsrAmount,
    bool FromCufin,
    string DistributionSocietyTypeCode,
    decimal NationalCreditedIsrAmount,
    decimal NationalAccumulableDividendAmount);

public record ReturnOrderInvertedLegDto(
    int Sequence,
    string OriginName,
    string DestinationName);

public record ReturnOrderLegacyDetailDto(
    int ReturnTripOrderId,
    string Folio,
    int OriginalServiceOrderId,
    string OriginalTripReference,
    int CustomerId,
    string CustomerName,
    int? TrackingObservationId,
    int? DestinationClientId,
    string DestinationAddress,
    string DestinationAlias,
    string OriginLocation,
    string DestinationLocation,
    int ReturnTypeId,
    string ReturnType,
    int ReturnDays,
    string ItemCategory,
    bool IsChargeable,
    decimal ReturnedQuantity,
    int? ReturnOrderId,
    int? AgreementId,
    string AgreementNumber,
    decimal AgreementAmount,
    string ReceiverName,
    string ReporterName,
    string ClientAddress,
    string ReturnStatus,
    bool IsLocked,
    string Notes,
    string Message,
    IReadOnlyList<ReturnOrderInvertedLegDto> InvertedLegs);

public record SaveReturnOrderLegacyRequest(
    int? ReturnTripOrderId,
    int OriginalServiceOrderId,
    string? OriginalTripReference,
    int CustomerId,
    string CustomerName,
    int? TrackingObservationId,
    int? DestinationClientId,
    string? DestinationAddress,
    string? DestinationAlias,
    string OriginLocation,
    string DestinationLocation,
    int ReturnTypeId,
    string? ReturnType,
    int ReturnDays,
    string ItemCategory,
    bool IsChargeable,
    decimal ReturnedQuantity,
    int? AgreementId,
    decimal AgreementAmount,
    string? ReceiverName,
    string? ReporterName,
    string? ClientAddress,
    string? Notes);

public record GenerateReturnOrderLegacyRequest(
    int ReturnTripOrderId,
    string ItemCategory,
    bool IsChargeable,
    decimal ReturnedQuantity,
    int? AgreementId,
    string? Notes);
