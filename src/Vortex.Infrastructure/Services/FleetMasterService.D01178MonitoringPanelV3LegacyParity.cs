using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<MonitoringPanelV3DashboardLegacyDto>> QueryMonitoringPanelV3DashboardLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MonitoringPanelV3DashboardLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _context.MonitoringPanelV3IndicatorRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId)
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.Id)
            .ToListAsync(ct);

        var timerMs = rows.FirstOrDefault(r => r.TimerRefreshIntervalMs > 0)?.TimerRefreshIntervalMs ?? 30000;

        var cards = rows
            .Where(r => string.Equals(r.SectionType, "PANEL_CARD", StringComparison.OrdinalIgnoreCase))
            .Select(r => new MonitoringPanelV3CardRowLegacyDto(
                r.Id,
                BuildSlot(r.SlotTitle1, r.SlotValue1, "primary-blue"),
                BuildSlot(r.SlotTitle2, r.SlotValue2, "neutral-gray"),
                BuildSlot(r.SlotTitle3, r.SlotValue3, "primary-blue"),
                BuildSlot(r.SlotTitle4, r.SlotValue4, "neutral-gray"),
                r.SortOrder))
            .ToList();

        var summaries = rows
            .Where(r => string.Equals(r.SectionType, "SUMMARY_ROW", StringComparison.OrdinalIgnoreCase))
            .Select(r => new MonitoringPanelV3SummaryRowLegacyDto(
                r.Id,
                r.SummaryCategory,
                r.SummaryCount,
                r.SortOrder))
            .ToList();

        return Result<MonitoringPanelV3DashboardLegacyDto>.Success(
            new MonitoringPanelV3DashboardLegacyDto(timerMs, DateTime.UtcNow, cards, summaries));
    }

    public async Task<Result<MonitoringPanelV3IndicatorRecordDto>> SaveMonitoringPanelV3IndicatorLegacyAsync(
        SaveMonitoringPanelV3IndicatorLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveMonitoringPanelV3IndicatorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<MonitoringPanelV3IndicatorRecordDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var section = request.SectionType.Trim().ToUpperInvariant();
        if (section != "PANEL_CARD" && section != "SUMMARY_ROW")
            return Result<MonitoringPanelV3IndicatorRecordDto>.Failure("SectionType debe ser PANEL_CARD o SUMMARY_ROW.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new MonitoringPanelV3IndicatorRecord
        {
            CompanyId = request.CompanyId,
            SectionType = section,
            SlotTitle1 = (request.SlotTitle1 ?? string.Empty).Trim(),
            SlotValue1 = (request.SlotValue1 ?? string.Empty).Trim(),
            SlotTitle2 = (request.SlotTitle2 ?? string.Empty).Trim(),
            SlotValue2 = (request.SlotValue2 ?? string.Empty).Trim(),
            SlotTitle3 = (request.SlotTitle3 ?? string.Empty).Trim(),
            SlotValue3 = (request.SlotValue3 ?? string.Empty).Trim(),
            SlotTitle4 = (request.SlotTitle4 ?? string.Empty).Trim(),
            SlotValue4 = (request.SlotValue4 ?? string.Empty).Trim(),
            SummaryCategory = (request.SummaryCategory ?? string.Empty).Trim(),
            SummaryCount = request.SummaryCount,
            TimerRefreshIntervalMs = request.TimerRefreshIntervalMs > 0 ? request.TimerRefreshIntervalMs : 30000,
            SortOrder = request.SortOrder,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _context.MonitoringPanelV3IndicatorRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<MonitoringPanelV3IndicatorRecordDto>.Success(new MonitoringPanelV3IndicatorRecordDto(
            entity.Id, entity.CompanyId, entity.SectionType,
            entity.SlotTitle1, entity.SlotValue1,
            entity.SummaryCategory, entity.SummaryCount,
            entity.TimerRefreshIntervalMs, entity.SortOrder));
    }

    private static MonitoringPanelV3SlotDto BuildSlot(string title, string value, string themeTone)
    {
        var visible = !string.IsNullOrWhiteSpace(title);
        var drillDownUrl = visible ? $"pickPanelMonitoreo.aspx?Nombre={Uri.EscapeDataString(title)}" : string.Empty;
        return new MonitoringPanelV3SlotDto(title, value, visible, themeTone, drillDownUrl);
    }
}
