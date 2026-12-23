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
    public async Task<Result<MonitoringPanelDashboardLegacyDto>> QueryMonitoringPanelDashboardLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MonitoringPanelDashboardLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _context.MonitoringPanelIndicatorRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId)
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.Id)
            .ToListAsync(ct);

        var cards = rows
            .Where(r => string.Equals(r.SectionType, "PANEL_CARD", StringComparison.OrdinalIgnoreCase))
            .Select(r => new MonitoringPanelCardRowLegacyDto(
                r.Id,
                r.SlotTitle1,
                r.SlotValue1,
                !string.IsNullOrWhiteSpace(r.SlotTitle1),
                r.SlotTitle2,
                r.SlotValue2,
                !string.IsNullOrWhiteSpace(r.SlotTitle2),
                r.SlotTitle3,
                r.SlotValue3,
                !string.IsNullOrWhiteSpace(r.SlotTitle3),
                r.SlotTitle4,
                r.SlotValue4,
                !string.IsNullOrWhiteSpace(r.SlotTitle4),
                r.SortOrder))
            .ToList();

        var summaries = rows
            .Where(r => string.Equals(r.SectionType, "SUMMARY_ROW", StringComparison.OrdinalIgnoreCase))
            .Select(r => new MonitoringPanelSummaryRowLegacyDto(
                r.Id,
                r.SummaryCategory,
                r.SummaryCount,
                r.SortOrder))
            .ToList();

        return Result<MonitoringPanelDashboardLegacyDto>.Success(
            new MonitoringPanelDashboardLegacyDto(cards, summaries));
    }

    public async Task<Result<MonitoringPanelIndicatorRecordDto>> SaveMonitoringPanelIndicatorLegacyAsync(
        SaveMonitoringPanelIndicatorLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveMonitoringPanelIndicatorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<MonitoringPanelIndicatorRecordDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var section = request.SectionType.Trim().ToUpperInvariant();
        if (section != "PANEL_CARD" && section != "SUMMARY_ROW")
            return Result<MonitoringPanelIndicatorRecordDto>.Failure("SectionType debe ser PANEL_CARD o SUMMARY_ROW.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new MonitoringPanelIndicatorRecord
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
            SortOrder = request.SortOrder,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _context.MonitoringPanelIndicatorRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<MonitoringPanelIndicatorRecordDto>.Success(new MonitoringPanelIndicatorRecordDto(
            entity.Id, entity.CompanyId, entity.SectionType,
            entity.SlotTitle1, entity.SlotValue1,
            entity.SlotTitle2, entity.SlotValue2,
            entity.SlotTitle3, entity.SlotValue3,
            entity.SlotTitle4, entity.SlotValue4,
            entity.SummaryCategory, entity.SummaryCount, entity.SortOrder));
    }
}
