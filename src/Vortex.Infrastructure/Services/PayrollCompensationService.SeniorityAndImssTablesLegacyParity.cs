using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    // ─── abcNominaTablaAntiguedad.aspx (L365), abcNominaTablaImssPatron.aspx (L366), abcNominaTablaImssTrabajador.aspx (L367) ───

    public async Task<Result<IReadOnlyList<PayrollSeniorityTableRowLegacyDto>>> ListSeniorityTableLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollSeniorityTableRowLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.SeniorityBenefitMatrices
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.SeniorityYears)
            .ThenBy(x => x.EffectiveDateFrom)
            .Select(x => ToSeniorityDto(x, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollSeniorityTableRowLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollSeniorityTableRowLegacyDto>> GetSeniorityTableRowByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollSeniorityTableRowLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var row = await _context.SeniorityBenefitMatrices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        return row == null
            ? Result<PayrollSeniorityTableRowLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<PayrollSeniorityTableRowLegacyDto>.Success(ToSeniorityDto(row, null));
    }

    public async Task<Result<PayrollSeniorityTableRowLegacyDto>> SaveSeniorityTableRowLegacyAsync(
        SavePayrollSeniorityTableRowLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollSeniorityTableRowLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (!request.FechaInicio.HasValue || request.FechaInicio.Value == default)
            return Result<PayrollSeniorityTableRowLegacyDto>.Failure(
                "No se pudo guardar el registro, Favor de colocar la fecha de inicio del Registro", "INVALID_START_DATE");

        if (request.AntiguedadAnios < 0 || request.DiasVacaciones < 0 || request.DiasAguinaldo < 0 || request.PorcentajePrimaVacacional < 0m)
            return Result<PayrollSeniorityTableRowLegacyDto>.Failure(
                "No se pudo guardar el registro, por favor contacte a soporte.", "INVALID_SENIORITY");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        SeniorityBenefitMatrix? row;
        if (request.Id > 0)
        {
            row = await _context.SeniorityBenefitMatrices
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (row == null)
                return Result<PayrollSeniorityTableRowLegacyDto>.Failure("No se pudo guardar el registro, por favor contacte a soporte.", "NOT_FOUND");
        }
        else
        {
            row = new SeniorityBenefitMatrix { CompanyId = request.CompanyId, CreatedBy = actor, IsProgressive = true };
            await _context.SeniorityBenefitMatrices.AddAsync(row, ct);
        }

        decimal primaFrac = request.PorcentajePrimaVacacional > 1m
            ? request.PorcentajePrimaVacacional / 100m
            : request.PorcentajePrimaVacacional;
        row.SeniorityYears = request.AntiguedadAnios;
        row.VacationDays = request.DiasVacaciones;
        row.VacationPremiumPercentage = request.PorcentajePrimaVacacional;
        row.BonusDays = request.DiasAguinaldo;
        row.IntegrationFactor = Math.Round(1m + (request.DiasAguinaldo + request.DiasVacaciones * primaFrac) / 365m, 6);
        row.EffectiveDateFrom = request.FechaInicio.Value.Date;
        row.EffectiveDateTo = request.FechaFin?.Date;
        row.UpdatedAtUtc = DateTime.UtcNow;
        row.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollSeniorityTableRowLegacyDto>.Success(ToSeniorityDto(row, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteSeniorityTableRowLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var row = await _context.SeniorityBenefitMatrices
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (row == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        row.IsDeleted = true;
        row.DeletedAtUtc = DateTime.UtcNow;
        row.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    public async Task<Result<IReadOnlyList<PayrollImssFeeScheduleLegacyDto>>> ListImssFeeSchedulesLegacyAsync(
        int companyId, string role, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollImssFeeScheduleLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var normalizedRole = NormalizeImssRole(role);
        if (normalizedRole == null)
            return Result<IReadOnlyList<PayrollImssFeeScheduleLegacyDto>>.Failure("Rol IMSS inválido.", "INVALID_ROLE");

        var items = await _context.PayrollImssFeeScheduleLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.ContributorRole == normalizedRole && !x.IsDeleted)
            .OrderByDescending(x => x.Vigencia)
            .Select(x => ToImssScheduleDto(x, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollImssFeeScheduleLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollImssFeeScheduleLegacyDto>> GetImssFeeScheduleByIdLegacyAsync(
        int companyId, string role, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollImssFeeScheduleLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var normalizedRole = NormalizeImssRole(role);
        if (normalizedRole == null)
            return Result<PayrollImssFeeScheduleLegacyDto>.Failure("Rol IMSS inválido.", "INVALID_ROLE");

        var entity = await _context.PayrollImssFeeScheduleLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.ContributorRole == normalizedRole && x.Id == id && !x.IsDeleted, ct);

        return entity == null
            ? Result<PayrollImssFeeScheduleLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<PayrollImssFeeScheduleLegacyDto>.Success(ToImssScheduleDto(entity, null));
    }

    public async Task<Result<PayrollImssFeeScheduleLegacyDto>> SaveImssFeeScheduleLegacyAsync(
        string role, SavePayrollImssFeeScheduleLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollImssFeeScheduleLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var normalizedRole = NormalizeImssRole(role);
        if (normalizedRole == null || request.Vigencia == default)
            return Result<PayrollImssFeeScheduleLegacyDto>.Failure(
                "No se pudo guardado el registro, por favor contacte a soporte.", "INVALID_IMSS_SCHEDULE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollImssFeeScheduleLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollImssFeeScheduleLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.ContributorRole == normalizedRole && x.Id == request.Id && !x.IsDeleted, ct);
            if (entity == null)
                return Result<PayrollImssFeeScheduleLegacyDto>.Failure("No se pudo guardado el registro, por favor contacte a soporte.", "NOT_FOUND");
        }
        else
        {
            entity = new PayrollImssFeeScheduleLegacyRecord
            {
                CompanyId = request.CompanyId,
                ContributorRole = normalizedRole,
                CreatedBy = actor
            };
            await _context.PayrollImssFeeScheduleLegacyRecords.AddAsync(entity, ct);
        }

        entity.Vigencia = request.Vigencia.Date;
        entity.EgEspecieGastosMedicos1 = request.EgEspecieGastosMedicos1;
        entity.EgEspecieFija2 = request.EgEspecieFija2;
        entity.EgEspecieMas3Smdf3 = request.EgEspecieMas3Smdf3;
        entity.EgPrestacionesDinero4 = request.EgPrestacionesDinero4;
        entity.InvalidezYVida5 = request.InvalidezYVida5;
        entity.CesantiaYVejez6 = request.CesantiaYVejez6;
        entity.Guarderias7 = request.Guarderias7;
        entity.Retiro8 = request.Retiro8;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollImssFeeScheduleLegacyDto>.Success(ToImssScheduleDto(entity, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteImssFeeScheduleLegacyAsync(
        int companyId, string role, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var normalizedRole = NormalizeImssRole(role);
        if (normalizedRole == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "INVALID_ROLE");

        var entity = await _context.PayrollImssFeeScheduleLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.ContributorRole == normalizedRole && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    private static string? NormalizeImssRole(string? role) =>
        (role ?? string.Empty).Trim().ToUpperInvariant() switch
        {
            "PATRON" => "PATRON",
            "TRABAJADOR" => "TRABAJADOR",
            _ => null
        };

    private static PayrollSeniorityTableRowLegacyDto ToSeniorityDto(SeniorityBenefitMatrix x, string? msg) =>
        new(x.Id, x.SeniorityYears, x.VacationDays, x.VacationPremiumPercentage, x.BonusDays,
            x.IntegrationFactor, x.EffectiveDateFrom, x.EffectiveDateTo,
            x.UpdatedBy ?? x.CreatedBy, x.UpdatedAtUtc ?? x.CreatedAtUtc, x.CompanyId, msg);

    private static PayrollImssFeeScheduleLegacyDto ToImssScheduleDto(PayrollImssFeeScheduleLegacyRecord x, string? msg) =>
        new(x.Id, x.ContributorRole, x.Vigencia, x.EgEspecieGastosMedicos1, x.EgEspecieFija2,
            x.EgEspecieMas3Smdf3, x.EgPrestacionesDinero4, x.InvalidezYVida5, x.CesantiaYVejez6,
            x.Guarderias7, x.Retiro8, x.CompanyId, msg);
}
