using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<IReadOnlyList<AutomaticReportColumnSettingDto>>> ListAutomaticReportColumnsLegacyAsync(
        int companyId,
        int scheduleId,
        string reportType,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AutomaticReportColumnSettingDto>>.Failure("Empresa requerida.");

        var type = string.IsNullOrWhiteSpace(reportType) ? "OPERATIVO" : reportType.Trim().ToUpperInvariant();
        var items = await _dbContext.AutomatedReportColumnSettings.IgnoreQueryFilters().AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.ScheduleId == scheduleId && c.ReportType == type)
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id)
            .Select(c => new AutomaticReportColumnSettingDto(c.Id, c.ReportType, c.ColumnName, c.ColumnAlias, c.DisplayOrder, c.ShowColumn))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AutomaticReportColumnSettingDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<AutomaticReportColumnSettingDto>>> MoveAutomaticReportColumnOrderLegacyAsync(
        int companyId,
        MoveReportColumnOrderRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AutomaticReportColumnSettingDto>>.Failure("Empresa requerida.");

        var target = await _dbContext.AutomatedReportColumnSettings.IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == request.ColumnSettingId, ct);
        if (target is null)
            return Result<IReadOnlyList<AutomaticReportColumnSettingDto>>.Failure("Columna no encontrada.");

        var siblings = await _dbContext.AutomatedReportColumnSettings.IgnoreQueryFilters()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.ScheduleId == target.ScheduleId && c.ReportType == target.ReportType)
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id)
            .ToListAsync(ct);

        var idx = siblings.FindIndex(c => c.Id == target.Id);
        var swapIdx = request.MoveUp ? idx - 1 : idx + 1;
        if (swapIdx >= 0 && swapIdx < siblings.Count)
        {
            var neighbor = siblings[swapIdx];
            (target.DisplayOrder, neighbor.DisplayOrder) = (neighbor.DisplayOrder, target.DisplayOrder);
            var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
            target.UpdatedBy = actor;
            target.UpdatedAtUtc = DateTime.UtcNow;
            neighbor.UpdatedBy = actor;
            neighbor.UpdatedAtUtc = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(ct);
        }

        return await ListAutomaticReportColumnsLegacyAsync(companyId, target.ScheduleId, target.ReportType, ct);
    }

    public async Task<Result<AutomaticReportColumnSettingDto>> UpdateAutomaticReportColumnShowLegacyAsync(
        int companyId,
        UpdateReportColumnShowRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportColumnSettingDto>.Failure("Empresa requerida.");

        var col = await _dbContext.AutomatedReportColumnSettings.IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == request.ColumnSettingId, ct);
        if (col is null)
            return Result<AutomaticReportColumnSettingDto>.Failure("Columna no encontrada.");

        col.ShowColumn = request.ShowColumn;
        col.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        col.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AutomaticReportColumnSettingDto>.Success(
            new AutomaticReportColumnSettingDto(col.Id, col.ReportType, col.ColumnName, col.ColumnAlias, col.DisplayOrder, col.ShowColumn));
    }

    public async Task<Result<AutomaticReportColumnSettingDto>> UpdateAutomaticReportColumnAliasLegacyAsync(
        int companyId,
        UpdateReportColumnAliasRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportColumnSettingDto>.Failure("Empresa requerida.");

        var col = await _dbContext.AutomatedReportColumnSettings.IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == request.ColumnSettingId, ct);
        if (col is null)
            return Result<AutomaticReportColumnSettingDto>.Failure("Columna no encontrada.");

        col.ColumnAlias = request.Alias?.Trim() ?? string.Empty;
        col.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        col.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AutomaticReportColumnSettingDto>.Success(
            new AutomaticReportColumnSettingDto(col.Id, col.ReportType, col.ColumnName, col.ColumnAlias, col.DisplayOrder, col.ShowColumn));
    }

    public async Task<Result<AutomaticReportScheduleLegacyDto>> LinkGenericReportToAutomaticReportLegacyAsync(
        int companyId,
        LinkGenericReportRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Empresa requerida.");

        var schedule = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == request.ScheduleId, ct);
        if (schedule is null)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Reporte automático no encontrado.");

        if (request.GenericReportDefinitionId.HasValue)
        {
            var existsGeneric = await _dbContext.GenericReportDefinitions.IgnoreQueryFilters()
                .AnyAsync(g => !g.IsDeleted && g.CompanyId == companyId && g.Id == request.GenericReportDefinitionId.Value, ct);
            if (!existsGeneric)
                return Result<AutomaticReportScheduleLegacyDto>.Failure("Reporte genérico no encontrado.");
        }

        var ext = await _dbContext.AutomatedReportScheduleLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.AutomatedReportScheduleId == schedule.Id, ct);
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        if (ext is null)
        {
            ext = new AutomatedReportScheduleLegacyExtension
            {
                CompanyId = companyId,
                AutomatedReportScheduleId = schedule.Id,
                VersionTag = "V2",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.AutomatedReportScheduleLegacyExtensions.Add(ext);
        }

        ext.GenericReportDefinitionId = request.GenericReportDefinitionId;
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return await BuildAutomaticReportLegacyDtoAsync(companyId, schedule, "Reporte genérico vinculado correctamente.", ct);
    }

    public async Task<Result<AutomaticReportGenericParamValueDto>> SaveAutomaticReportGenericParamLegacyAsync(
        int companyId,
        SaveGenericReportParamValueRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportGenericParamValueDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.ParameterName))
            return Result<AutomaticReportGenericParamValueDto>.Failure("Nombre de parámetro requerido.");

        var existsSchedule = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
            .AnyAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == request.ScheduleId, ct);
        if (!existsSchedule)
            return Result<AutomaticReportGenericParamValueDto>.Failure("Reporte automático no encontrado.");

        var paramKey = request.ParameterName.Trim();
        var dataType = string.IsNullOrWhiteSpace(request.ParameterType) ? "STRING" : request.ParameterType.Trim().ToUpperInvariant();
        var value = request.ParameterValue?.Trim() ?? string.Empty;

        if (dataType == "DATE" && DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            value = parsedDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        var param = await _dbContext.AutomatedReportFilterParameters.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.ScheduleId == request.ScheduleId
                && p.ParameterKey == paramKey, ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        if (param is null)
        {
            param = new AutomatedReportFilterParameter
            {
                CompanyId = companyId,
                ScheduleId = request.ScheduleId,
                ParameterKey = paramKey,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.AutomatedReportFilterParameters.Add(param);
        }

        param.DataType = dataType;
        param.ParameterValue = value;
        param.Description = "Valor guardado correctamente.";
        param.UpdatedBy = actor;
        param.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AutomaticReportGenericParamValueDto>.Success(
            new AutomaticReportGenericParamValueDto(param.ParameterKey, param.DataType, param.ParameterValue));
    }

    private async Task EnsureDefaultColumnsAsync(int companyId, int scheduleId, string viewType, string actor, CancellationToken ct)
    {
        var hasAny = await _dbContext.AutomatedReportColumnSettings.IgnoreQueryFilters()
            .AnyAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.ScheduleId == scheduleId && c.ReportType == viewType, ct);
        if (hasAny)
            return;

        string[] defaults = ["Folio", "Cliente", "Fecha", "Estatus", "Total"];
        for (var i = 0; i < defaults.Length; i++)
        {
            _dbContext.AutomatedReportColumnSettings.Add(new AutomatedReportColumnSetting
            {
                CompanyId = companyId,
                ScheduleId = scheduleId,
                ReportType = viewType,
                ColumnName = defaults[i],
                ColumnAlias = defaults[i],
                DisplayOrder = i + 1,
                ShowColumn = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            });
        }
    }
}
