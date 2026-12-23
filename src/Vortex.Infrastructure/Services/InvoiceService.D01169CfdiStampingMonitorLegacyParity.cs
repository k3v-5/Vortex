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

public partial class InvoiceService
{
    public async Task<Result<CfdiPacStampingMonitorSummaryLegacyDto>> QueryCfdiStampingMonitorLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? sealingStatus = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CfdiPacStampingMonitorSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwMonitoreoCfdiTimbrado.aspx.cs defaults window to [Today, Today.AddDays(1)].
        var windowStart = startDateUtc ?? DateTime.UtcNow.Date;
        var windowEnd = endDateUtc ?? DateTime.UtcNow.Date.AddDays(1);
        if (windowStart > windowEnd)
            return Result<CfdiPacStampingMonitorSummaryLegacyDto>.Failure(
                "La fecha inicial no puede ser posterior a la fecha final.",
                "INVALID_DATE_RANGE");

        var query = _context.CfdiPacStampingQueueMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.PacSentAtUtc >= windowStart && x.PacSentAtUtc <= windowEnd);

        if (!string.IsNullOrWhiteSpace(sealingStatus))
        {
            var st = sealingStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.SealingStatus == st);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.TransactionReference.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.VoucherFolio.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.PacCertifierName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var rows = await query.OrderByDescending(x => x.PacSentAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var dtos = rows.Select(MapCfdiMonitorDto).ToList();
        var stamped = dtos.Count(d => d.SealingStatus == "TIMBRADO");
        var errors = dtos.Count(d => d.SealingStatus == "ERROR_PAC");
        var avgLatency = dtos.Count > 0 ? Math.Round((decimal)dtos.Average(d => d.PacLatencyMs), 2) : 0m;

        return Result<CfdiPacStampingMonitorSummaryLegacyDto>.Success(
            new CfdiPacStampingMonitorSummaryLegacyDto(windowStart, windowEnd, dtos.Count, stamped, errors, avgLatency, dtos));
    }

    public async Task<Result<CfdiPacStampingMonitorLegacyDto>> RecordCfdiStampingAttemptLegacyAsync(
        RecordCfdiStampingAttemptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordCfdiStampingAttemptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CfdiPacStampingMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var txRef = request.TransactionReference.Trim().ToUpperInvariant();
        var pacCode = string.IsNullOrWhiteSpace(request.PacResponseCode) ? "200" : request.PacResponseCode.Trim().ToUpperInvariant();
        var derivedStatus = (pacCode == "200" || pacCode == "307")
            ? "TIMBRADO"
            : (!string.IsNullOrWhiteSpace(request.SealingStatus) ? request.SealingStatus.Trim().ToUpperInvariant() : "ERROR_PAC");
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var entity = await _context.CfdiPacStampingQueueMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TransactionReference == txRef, ct);

        if (entity == null)
        {
            entity = new CfdiPacStampingQueueMonitorRecord
            {
                CompanyId = request.CompanyId,
                TransactionReference = txRef,
                VoucherFolio = request.VoucherFolio.Trim().ToUpperInvariant(),
                PacCertifierName = request.PacCertifierName.Trim(),
                PacSentAtUtc = request.PacSentAtUtc ?? DateTime.UtcNow,
                PacLatencyMs = request.PacLatencyMs,
                PacResponseCode = pacCode,
                SealingStatus = derivedStatus,
                ErrorDetail = request.ErrorDetail.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.CfdiPacStampingQueueMonitorRecords.Add(entity);
        }
        else
        {
            entity.VoucherFolio = request.VoucherFolio.Trim().ToUpperInvariant();
            entity.PacCertifierName = request.PacCertifierName.Trim();
            entity.PacSentAtUtc = request.PacSentAtUtc ?? entity.PacSentAtUtc;
            entity.PacLatencyMs = request.PacLatencyMs;
            entity.PacResponseCode = pacCode;
            entity.SealingStatus = derivedStatus;
            entity.ErrorDetail = request.ErrorDetail.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<CfdiPacStampingMonitorLegacyDto>.Success(MapCfdiMonitorDto(entity));
    }

    private static CfdiPacStampingMonitorLegacyDto MapCfdiMonitorDto(CfdiPacStampingQueueMonitorRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.TransactionReference,
            e.VoucherFolio,
            e.PacCertifierName,
            e.PacSentAtUtc,
            e.PacLatencyMs,
            e.PacResponseCode,
            e.SealingStatus,
            e.ErrorDetail);
}
