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

public partial class CommercialChannelsExecutiveService
{
    public async Task<Result<IReadOnlyList<WeeklyCalendarWeekOptionDto>>> GetWeeklyKilometerWeeksLegacyAsync(
        int companyId,
        int? year,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WeeklyCalendarWeekOptionDto>>.Failure("Empresa requerida.");

        var targetYear = year is > 2000 ? year.Value : DateTime.UtcNow.Year;
        var existing = await _dbContext.WeeklyCalendarWeekCatalogs
            .IgnoreQueryFilters()
            .Where(w => w.CompanyId == companyId && w.CalendarYear == targetYear && !w.IsDeleted && w.IsActive)
            .OrderBy(w => w.WeekNumber)
            .ToListAsync(ct);

        if (existing.Count == 0)
        {
            var generated = new List<WeeklyCalendarWeekCatalog>(53);
            int totalWeeks = ISOWeek.GetWeeksInYear(targetYear);
            for (int wk = 1; wk <= totalWeeks; wk++)
            {
                var start = ISOWeek.ToDateTime(targetYear, wk, DayOfWeek.Monday);
                var end = start.AddDays(6);
                generated.Add(new WeeklyCalendarWeekCatalog
                {
                    CompanyId = companyId,
                    CalendarYear = targetYear,
                    WeekNumber = wk,
                    Label = $"Semana {wk:00} ({start:dd/MM/yyyy} - {end:dd/MM/yyyy})",
                    StartDateUtc = DateTime.SpecifyKind(start, DateTimeKind.Utc),
                    EndDateUtc = DateTime.SpecifyKind(end, DateTimeKind.Utc),
                    IsActive = true,
                    CreatedBy = "SYSTEM"
                });
            }

            _dbContext.WeeklyCalendarWeekCatalogs.AddRange(generated);
            await _dbContext.SaveChangesAsync(ct);
            existing = generated;
        }

        var options = existing
            .OrderBy(w => w.WeekNumber)
            .Select(w => new WeeklyCalendarWeekOptionDto(
                w.Id, w.CalendarYear, w.WeekNumber, w.Label, w.StartDateUtc, w.EndDateUtc))
            .ToList();

        return Result<IReadOnlyList<WeeklyCalendarWeekOptionDto>>.Success(options);
    }

