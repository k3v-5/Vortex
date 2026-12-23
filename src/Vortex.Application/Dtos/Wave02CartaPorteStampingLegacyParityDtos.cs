using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record CartaPorteStampingItemWave02Dto(
    int ComprobanteId,
    string Folio,
    string Serie,
    string Version,
    Guid IdCcp,
    int? AssignmentOrderId,
    string AssignmentOrderFolio,
    int CustomerId,
    string CustomerRfc,
    string CustomerLegalName,
    string TractorLicensePlate,
    string SctPermitType,
    string SctPermitNumber,
    decimal TotalDistanceKm,
    decimal TotalWeightKg,
    decimal TotalAmount,
    int GoodsCount,
    string Status,
    string? PacUuid,
    DateTime? PacStampedAtUtc);

public sealed record CartaPorteStampingReportWave02Dto(
    int CompanyId,
    string Variant,
    int TotalCount,
    decimal TotalAmount,
    IReadOnlyList<CartaPorteStampingItemWave02Dto> Items);

public sealed record StampCartaPorteOrdersWave02Request(
    List<int> OrderIds,
    string? CcpVersion = "3.1",
    bool GroupByBitacora = false,
    decimal? ExpectedInvoiceTotal = null,
    string? Variant = "CCP_V31",
    string? PerformedBy = null);

public sealed record StampCartaPorteOrdersWave02Response(
    int StampedCount,
    IReadOnlyList<string> GeneratedUuids,
    string Message);

public sealed record BulkDownloadCartaPorteWave02Request(
    List<int>? ComprobanteIds = null,
    bool IncludePdf = true,
    bool IncludeXml = true,
    string? Variant = "BULK_DOWNLOAD",
    string? PerformedBy = null);

public sealed record BulkDownloadCartaPorteWave02Response(
    string DownloadToken,
    int PdfCount,
    int XmlCount,
    IReadOnlyList<string> Folios);

public sealed record UpdateCartaPorteCarrierInfoWave02Request(
    string TractorLicensePlate,
    string SctPermitType,
    string SctPermitNumber,
    string VehicleConfigurationSat,
    string CivilLiabilityInsurer,
    string CivilLiabilityPolicyNumber,
    string? PerformedBy = null);
