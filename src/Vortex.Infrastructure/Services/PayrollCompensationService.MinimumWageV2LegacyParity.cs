using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Paridad 1:1 para <c>abcSalarioMinimo_v2.aspx.cs</c>
/// (<c>stp_RiesgoTrabajo_List</c>, <c>stp_SalarioMinimo_Select_v3</c>, <c>stp_SalarioMinimo_Insert_v5</c>, <c>stp_SalarioMinimo_Elimina</c>).
/// </summary>
public partial class PayrollCompensationService
{
    public async Task<Result<IReadOnlyList<WorkRiskClassCatalogLegacyDto>>> ListWorkRiskClassesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkRiskClassCatalogLegacyDto>>.Failure("Empresa requerida.");

        var rows = await _context.WorkRiskClassCatalogs
            .AsNoTracking()
            .Where(x => (x.CompanyId == companyId || x.CompanyId == 0) && !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

        var result = rows.Select(x => new WorkRiskClassCatalogLegacyDto(
            x.Id,
            x.CompanyId,
            x.Code,
            x.Name,
            x.DefaultPrimeFactor,
            x.IsActive)).ToList();

        return Result<IReadOnlyList<WorkRiskClassCatalogLegacyDto>>.Success(result);
    }

    public async Task<Result<IReadOnlyList<MinimumWageV2LegacyDto>>> ListMinimumWagesV2LegacyAsync(
        int companyId,
        int? id = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MinimumWageV2LegacyDto>>.Failure("Empresa requerida.");

        var query = _context.MinimumWageScheduleLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (id.HasValue && id.Value > 0)
            query = query.Where(x => x.Id == id.Value);

        var schedules = await query
            .OrderByDescending(x => x.EffectiveDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var ids = schedules.Select(x => x.Id).ToList();
        var extensions = await _context.MinimumWageV2LegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && ids.Contains(e.MinimumWageScheduleId))
            .ToDictionaryAsync(e => e.MinimumWageScheduleId, ct);

        var dtos = schedules.Select(s =>
        {
            extensions.TryGetValue(s.Id, out var ext);
            return MapMinimumWageV2Dto(s, ext);
        }).ToList();

        return Result<IReadOnlyList<MinimumWageV2LegacyDto>>.Success(dtos);
    }

    public async Task<Result<MinimumWageV2SaveResultDto>> SaveMinimumWageV2LegacyAsync(
        int companyId,
        SaveMinimumWageV2LegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MinimumWageV2SaveResultDto>.Failure("Empresa requerida.");
        if (request.EffectiveDate == default)
            return Result<MinimumWageV2SaveResultDto>.Failure("Fecha de vigencia requerida.");
        if (request.DailyAmount <= 0m)
            return Result<MinimumWageV2SaveResultDto>.Failure("Importe de salario minimo debe ser mayor a cero.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var normalizedDate = DateTime.SpecifyKind(request.EffectiveDate.Date, DateTimeKind.Utc);
        int? resolvedRiskId = request.WorkRiskClassId is > 0 ? request.WorkRiskClassId : null;
        string riskClassName = string.Empty;

        if (resolvedRiskId.HasValue)
        {
            var risk = await _context.WorkRiskClassCatalogs
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == resolvedRiskId.Value && (r.CompanyId == companyId || r.CompanyId == 0) && !r.IsDeleted, ct);
            if (risk is null)
                return Result<MinimumWageV2SaveResultDto>.Failure("Clase de riesgo de trabajo no encontrada.");
            riskClassName = risk.Name;
        }

        MinimumWageScheduleLegacyRecord? schedule = null;
        if (request.Id > 0)
        {
            schedule = await _context.MinimumWageScheduleLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (schedule is null)
                return Result<MinimumWageV2SaveResultDto>.Failure($"Salario minimo V2 #{request.Id} no encontrado.");

            schedule.EffectiveDate = normalizedDate;
            schedule.DailyAmount = Math.Round(request.DailyAmount, 4, MidpointRounding.AwayFromZero);
            schedule.UpdatedAtUtc = DateTime.UtcNow;
            schedule.UpdatedBy = normalizedUser;
        }
        else
        {
            schedule = new MinimumWageScheduleLegacyRecord
            {
                CompanyId = companyId,
                EffectiveDate = normalizedDate,
                DailyAmount = Math.Round(request.DailyAmount, 4, MidpointRounding.AwayFromZero),
                Notes = "Salario Minimo V2",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            _context.MinimumWageScheduleLegacyRecords.Add(schedule);
            await _context.SaveChangesAsync(ct);
        }

        var ext = await _context.MinimumWageV2LegacyExtensions
            .FirstOrDefaultAsync(e => e.MinimumWageScheduleId == schedule.Id && e.CompanyId == companyId && !e.IsDeleted, ct);

        if (ext is null)
        {
            ext = new MinimumWageV2LegacyExtension
            {
                CompanyId = companyId,
                MinimumWageScheduleId = schedule.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            _context.MinimumWageV2LegacyExtensions.Add(ext);
        }
        else
        {
            ext.UpdatedAtUtc = DateTime.UtcNow;
            ext.UpdatedBy = normalizedUser;
        }

        ext.DailyUmaAmount = Math.Round(request.DailyUmaAmount, 4, MidpointRounding.AwayFromZero);
        ext.DailyUmiAmount = Math.Round(request.DailyUmiAmount, 4, MidpointRounding.AwayFromZero);
        ext.ProfessionalDailySalaryAmount = Math.Round(request.ProfessionalDailySalaryAmount, 4, MidpointRounding.AwayFromZero);
        ext.WorkRiskClassId = resolvedRiskId;
        ext.WorkRiskClassName = riskClassName;

        await _context.SaveChangesAsync(ct);

        var dto = MapMinimumWageV2Dto(schedule, ext);
        var message = $"El registro <b>{schedule.Id}</b> fue Agregado!.";
        return Result<MinimumWageV2SaveResultDto>.Success(new MinimumWageV2SaveResultDto(schedule.Id, message, dto));
    }

    public async Task<Result<string>> DeleteMinimumWageV2LegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var schedule = await _context.MinimumWageScheduleLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (schedule is null)
            return Result<string>.Failure($"Salario minimo #{id} no encontrado.");

        var now = DateTime.UtcNow;
        schedule.IsActive = false;
        schedule.IsDeleted = true;
        schedule.DeletedAtUtc = now;
        schedule.DeletedBy = normalizedUser;
        schedule.UpdatedAtUtc = now;
        schedule.UpdatedBy = normalizedUser;

        var ext = await _context.MinimumWageV2LegacyExtensions
            .FirstOrDefaultAsync(e => e.MinimumWageScheduleId == id && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = normalizedUser;
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = normalizedUser;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente.");
    }

    private static MinimumWageV2LegacyDto MapMinimumWageV2Dto(
        MinimumWageScheduleLegacyRecord schedule,
        MinimumWageV2LegacyExtension? ext) => new(
        schedule.Id,
        schedule.CompanyId,
        schedule.EffectiveDate,
        schedule.DailyAmount,
        ext?.DailyUmaAmount ?? 0m,
        ext?.DailyUmiAmount ?? 0m,
        ext?.ProfessionalDailySalaryAmount ?? 0m,
        ext?.WorkRiskClassId,
        ext?.WorkRiskClassName ?? string.Empty,
        schedule.IsActive,
        schedule.CreatedAtUtc,
        schedule.CreatedBy);
}
