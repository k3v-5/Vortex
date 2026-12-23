using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<List<ApiFileDownloadQueueLegacyDto>>> ListApiFileDownloadQueueLegacyAsync(
        int companyId,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ApiFileDownloadQueueLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ApiFileDownloadQueueRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.RequestedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<ApiFileDownloadQueueLegacyDto>>.Success(rows.Select(MapApiFileDownloadDto).ToList());
    }

    public async Task<Result<ApiFileDownloadQueueLegacyDto>> QueueApiFileDownloadLegacyAsync(
        QueueApiFileDownloadLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new QueueApiFileDownloadLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ApiFileDownloadQueueLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var token = request.RequestToken.Trim();
        var actor = request.User.Trim();

        var entity = await _dbContext.ApiFileDownloadQueueRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.RequestToken == token, ct);

        if (entity == null)
        {
            entity = new ApiFileDownloadQueueRecord
            {
                CompanyId = request.CompanyId,
                RequestToken = token,
                SourceModule = request.SourceModule.Trim(),
                RequestUser = string.IsNullOrWhiteSpace(request.RequestUser) ? actor : request.RequestUser.Trim(),
                RequestedAtUtc = nowUtc,
                ExpiresAtUtc = nowUtc.AddDays(3),
                Status = request.MarkImmediatelyAvailable ? "COMPLETADO" : "EN_PROCESO",
                IsFileAvailable = request.MarkImmediatelyAvailable,
                TargetBaseUrl = request.TargetBaseUrl.Trim().TrimEnd('/'),
                TenantVaultCode = request.TenantVaultCode.Trim(),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.ApiFileDownloadQueueRecords.Add(entity);
        }
        else
        {
            entity.Status = request.MarkImmediatelyAvailable ? "COMPLETADO" : "EN_PROCESO";
            entity.IsFileAvailable = request.MarkImmediatelyAvailable;
            entity.TargetBaseUrl = request.TargetBaseUrl.Trim().TrimEnd('/');
            entity.TenantVaultCode = request.TenantVaultCode.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ApiFileDownloadQueueLegacyDto>.Success(MapApiFileDownloadDto(entity));
    }

    private static ApiFileDownloadQueueLegacyDto MapApiFileDownloadDto(ApiFileDownloadQueueRecord x)
    {
        // Exact parity with APIFiles.DownloaderRequestURL(tokenSolicitud) (APIFiles.cs L434-441)
        string? downloadUrl = null;
        if (x.IsFileAvailable)
        {
            var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(x.RequestToken + x.TenantVaultCode));
            downloadUrl = $"{x.TargetBaseUrl.TrimEnd('/')}/api/downloader/{payload}";
        }

        return new ApiFileDownloadQueueLegacyDto(
            x.Id, x.CompanyId, x.RequestToken, x.SourceModule, x.RequestUser,
            x.RequestedAtUtc, x.ExpiresAtUtc, x.Status, x.IsFileAvailable, downloadUrl);
    }
}
