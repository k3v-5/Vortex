using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Common.Storage;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Fiscal;

/// <summary>
/// Orquestador transaccional end-to-end para Descarga Masiva SAT con FIEL:
/// Autenticación -> SolicitaDescarga -> VerificaSolicitudDescarga -> Descarga ZIP -> Almacenamiento -> Upsert BD.
/// </summary>
public sealed class SatMassiveDownloadOrchestrator : ISatMassiveDownloadOrchestrator
{
    private const string StorageBucket = "sat-downloads";

    private readonly VortexDbContext _dbContext;
    private readonly ISatMassiveDownloadClient _satClient;
    private readonly SatMassivePackageParser _packageParser;
    private readonly IFileStorageService _fileStorage;
    private readonly ILogger<SatMassiveDownloadOrchestrator> _logger;

    public SatMassiveDownloadOrchestrator(
        VortexDbContext dbContext,
        ISatMassiveDownloadClient satClient,
        SatMassivePackageParser packageParser,
        IFileStorageService fileStorage,
        ILogger<SatMassiveDownloadOrchestrator> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _satClient = satClient ?? throw new ArgumentNullException(nameof(satClient));
        _packageParser = packageParser ?? throw new ArgumentNullException(nameof(packageParser));
        _fileStorage = fileStorage ?? throw new ArgumentNullException(nameof(fileStorage));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<SatDownloadRequestDto>> SubmitAndTrackAsync(
        int companyId,
        SatMassiveDownloadSubmitRequest request,
        string executedBy,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SatDownloadRequestDto>.Failure("Empresa inválida para solicitud SAT.", "INVALID_TENANT_ID");

        if (request == null)
            return Result<SatDownloadRequestDto>.Failure("La solicitud SAT es obligatoria.", "VALIDATION_ERROR");

        if (request.EndDateUtc < request.StartDateUtc)
            return Result<SatDownloadRequestDto>.Failure("La fecha final no puede ser anterior a la fecha inicial.", "SAT_INVALID_DATE_RANGE");

        var authRes = await _satClient.AuthenticateAsync(request.Credentials, ct);
        if (authRes.IsFailure)
            return Result<SatDownloadRequestDto>.Failure(authRes.Error!, authRes.ErrorCode);

        var submitRes = await _satClient.SubmitDownloadRequestAsync(request, authRes.Value!.Token, ct);
        if (submitRes.IsFailure)
            return Result<SatDownloadRequestDto>.Failure(submitRes.Error!, submitRes.ErrorCode);

        string direction = string.Equals(request.Direction, "EMITIDOS", StringComparison.OrdinalIgnoreCase)
            ? "EMITIDOS"
            : "RECIBIDOS";
        string reqType = string.Equals(request.RequestType, "CFDI", StringComparison.OrdinalIgnoreCase)
            ? "CFDI"
            : "METADATA";
        string ownerRfc = (request.Credentials.Rfc ?? string.Empty).Trim().ToUpperInvariant();
        string counterpart = (request.CounterpartyRfc ?? string.Empty).Trim().ToUpperInvariant();

        var entity = new SatDownloadRequest
        {
            CompanyId = companyId,
            RequestSatId = submitRes.Value!.SatRequestId,
            RequestType = reqType,
            Direction = direction,
            StartDateUtc = request.StartDateUtc.ToUniversalTime(),
            EndDateUtc = request.EndDateUtc.ToUniversalTime(),
            IssuerRfc = direction == "EMITIDOS" ? ownerRfc : counterpart,
            ReceiverRfc = direction == "RECIBIDOS" ? ownerRfc : counterpart,
            Status = "ACEPTADA",
            SatStatusCode = int.TryParse(submitRes.Value.StatusCode, out var sc) ? sc : 5000,
            SatStatusMessage = submitRes.Value.Message,
            PackagesCount = 0,
            PackageIds = null,
            CreatedBy = string.IsNullOrWhiteSpace(executedBy) ? "SYSTEM" : executedBy.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.SatDownloadRequests.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Solicitud SAT Descarga Masiva registrada en BD: RequestSatId={RequestSatId}, CompanyId={CompanyId}",
            entity.RequestSatId,
            companyId);

        return Result<SatDownloadRequestDto>.Success(MapDto(entity));
    }

    public async Task<Result<SatDownloadRequestDto>> VerifyAndSyncAsync(
        int companyId,
        int downloadRequestId,
        SatFielCredentials credentials,
        string executedBy,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SatDownloadRequestDto>.Failure("Empresa inválida para verificación SAT.", "INVALID_TENANT_ID");

        var entity = await _dbContext.SatDownloadRequests
            .FirstOrDefaultAsync(r => r.Id == downloadRequestId && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (entity == null)
            return Result<SatDownloadRequestDto>.Failure("Solicitud de descarga SAT no encontrada para esta empresa.", "SAT_REQUEST_NOT_FOUND");

        var authRes = await _satClient.AuthenticateAsync(credentials, ct);
        if (authRes.IsFailure)
            return Result<SatDownloadRequestDto>.Failure(authRes.Error!, authRes.ErrorCode);

        var verifyRes = await _satClient.VerifyRequestAsync(credentials, entity.RequestSatId, authRes.Value!.Token, ct);
        if (verifyRes.IsFailure)
            return Result<SatDownloadRequestDto>.Failure(verifyRes.Error!, verifyRes.ErrorCode);

        var v = verifyRes.Value!;
        entity.Status = v.RequestStateLabel;
        entity.SatStatusCode = int.TryParse(v.StatusCode, out var sc) ? sc : v.RequestStateCode;
        entity.SatStatusMessage = v.Message;
        entity.PackagesCount = v.PackageIds.Count;
        entity.PackageIds = v.PackageIds.Count > 0 ? string.Join(",", v.PackageIds) : entity.PackageIds;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(executedBy) ? "SYSTEM" : executedBy.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<SatDownloadRequestDto>.Success(MapDto(entity));
    }

    public async Task<Result<SatMassiveDownloadImportSummaryDto>> DownloadAndImportPackagesAsync(
        int companyId,
        int downloadRequestId,
        SatFielCredentials credentials,
        string executedBy,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SatMassiveDownloadImportSummaryDto>.Failure("Empresa inválida para descarga de paquetes SAT.", "INVALID_TENANT_ID");

        var entity = await _dbContext.SatDownloadRequests
            .FirstOrDefaultAsync(r => r.Id == downloadRequestId && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (entity == null)
            return Result<SatMassiveDownloadImportSummaryDto>.Failure("Solicitud de descarga SAT no encontrada para esta empresa.", "SAT_REQUEST_NOT_FOUND");

        var authRes = await _satClient.AuthenticateAsync(credentials, ct);
        if (authRes.IsFailure)
            return Result<SatMassiveDownloadImportSummaryDto>.Failure(authRes.Error!, authRes.ErrorCode);

        string token = authRes.Value!.Token;
        var packageIds = ParsePackageIds(entity.PackageIds);

        if (packageIds.Count == 0)
        {
            var verifyRes = await _satClient.VerifyRequestAsync(credentials, entity.RequestSatId, token, ct);
            if (verifyRes.IsFailure)
                return Result<SatMassiveDownloadImportSummaryDto>.Failure(verifyRes.Error!, verifyRes.ErrorCode);

            packageIds = verifyRes.Value!.PackageIds.ToList();
            entity.PackagesCount = packageIds.Count;
            entity.PackageIds = packageIds.Count > 0 ? string.Join(",", packageIds) : null;
        }

        if (packageIds.Count == 0)
            return Result<SatMassiveDownloadImportSummaryDto>.Failure("El SAT aún no ha liberado paquetes ZIP para esta solicitud.", "SAT_NO_PACKAGES_READY");

        string actor = string.IsNullOrWhiteSpace(executedBy) ? "SYSTEM" : executedBy.Trim();
        var storageKeys = new List<string>();
        int packagesDownloaded = 0;
        int metadataUpserted = 0;
        int xmlStored = 0;

        foreach (var pkgId in packageIds)
        {
            var dlRes = await _satClient.DownloadPackageAsync(credentials, pkgId, token, ct);
            if (dlRes.IsFailure)
                return Result<SatMassiveDownloadImportSummaryDto>.Failure(dlRes.Error!, dlRes.ErrorCode);

            byte[] zipBytes = dlRes.Value!.ZipBytes;
            string zipKey = $"{companyId}/{entity.RequestSatId}/{pkgId}.zip";
            using (var ms = new MemoryStream(zipBytes, writable: false))
            {
                await _fileStorage.UploadAsync(StorageBucket, zipKey, ms, "application/zip", null, ct);
            }
            storageKeys.Add(zipKey);
            packagesDownloaded++;

            var parsedRes = _packageParser.ParseZipPackage(pkgId, zipBytes);
            if (parsedRes.IsFailure)
                return Result<SatMassiveDownloadImportSummaryDto>.Failure(parsedRes.Error!, parsedRes.ErrorCode);

            var parsed = parsedRes.Value!;
            var allMetadata = parsed.MetadataItems.Concat(parsed.XmlItems.Select(x => x.Metadata)).ToList();
            metadataUpserted += await UpsertMetadataRecordsAsync(companyId, entity.Id, allMetadata, actor, ct);

            foreach (var xmlItem in parsed.XmlItems)
            {
                string xmlKey = $"{companyId}/{entity.RequestSatId}/xml/{xmlItem.Uuid}.xml";
                byte[] xmlBytes = Encoding.UTF8.GetBytes(xmlItem.XmlContent);
                using var xmlStream = new MemoryStream(xmlBytes, writable: false);
                await _fileStorage.UploadAsync(StorageBucket, xmlKey, xmlStream, "application/xml", null, ct);
                storageKeys.Add(xmlKey);
                xmlStored++;
            }
        }

        entity.Status = "DESCARGADA";
        entity.StoragePath = $"{StorageBucket}/{companyId}/{entity.RequestSatId}";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<SatMassiveDownloadImportSummaryDto>.Success(new SatMassiveDownloadImportSummaryDto(
            DownloadRequestId: entity.Id,
            SatRequestId: entity.RequestSatId,
            PackagesDownloaded: packagesDownloaded,
            MetadataRecordsUpserted: metadataUpserted,
            XmlFilesStored: xmlStored,
            StorageKeys: storageKeys,
            FinalStatus: entity.Status));
    }

    private async Task<int> UpsertMetadataRecordsAsync(
        int companyId,
        int downloadRequestId,
        List<MetadataPackageItemDto> items,
        string actor,
        CancellationToken ct)
    {
        if (items.Count == 0)
            return 0;

        var uniqueItems = items
            .Where(i => !string.IsNullOrWhiteSpace(i.Uuid))
            .GroupBy(i => i.Uuid.Trim().ToUpperInvariant(), StringComparer.OrdinalIgnoreCase)
            .Select(g => g.Last())
            .ToList();

        var uuids = uniqueItems.Select(i => i.Uuid.Trim().ToUpperInvariant()).ToList();
        var existingByUuid = await _dbContext.SatMetadataRecords
            .Where(m => m.CompanyId == companyId && uuids.Contains(m.Uuid.ToUpper()))
            .ToDictionaryAsync(m => m.Uuid.ToUpperInvariant(), StringComparer.OrdinalIgnoreCase, ct);

        int count = 0;
        foreach (var item in uniqueItems)
        {
            string normUuid = item.Uuid.Trim().ToUpperInvariant();
            if (existingByUuid.TryGetValue(normUuid, out var existing))
            {
                existing.DownloadRequestId ??= downloadRequestId;
                existing.SatStatus = item.SatStatus;
                existing.CancellationDateUtc = item.CancellationDateUtc;
                existing.CancellationStatus = item.CancellationStatus;
                existing.TotalAmount = item.TotalAmount;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = actor;
            }
            else
            {
                _dbContext.SatMetadataRecords.Add(new SatMetadataRecord
                {
                    CompanyId = companyId,
                    DownloadRequestId = downloadRequestId,
                    Uuid = normUuid,
                    IssuerRfc = item.IssuerRfc.ToUpperInvariant(),
                    IssuerName = item.IssuerName,
                    ReceiverRfc = item.ReceiverRfc.ToUpperInvariant(),
                    ReceiverName = item.ReceiverName,
                    PacRfc = item.PacRfc.ToUpperInvariant(),
                    IssueDateUtc = item.IssueDateUtc,
                    CertificationDateUtc = item.CertificationDateUtc,
                    TotalAmount = item.TotalAmount,
                    VoucherType = item.VoucherType,
                    SatStatus = item.SatStatus,
                    CancellationDateUtc = item.CancellationDateUtc,
                    CancellationStatus = item.CancellationStatus,
                    Currency = item.Currency,
                    Series = item.Series,
                    Folio = item.Folio,
                    CreatedBy = actor,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
            count++;
        }

        await _dbContext.SaveChangesAsync(ct);
        return count;
    }

    private static List<string> ParsePackageIds(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new List<string>();

        return raw.Split([',', ';', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static SatDownloadRequestDto MapDto(SatDownloadRequest r) => new(
        r.Id,
        r.CompanyId,
        r.RequestSatId,
        r.RequestType,
        r.Direction,
        r.StartDateUtc,
        r.EndDateUtc,
        r.IssuerRfc,
        r.ReceiverRfc,
        r.Status,
        r.SatStatusCode,
        r.SatStatusMessage,
        r.PackagesCount,
        r.PackageIds,
        r.CreatedAtUtc,
        r.CreatedBy);
}
