using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.ScreenControl;

public sealed class TenantCopilotQuotaService : ITenantCopilotQuotaService
{
    private readonly VortexDbContext _db;

    public TenantCopilotQuotaService(VortexDbContext db)
    {
        _db = db;
    }

    public async Task<Result<TenantCopilotQuotaDto>> GetQuotaAsync(int companyId, CancellationToken ct = default)
    {
        var row = await GetOrCreateRowAsync(companyId, ct);
        RolloverPeriods(row, DateTime.UtcNow);
        await _db.SaveChangesAsync(ct);
        return Result<TenantCopilotQuotaDto>.Success(MapDto(row));
    }

    public async Task<Result<TenantCopilotQuotaDto>> UpsertQuotaAsync(
        int companyId,
        UpsertTenantCopilotQuotaRequest request,
        string actorUsername,
        CancellationToken ct = default)
    {
        if (request.MonthlyTokenLimit < 1_000 || request.DailyRequestLimit < 10)
        {
            return Result<TenantCopilotQuotaDto>.Failure(
                "Los límites mínimos son 1,000 tokens mensuales y 10 solicitudes diarias.",
                "VALIDATION_ERROR");
        }

        var row = await GetOrCreateRowAsync(companyId, ct);
        RolloverPeriods(row, DateTime.UtcNow);
        row.MonthlyTokenLimit = request.MonthlyTokenLimit;
        row.DailyRequestLimit = request.DailyRequestLimit;
        row.AlertThresholdPercent = Math.Clamp(request.AlertThresholdPercent, 10, 100);
        row.BlockOnQuotaExceeded = request.BlockOnQuotaExceeded;
        row.UpdatedBy = actorUsername;

        await _db.SaveChangesAsync(ct);
        return Result<TenantCopilotQuotaDto>.Success(MapDto(row));
    }

    public async Task<Result<TenantCopilotQuotaDto>> ConsumeUsageAsync(
        int companyId,
        int estimatedTokens,
        bool enforceLimit,
        CancellationToken ct = default)
    {
        var row = await GetOrCreateRowAsync(companyId, ct);
        RolloverPeriods(row, DateTime.UtcNow);

        int safeTokens = Math.Max(1, estimatedTokens);
        bool exceedsTokens = row.MonthlyTokensUsed + safeTokens > row.MonthlyTokenLimit;
        bool exceedsDaily = row.DailyRequestsUsed + 1 > row.DailyRequestLimit;

        if (enforceLimit && row.BlockOnQuotaExceeded && (exceedsTokens || exceedsDaily))
        {
            await _db.SaveChangesAsync(ct);
            return Result<TenantCopilotQuotaDto>.Failure(
                $"Cuota de IA excedida para la empresa #{companyId} ({row.MonthlyTokensUsed}/{row.MonthlyTokenLimit} tokens, {row.DailyRequestsUsed}/{row.DailyRequestLimit} reqs/día).",
                "QUOTA_EXCEEDED");
        }

        row.MonthlyTokensUsed += safeTokens;
        row.DailyRequestsUsed += 1;
        await _db.SaveChangesAsync(ct);

        return Result<TenantCopilotQuotaDto>.Success(MapDto(row));
    }

    public async Task<Result<IReadOnlyList<McpToolInvocationAuditDto>>> ListRecentAuditsAsync(
        int companyId,
        int take = 50,
        CancellationToken ct = default)
    {
        int clamped = Math.Clamp(take, 1, 200);
        var items = await _db.McpToolInvocationAudits
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId)
            .OrderByDescending(a => a.InvokedAtUtc)
            .Take(clamped)
            .Select(a => new McpToolInvocationAuditDto(
                a.Id, a.CompanyId, a.UserId, a.Username, a.ToolName, a.ScreenKey,
                a.CallerSensitivityLevel, a.Succeeded, a.ErrorCode,
                a.EstimatedTokens, a.RedactionCount, a.LatencyMs, a.InvokedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<McpToolInvocationAuditDto>>.Success(items);
    }

    private async Task<TenantCopilotQuota> GetOrCreateRowAsync(int companyId, CancellationToken ct)
    {
        var row = await _db.TenantCopilotQuotas
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(q => !q.IsDeleted && q.CompanyId == companyId, ct);

        if (row != null) return row;

        DateTime now = DateTime.UtcNow;
        row = new TenantCopilotQuota
        {
            CompanyId = companyId,
            MonthlyTokenLimit = 500_000,
            DailyRequestLimit = 1_000,
            PeriodYearMonth = now.ToString("yyyy-MM"),
            LastRequestDayUtc = now.ToString("yyyy-MM-dd"),
            AlertThresholdPercent = 80,
            BlockOnQuotaExceeded = true,
            IsActive = true,
            CreatedBy = "SYSTEM"
        };
        await _db.TenantCopilotQuotas.AddAsync(row, ct);
        await _db.SaveChangesAsync(ct);
        return row;
    }

    private static void RolloverPeriods(TenantCopilotQuota row, DateTime utcNow)
    {
        string month = utcNow.ToString("yyyy-MM");
        string day = utcNow.ToString("yyyy-MM-dd");
        if (!string.Equals(row.PeriodYearMonth, month, StringComparison.Ordinal))
        {
            row.PeriodYearMonth = month;
            row.MonthlyTokensUsed = 0;
        }
        if (!string.Equals(row.LastRequestDayUtc, day, StringComparison.Ordinal))
        {
            row.LastRequestDayUtc = day;
            row.DailyRequestsUsed = 0;
        }
    }

    private static TenantCopilotQuotaDto MapDto(TenantCopilotQuota row)
    {
        double tokenPct = row.MonthlyTokenLimit > 0 ? (row.MonthlyTokensUsed * 100.0) / row.MonthlyTokenLimit : 0d;
        double reqPct = row.DailyRequestLimit > 0 ? (row.DailyRequestsUsed * 100.0) / row.DailyRequestLimit : 0d;
        bool isNear = tokenPct >= row.AlertThresholdPercent || reqPct >= row.AlertThresholdPercent;
        bool isExceeded = row.MonthlyTokensUsed >= row.MonthlyTokenLimit || row.DailyRequestsUsed >= row.DailyRequestLimit;

        return new TenantCopilotQuotaDto(
            row.CompanyId,
            row.MonthlyTokenLimit,
            row.MonthlyTokensUsed,
            row.DailyRequestLimit,
            row.DailyRequestsUsed,
            row.PeriodYearMonth,
            row.AlertThresholdPercent,
            row.BlockOnQuotaExceeded,
            isNear,
            isExceeded);
    }
}