    public async Task<Result<IReadOnlyList<WeeklyKilometerLegacyDto>>> ListWeeklyKilometersLegacyAsync(
        int companyId,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WeeklyKilometerLegacyDto>>.Failure("Empresa requerida.");

        var query = from log in _dbContext.WeeklyKilometerLogs.IgnoreQueryFilters()
                    join ext in _dbContext.WeeklyKilometerLegacyExtensions.IgnoreQueryFilters()
                        on log.Id equals ext.WeeklyKilometerLogId into extGroup
                    from ext in extGroup.DefaultIfEmpty()
                    where log.CompanyId == companyId && !log.IsDeleted && (ext == null || !ext.IsDeleted)
                    select new { Log = log, Ext = ext };

        if (startDate.HasValue)
            query = query.Where(x => x.Ext == null || x.Ext.WeekEndDateUtc >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(x => x.Ext == null || x.Ext.WeekStartDateUtc <= endDate.Value);

        var rows = await query
            .OrderByDescending(x => x.Log.CalendarYear)
            .ThenByDescending(x => x.Log.CalendarWeekNumber)
            .ToListAsync(ct);

        var result = rows.Select(r => new WeeklyKilometerLegacyDto(
            r.Log.Id,
            r.Log.CompanyId,
            r.Ext?.WeekCatalogId ?? 0,
            r.Log.CalendarYear,
            r.Log.CalendarWeekNumber,
            r.Ext?.WeekLabel ?? $"Semana {r.Log.CalendarWeekNumber:00}",
            r.Ext?.WeekStartDateUtc ?? DateTime.MinValue,
            r.Ext?.WeekEndDateUtc ?? DateTime.MinValue,
            r.Log.TractorEconomicNumber,
            r.Log.TotalTraveledKm,
            r.Log.RouteCorridor,
            r.Log.Status)).ToList();

        return Result<IReadOnlyList<WeeklyKilometerLegacyDto>>.Success(result);
    }

    public async Task<Result<SaveWeeklyKilometerLegacyResultDto>> SaveWeeklyKilometerLegacyAsync(
        int companyId,
        SaveWeeklyKilometerLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SaveWeeklyKilometerLegacyResultDto>.Failure("Empresa requerida.");

        if (!request.TotalTraveledKm.HasValue || request.TotalTraveledKm.Value <= 0m)
            return Result<SaveWeeklyKilometerLegacyResultDto>.Failure("Favor de capturar los klómetros semanal");

        if (request.WeekCatalogId <= 0)
            return Result<SaveWeeklyKilometerLegacyResultDto>.Failure("Favor de seleccionar la semana");

        var week = await _dbContext.WeeklyCalendarWeekCatalogs.IgnoreQueryFilters()
            .FirstOrDefaultAsync(w => w.Id == request.WeekCatalogId && w.CompanyId == companyId && !w.IsDeleted, ct);
        if (week == null)
            return Result<SaveWeeklyKilometerLegacyResultDto>.Failure("Favor de seleccionar la semana");

        var editingId = request.Id ?? 0;
        var duplicateWeek = await _dbContext.WeeklyKilometerLogs.IgnoreQueryFilters()
            .AnyAsync(l => l.CompanyId == companyId
                        && !l.IsDeleted
                        && l.CalendarYear == week.CalendarYear
                        && l.CalendarWeekNumber == week.WeekNumber
                        && l.Id != editingId, ct);

        if (duplicateWeek)
            return Result<SaveWeeklyKilometerLegacyResultDto>.Failure(
                "No se puede registrar varias veces la misma semana");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        WeeklyKilometerLog? entity = editingId > 0
            ? await _dbContext.WeeklyKilometerLogs.IgnoreQueryFilters()
                .FirstOrDefaultAsync(l => l.Id == editingId && l.CompanyId == companyId && !l.IsDeleted, ct)
            : null;

        if (entity == null)
        {
            entity = new WeeklyKilometerLog
            {
                CompanyId = companyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.WeeklyKilometerLogs.Add(entity);
        }

        entity.CalendarYear = week.CalendarYear;
        entity.CalendarWeekNumber = week.WeekNumber;
        entity.TotalTraveledKm = request.TotalTraveledKm.Value;
        entity.TractorEconomicNumber = !string.IsNullOrWhiteSpace(request.TractorEconomicNumber)
            ? request.TractorEconomicNumber.Trim().ToUpperInvariant()
            : "FLOTA";
        entity.RouteCorridor = !string.IsNullOrWhiteSpace(request.RouteCorridor)
            ? request.RouteCorridor.Trim()
            : "GENERAL";
        entity.Status = "REGISTRADO";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.WeeklyKilometerLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.WeeklyKilometerLogId == entity.Id && x.CompanyId == companyId, ct);
        if (ext == null)
        {
            ext = new WeeklyKilometerLegacyExtension
            {
                CompanyId = companyId,
                WeeklyKilometerLogId = entity.Id,
                CreatedBy = actor
            };
            _dbContext.WeeklyKilometerLegacyExtensions.Add(ext);
        }

        ext.WeekCatalogId = week.Id;
        ext.WeekLabel = week.Label;
        ext.WeekStartDateUtc = week.StartDateUtc;
        ext.WeekEndDateUtc = week.EndDateUtc;
        ext.IsDeleted = false;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var dto = new WeeklyKilometerLegacyDto(
            entity.Id,
            entity.CompanyId,
            ext.WeekCatalogId,
            entity.CalendarYear,
            entity.CalendarWeekNumber,
            ext.WeekLabel,
            ext.WeekStartDateUtc,
            ext.WeekEndDateUtc,
            entity.TractorEconomicNumber,
            entity.TotalTraveledKm,
            entity.RouteCorridor,
            entity.Status);

        return Result<SaveWeeklyKilometerLegacyResultDto>.Success(
            new SaveWeeklyKilometerLegacyResultDto(entity.Id, "Registro guardado", dto));
    }

    public async Task<Result<string>> DeleteWeeklyKilometerLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Ocurrio un error al eliminar el registro.");

        var entity = await _dbContext.WeeklyKilometerLogs.IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == companyId && !l.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Ocurrio un error al eliminar el registro.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        var ext = await _dbContext.WeeklyKilometerLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.WeeklyKilometerLogId == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado");
    }
}
