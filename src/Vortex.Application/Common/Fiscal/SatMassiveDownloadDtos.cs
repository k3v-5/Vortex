using System;
using System.Collections.Generic;
using Vortex.Application.Dtos;

namespace Vortex.Application.Common.Fiscal;

/// <summary>
/// Credenciales de e.firma (FIEL) del contribuyente para autenticar y firmar solicitudes ante el SAT.
/// Nunca se persisten ni registran en logs en texto claro.
/// </summary>
public sealed record SatFielCredentials(
    string Rfc,
    string CerBase64,
    string KeyBase64,
    string Password);

public sealed record SatMassiveDownloadAuthResult(
    string Token,
    DateTime CreatedUtc,
    DateTime ExpiresUtc);

public sealed record SatMassiveDownloadSubmitRequest(
    SatFielCredentials Credentials,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string RequestType = "METADATA",
    string Direction = "RECIBIDOS",
    string? CounterpartyRfc = null,
    string? VoucherStatus = "Todos",
    string? VoucherType = null,
    string? SpecificUuid = null);

public sealed record SatMassiveDownloadSubmitResult(
    string SatRequestId,
    string StatusCode,
    string Message,
    bool Accepted);

public sealed record SatMassiveDownloadVerifyResult(
    string SatRequestId,
    int RequestStateCode,
    string RequestStateLabel,
    string StatusCode,
    string Message,
    int TotalCfdis,
    IReadOnlyList<string> PackageIds);

public sealed record SatMassiveDownloadPackageResult(
    string PackageId,
    string StatusCode,
    string Message,
    byte[] ZipBytes);

public sealed record SatDownloadedXmlItemDto(
    string Uuid,
    string FileName,
    string XmlContent,
    MetadataPackageItemDto Metadata);

public sealed record SatParsedPackageResult(
    string PackageId,
    string PackageType,
    IReadOnlyList<MetadataPackageItemDto> MetadataItems,
    IReadOnlyList<SatDownloadedXmlItemDto> XmlItems,
    int SkippedEntries);

public sealed record SatMassiveDownloadImportSummaryDto(
    int DownloadRequestId,
    string SatRequestId,
    int PackagesDownloaded,
    int MetadataRecordsUpserted,
    int XmlFilesStored,
    List<string> StorageKeys,
    string FinalStatus);
