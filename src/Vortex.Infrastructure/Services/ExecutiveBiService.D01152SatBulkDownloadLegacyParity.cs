using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<List<SatBulkDownloadRequestLegacyDto>>> ListSatBulkDownloadRequestsLegacyAsync(
        int companyId,
        string? taxpayerRfc = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<SatBulkDownloadRequestLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.SatBulkDownloadRequestRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(taxpayerRfc))
            query = query.Where(x => x.TaxpayerRfc == taxpayerRfc.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<SatBulkDownloadRequestLegacyDto>>.Success(rows.Select(MapSatBulkDownloadDto).ToList());
    }

    public async Task<Result<SatBulkDownloadRequestLegacyDto>> SubmitSatBulkDownloadLegacyAsync(
        SubmitSatBulkDownloadLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SubmitSatBulkDownloadLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SatBulkDownloadRequestLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var entity = new SatBulkDownloadRequestRecord
        {
            CompanyId = request.CompanyId,
            SatRequestUuid = Guid.NewGuid().ToString("D").ToUpperInvariant(),
            TaxpayerRfc = request.TaxpayerRfc.Trim().ToUpperInvariant(),
            DownloadType = request.DownloadType.Trim(),
            RequestKind = request.RequestKind.Trim(),
            PeriodStartUtc = request.PeriodStartUtc,
            PeriodEndUtc = request.PeriodEndUtc,
            Status = "SOLICITADA",
            PackageCount = 0,
            CfdiCount = 0,
            ExpiresAtUtc = nowUtc.AddDays(3),
            CreatedAtUtc = nowUtc,
            CreatedBy = request.User.Trim()
        };

        _dbContext.SatBulkDownloadRequestRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<SatBulkDownloadRequestLegacyDto>.Success(MapSatBulkDownloadDto(entity));
    }

    public async Task<Result<SatBulkDownloadRequestLegacyDto>> CompleteSatBulkDownloadLegacyAsync(
        CompleteSatBulkDownloadLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CompleteSatBulkDownloadLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SatBulkDownloadRequestLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.SatBulkDownloadRequestRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RequestId, ct);

        if (entity == null)
            return Result<SatBulkDownloadRequestLegacyDto>.Failure("Solicitud de descarga masiva SAT no encontrada.", "NOT_FOUND");

        var status = request.Status.Trim().ToUpperInvariant();
        if (status == "TERMINADA" && string.IsNullOrWhiteSpace(request.PackageToken))
            return Result<SatBulkDownloadRequestLegacyDto>.Failure("PackageToken es requerido para solicitudes TERMINADA.", "PACKAGE_TOKEN_REQUIRED");

        var nowUtc = DateTime.UtcNow;
        entity.Status = status;
        entity.PackageCount = request.PackageCount;
        entity.CfdiCount = request.CfdiCount;
        entity.PackageToken = string.IsNullOrWhiteSpace(request.PackageToken) ? null : request.PackageToken.Trim();
        entity.ErrorMessage = string.IsNullOrWhiteSpace(request.ErrorMessage) ? null : request.ErrorMessage.Trim();
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<SatBulkDownloadRequestLegacyDto>.Success(MapSatBulkDownloadDto(entity));
    }

    private static SatBulkDownloadRequestLegacyDto MapSatBulkDownloadDto(SatBulkDownloadRequestRecord x) =>
        new(
            x.Id, x.CompanyId, x.SatRequestUuid, x.TaxpayerRfc, x.DownloadType, x.RequestKind,
            x.PeriodStartUtc, x.PeriodEndUtc, x.Status, x.PackageCount, x.CfdiCount,
            x.PackageToken, x.ExpiresAtUtc, x.ErrorMessage);
}
