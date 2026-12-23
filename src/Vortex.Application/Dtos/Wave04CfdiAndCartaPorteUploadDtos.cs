using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record UploadExternalCfdiWave04Request(
    string Serie,
    string Folio,
    string TipoComprobante,
    string UuidSat,
    string RfcEmisor,
    string RazonSocialEmisor,
    string RfcReceptor,
    string RazonSocialReceptor,
    DateTime FechaEmision,
    decimal Subtotal,
    decimal ImpuestosTrasladados,
    decimal ImpuestosRetenidos,
    decimal Total,
    string Moneda = "MXN",
    string? RelatedUuid = null,
    string? CartaPorteFolio = null,
    string? FreightOrderFolio = null);

public record UploadedCfdiRowWave04Dto(
    long Id,
    string Serie,
    string Folio,
    string TipoComprobante,
    string? UuidSat,
    string RfcEmisor,
    string RfcReceptor,
    DateTime FechaEmision,
    decimal Subtotal,
    decimal ImpuestosTrasladados,
    decimal ImpuestosRetenidos,
    decimal Total,
    string Moneda,
    string EstadoTimbrado);

public record UploadedCfdiBrowserWave04ResponseDto(
    int TotalCount,
    decimal TotalAmount,
    IReadOnlyList<UploadedCfdiRowWave04Dto> Items);

public record ExternalCfdiUploadResultWave04Dto(
    long DocumentId,
    string UuidSat,
    string EstadoTimbrado,
    string Message);

public record CartaPorteClassicBitacoraRowWave04Dto(
    int Id,
    string Folio,
    string Serie,
    string? AssignmentOrderFolio,
    string CustomerRfc,
    string CustomerLegalName,
    string TractorUnitCode,
    string TractorLicensePlate,
    decimal TotalDistanceKm,
    decimal TotalAmount,
    string Status,
    string? PacUuid,
    int StampingAttempts);

public record CartaPorteClassicBitacoraResponseDto(
    int TotalCount,
    IReadOnlyList<CartaPorteClassicBitacoraRowWave04Dto> Items);

public record StampClassicCartaPorteWave04Request(
    int CartaPorteId,
    bool ReconstructPdf = false);

public record ClassicCartaPorteActionResultWave04Dto(
    int CartaPorteId,
    string Status,
    string? PacUuid,
    int StampingAttempts,
    string Message);
