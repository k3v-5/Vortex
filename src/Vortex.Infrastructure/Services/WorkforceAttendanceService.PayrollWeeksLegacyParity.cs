using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Paridad 1:1 para <c>abcSemanas.aspx.cs</c>
/// (<c>stp_TiposSemanas_Get_List</c>, <c>sp_ValidarTraslapeFechas_v2</c>, <c>stp_Semanas_Set</c>).
/// </summary>
public partial class WorkforceAttendanceService
{
    private static readonly (int Id, string Code, string Name)[] StandardWeekTypes =
    [
        (1, "SEMANAL", "SEMANAL"),
        (2, "OPERADOR", "OPERADOR"),
        (3, "ADMINISTRATIVO", "ADMINISTRATIVO"),
        (4, "QUINCENAL", "QUINCENAL")
    ];

    public async Task<Result<IReadOnlyList<PayrollWeekTypeOptionLegacyDto>>> ListPayrollWeekTypesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollWeekTypeOptionLegacyDto>>.Failure("Empresa requerida.");

        var dbCatalogs = await _dbContext.PayrollPeriodTypeCatalogLegacyRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.IsActive)
            .OrderBy(t => t.Id)
            .ToListAsync(cancellationToken);

        var options = dbCatalogs
            .Select(c => new PayrollWeekTypeOptionLegacyDto(c.Id, c.Nombre.Trim().ToUpperInvariant(), c.Nombre.Trim()))
            .ToList();

        var customWeekTypes = await _dbContext.PayrollWeekTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderBy(t => t.Id)
            .ToListAsync(cancellationToken);

        foreach (var wt in customWeekTypes)
        {
            var upper = wt.Name.Trim().ToUpperInvariant();
            if (!options.Any(o => o.Name.ToUpperInvariant() == upper))
                options.Add(new PayrollWeekTypeOptionLegacyDto(wt.Id, upper, wt.Name.Trim()));
        }

        var existingNames = options.Select(o => o.Name.ToUpperInvariant()).ToHashSet();
        foreach (var std in StandardWeekTypes)
        {
            if (!existingNames.Contains(std.Name) && options.All(o => o.Id != std.Id))
                options.Add(new PayrollWeekTypeOptionLegacyDto(std.Id, std.Code, std.Name));
        }

        return Result<IReadOnlyList<PayrollWeekTypeOptionLegacyDto>>.Success(options);
    }

    public async Task<Result<IReadOnlyList<PayrollWeekLegacyDto>>> ListPayrollWeeksLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        int? weekTypeId = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollWeekLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.PayrollCalendarWeeks
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId && !w.IsDeleted);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(w => w.FiscalYear == fiscalYear.Value);

        var weeks = await query
            .OrderByDescending(w => w.FiscalYear)
            .ThenByDescending(w => w.WeekNumber)
            .ThenByDescending(w => w.Id)
            .ToListAsync(cancellationToken);

        var ids = weeks.Select(w => w.Id).ToList();
        var exts = await _dbContext.PayrollWeekLegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && ids.Contains(e.PayrollCalendarWeekId))
            .ToDictionaryAsync(e => e.PayrollCalendarWeekId, cancellationToken);

        var filtered = weeks
            .Select(w =>
            {
                exts.TryGetValue(w.Id, out var ext);
                return new { Week = w, Ext = ext };
            })
            .Where(x => !weekTypeId.HasValue || weekTypeId.Value <= 0 || (x.Ext is not null && x.Ext.WeekTypeId == weekTypeId.Value))
            .Select(x => MapPayrollWeekDto(x.Week, x.Ext))
            .ToList();

        return Result<IReadOnlyList<PayrollWeekLegacyDto>>.Success(filtered);
    }

    public async Task<Result<PayrollWeekLegacyDto>> GetPayrollWeekByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<PayrollWeekLegacyDto>.Failure("Empresa requerida.");

        var week = await _dbContext.PayrollCalendarWeeks
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == id && w.CompanyId == companyId && !w.IsDeleted, cancellationToken);
        if (week is null)
            return Result<PayrollWeekLegacyDto>.Failure($"Semana de nomina #{id} no encontrada.");

        var ext = await _dbContext.PayrollWeekLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.PayrollCalendarWeekId == week.Id && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);

        return Result<PayrollWeekLegacyDto>.Success(MapPayrollWeekDto(week, ext));
    }

    public async Task<Result<(string Message, PayrollWeekLegacyDto Data)>> SavePayrollWeekLegacyAsync(
        int companyId,
        SavePayrollWeekLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<(string, PayrollWeekLegacyDto)>.Failure("Empresa requerida.");
        if (request.WeekNumber <= 0)
            return Result<(string, PayrollWeekLegacyDto)>.Failure("Numero de semana debe ser mayor a cero.");
        if (request.PeriodStartDate == default || request.PeriodEndDate == default)
            return Result<(string, PayrollWeekLegacyDto)>.Failure("Fecha inicio y fecha fin requeridas.");

        var startDate = DateTime.SpecifyKind(request.PeriodStartDate.Date, DateTimeKind.Utc);
        var endDate = DateTime.SpecifyKind(request.PeriodEndDate.Date, DateTimeKind.Utc);
        if (endDate < startDate)
            return Result<(string, PayrollWeekLegacyDto)>.Failure("La fecha fin debe ser mayor o igual a la fecha inicio.");

        var (resolvedTypeId, resolvedTypeName) = await ResolveWeekTypeAsync(companyId, request.WeekTypeId, request.WeekTypeName, cancellationToken);
        if (string.IsNullOrWhiteSpace(resolvedTypeName))
            return Result<(string, PayrollWeekLegacyDto)>.Failure("Tipo de semana requerido.");

        var candidateWeeks = await _dbContext.PayrollCalendarWeeks
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId && !w.IsDeleted && w.Id != request.Id)
            .ToListAsync(cancellationToken);

        var candidateIds = candidateWeeks.Select(w => w.Id).ToList();
        var candidateExts = await _dbContext.PayrollWeekLegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && candidateIds.Contains(e.PayrollCalendarWeekId))
            .ToDictionaryAsync(e => e.PayrollCalendarWeekId, cancellationToken);

        var hasOverlap = candidateWeeks.Any(existing =>
        {
            candidateExts.TryGetValue(existing.Id, out var existingExt);
            var sameType = (existingExt is not null && resolvedTypeId > 0 && existingExt.WeekTypeId == resolvedTypeId)
                || string.Equals(existing.WeekType, resolvedTypeName, StringComparison.OrdinalIgnoreCase);

            if (!sameType)
                return false;

            var existingStart = existing.PeriodStartDate.Date;
            var existingEnd = existing.PeriodEndDate.Date;
            return startDate <= existingEnd && endDate >= existingStart;
        });

        if (hasOverlap)
            return Result<(string, PayrollWeekLegacyDto)>.Failure("Las fechas ingresadas se traslapan con otra semana existente para el mismo tipo.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var fiscalYear = request.FiscalYear > 0 ? request.FiscalYear : startDate.Year;
        var calendarMonth = request.CalendarMonth is >= 1 and <= 12 ? request.CalendarMonth.Value : startDate.Month;

        PayrollCalendarWeek? week;
        if (request.Id > 0)
        {
            week = await _dbContext.PayrollCalendarWeeks
                .FirstOrDefaultAsync(w => w.Id == request.Id && w.CompanyId == companyId && !w.IsDeleted, cancellationToken);
            if (week is null)
                return Result<(string, PayrollWeekLegacyDto)>.Failure($"Semana de nomina #{request.Id} no encontrada.");

            week.UpdatedAtUtc = now;
            week.UpdatedBy = normalizedUser;
        }
        else
        {
            week = new PayrollCalendarWeek
            {
                CompanyId = companyId,
                CreatedAtUtc = now,
                CreatedBy = normalizedUser
            };
            _dbContext.PayrollCalendarWeeks.Add(week);
        }

        week.WeekNumber = request.WeekNumber;
        week.FiscalYear = fiscalYear;
        week.CalendarMonth = calendarMonth;
        week.PeriodStartDate = startDate;
        week.PeriodEndDate = endDate;
        week.WeekType = resolvedTypeName;
        week.IsClosedForPayroll = request.IsClosedForPayroll;
        week.Notes = request.Notes?.Trim() ?? string.Empty;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = await _dbContext.PayrollWeekLegacyExtensions
            .FirstOrDefaultAsync(e => e.PayrollCalendarWeekId == week.Id && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);

        if (ext is null)
        {
            ext = new PayrollWeekLegacyExtension
            {
                CompanyId = companyId,
                PayrollCalendarWeekId = week.Id,
                CreatedAtUtc = now,
                CreatedBy = normalizedUser
            };
            _dbContext.PayrollWeekLegacyExtensions.Add(ext);
        }
        else
        {
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = normalizedUser;
        }

        ext.WeekTypeId = resolvedTypeId;
        ext.WeekTypeName = resolvedTypeName;
        ext.LegacyStatus = "ACTIVO";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<(string, PayrollWeekLegacyDto)>.Success(("Registro guardado correctamente", MapPayrollWeekDto(week, ext)));
    }

    public async Task<Result<string>> DeletePayrollWeekLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var week = await _dbContext.PayrollCalendarWeeks
            .FirstOrDefaultAsync(w => w.Id == id && w.CompanyId == companyId && !w.IsDeleted, cancellationToken);
        if (week is null)
            return Result<string>.Failure($"Semana de nomina #{id} no encontrada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        week.IsDeleted = true;
        week.DeletedAtUtc = now;
        week.DeletedBy = normalizedUser;
        week.UpdatedAtUtc = now;
        week.UpdatedBy = normalizedUser;

        var ext = await _dbContext.PayrollWeekLegacyExtensions
            .FirstOrDefaultAsync(e => e.PayrollCalendarWeekId == id && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);
        if (ext is not null)
        {
            ext.LegacyStatus = "ELIMINADO";
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = normalizedUser;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Registro eliminado correctamente");
    }

    private async Task<(int WeekTypeId, string WeekTypeName)> ResolveWeekTypeAsync(
        int companyId,
        int weekTypeId,
        string? weekTypeName,
        CancellationToken ct)
    {
        var name = weekTypeName?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(name))
            return (weekTypeId > 0 ? weekTypeId : ResolveCanonicalWeekTypeId(name), name);

        if (weekTypeId <= 0)
            return (0, string.Empty);

        var optionsResult = await ListPayrollWeekTypesLegacyAsync(companyId, ct);
        var found = optionsResult.Value?.FirstOrDefault(o => o.Id == weekTypeId);
        return found is not null ? (found.Id, found.Name.ToUpperInvariant()) : (weekTypeId, string.Empty);
    }

    private static int ResolveCanonicalWeekTypeId(string upperName)
    {
        var match = StandardWeekTypes.FirstOrDefault(s => s.Name == upperName);
        return match.Id > 0 ? match.Id : 1;
    }

    private static PayrollWeekLegacyDto MapPayrollWeekDto(PayrollCalendarWeek week, PayrollWeekLegacyExtension? ext) => new(
        week.Id,
        week.CompanyId,
        week.WeekNumber,
        week.FiscalYear,
        week.CalendarMonth,
        week.PeriodStartDate,
        week.PeriodEndDate,
        ext?.WeekTypeId ?? ResolveCanonicalWeekTypeId(week.WeekType.ToUpperInvariant()),
        ext?.WeekTypeName ?? week.WeekType,
        week.IsClosedForPayroll,
        week.Notes,
        ext?.LegacyStatus ?? "ACTIVO",
        week.CreatedAtUtc);
}
