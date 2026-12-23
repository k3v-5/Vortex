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
    // ─── abcNominaReciboUSA.aspx (L362), abcNominaSalarioMinimo.aspx (L363), abcNominaSBCIMSSCANACAR.aspx (L364) ───

    public async Task<Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>> GenerateUsaReceiptsLegacyAsync(
        GenerateUsaReceiptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        int periodId = request.IdPeriodo;
        if (periodId <= 0)
        {
            if (!request.FechaFin.HasValue || request.FechaFin.Value == default)
                return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                    "Ocurrio un error al generar el recibo, por favor contacte a soporte.", "INVALID_PERIOD");

            var endDate = request.FechaFin.Value.Date;
            var existingPeriod = await _context.PayrollCompanyPeriodLegacyRecords
                .AsNoTracking()
                .Where(p => p.CompanyId == request.CompanyId && !p.IsDeleted)
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync(p => p.FechaFin.Date == endDate, ct);

            if (existingPeriod != null)
            {
                periodId = existingPeriod.Id;
            }
            else
            {
                var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
                var created = new PayrollCompanyPeriodLegacyRecord
                {
                    CompanyId = request.CompanyId,
                    TipoPeriodoNombre = "USA",
                    Ejercicio = endDate.Year,
                    Mes = endDate.Month,
                    Periodo = $"USA-{endDate:yyyyMMdd}",
                    FechaInicio = endDate.AddDays(-6),
                    FechaFin = endDate,
                    FechaPago = endDate,
                    CreatedBy = actor
                };
                await _context.PayrollCompanyPeriodLegacyRecords.AddAsync(created, ct);
                await _context.SaveChangesAsync(ct);
                periodId = created.Id;
            }
        }

        return await GenerateReceiptsLegacyAsync(
            "USA",
            new GenerateLegacyReceiptsRequest(request.CompanyId, periodId, request.NoNomina, request.User, false, request.Workers),
            ct);
    }

    public async Task<Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>> ListUsaReceiptsLegacyAsync(
        int companyId, DateTime? fechaFin = null, string? noNomina = null,
        string? operador = null, string? rfc = null, int idCategoria = 0, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (!fechaFin.HasValue)
            return await ListReceiptsLegacyAsync("USA", companyId, 0, noNomina, operador, rfc, 0, idCategoria, 0, 0, ct);

        var targetDate = fechaFin.Value.Date;
        var periodIds = await _context.PayrollCompanyPeriodLegacyRecords
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.FechaFin.Date == targetDate)
            .Select(p => p.Id)
            .ToListAsync(ct);

        if (periodIds.Count == 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Success(Array.Empty<PayrollLegacyReceiptSummaryDto>());

        var all = await ListReceiptsLegacyAsync("USA", companyId, 0, noNomina, operador, rfc, 0, idCategoria, 0, 0, ct);
        if (!all.IsSuccess) return all;

        var filtered = all.Value!.Where(r => periodIds.Contains(r.IdPeriodo)).ToList();
        return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Success(filtered);
    }

    public async Task<Result<IReadOnlyList<PayrollMinimumWageZoneLegacyDto>>> ListMinimumWageZonesLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollMinimumWageZoneLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollMinimumWageZoneLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.FechaInicio)
            .Select(x => ToMinWageDto(x, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollMinimumWageZoneLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollMinimumWageZoneLegacyDto>> GetMinimumWageZoneByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollMinimumWageZoneLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollMinimumWageZoneLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        return entity == null
            ? Result<PayrollMinimumWageZoneLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<PayrollMinimumWageZoneLegacyDto>.Success(ToMinWageDto(entity, null));
    }

    public async Task<Result<PayrollMinimumWageZoneLegacyDto>> SaveMinimumWageZoneLegacyAsync(
        SavePayrollMinimumWageZoneLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollMinimumWageZoneLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.FechaInicio == default || request.ZonaA <= 0m)
            return Result<PayrollMinimumWageZoneLegacyDto>.Failure(
                "No se pudo guardado el registro, por favor contacte a soporte.", "INVALID_MIN_WAGE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollMinimumWageZoneLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollMinimumWageZoneLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (entity == null)
                return Result<PayrollMinimumWageZoneLegacyDto>.Failure("No se pudo guardado el registro, por favor contacte a soporte.", "NOT_FOUND");
        }
        else
        {
            entity = new PayrollMinimumWageZoneLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            await _context.PayrollMinimumWageZoneLegacyRecords.AddAsync(entity, ct);
        }

        entity.FechaInicio = request.FechaInicio.Date;
        entity.ZonaA = request.ZonaA;
        entity.ZonaB = request.ZonaB;
        entity.ZonaC = request.ZonaC;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollMinimumWageZoneLegacyDto>.Success(ToMinWageDto(entity, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteMinimumWageZoneLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollMinimumWageZoneLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    public async Task<Result<IReadOnlyList<PayrollCanacarImssFactorLegacyDto>>> ListCanacarImssFactorsLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollCanacarImssFactorLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollCanacarImssFactorLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.Id)
            .Select(x => new PayrollCanacarImssFactorLegacyDto(
                x.Id, x.CategoriaConductor, x.FactorCotizacion, x.Uma, x.FechaInicioVigencia, x.SbcCalculado, x.IsActive, x.CompanyId))
            .ToListAsync(ct);

        if (items.Count > 0) return Result<IReadOnlyList<PayrollCanacarImssFactorLegacyDto>>.Success(items);

        var uma = await ResolveUmaDailyAsync(companyId, ct);
        var fiscalTariffs = await _context.CanacarSbcAgreementTariffs
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.IsActive && !t.IsDeleted)
            .OrderBy(t => t.OperatorCategoryCode)
            .Select(t => new PayrollCanacarImssFactorLegacyDto(
                t.Id, t.OperatorCategoryName,
                uma > 0m ? Math.Round(t.BaseAgreedSbcDaily / uma, 4, MidpointRounding.AwayFromZero) : 0m,
                uma, t.CreatedAtUtc, t.BaseAgreedSbcDaily, t.IsActive, t.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollCanacarImssFactorLegacyDto>>.Success(fiscalTariffs);
    }

    public async Task<Result<PayrollCanacarImssFactorLegacyDto>> SaveCanacarImssFactorLegacyAsync(
        SavePayrollCanacarImssFactorLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollCanacarImssFactorLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.CategoriaConductor) || request.FactorCotizacion <= 0m)
            return Result<PayrollCanacarImssFactorLegacyDto>.Failure("Categoría y factor de cotización requeridos.", "INVALID_CANACAR");

        decimal uma = request.Uma > 0m ? request.Uma : await ResolveUmaDailyAsync(request.CompanyId, ct);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        PayrollCanacarImssFactorLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollCanacarImssFactorLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (entity == null)
                return Result<PayrollCanacarImssFactorLegacyDto>.Failure("Factor CANACAR no encontrado.", "NOT_FOUND");
        }
        else
        {
            entity = new PayrollCanacarImssFactorLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            await _context.PayrollCanacarImssFactorLegacyRecords.AddAsync(entity, ct);
        }

        entity.CategoriaConductor = request.CategoriaConductor.Trim();
        entity.FactorCotizacion = request.FactorCotizacion;
        entity.Uma = uma;
        entity.FechaInicioVigencia = request.FechaInicioVigencia == default ? DateTime.UtcNow.Date : request.FechaInicioVigencia.Date;
        entity.SbcCalculado = Math.Round(entity.FactorCotizacion * uma, 2, MidpointRounding.AwayFromZero);
        entity.IsActive = request.IsActive;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollCanacarImssFactorLegacyDto>.Success(new PayrollCanacarImssFactorLegacyDto(
            entity.Id, entity.CategoriaConductor, entity.FactorCotizacion, entity.Uma,
            entity.FechaInicioVigencia, entity.SbcCalculado, entity.IsActive, entity.CompanyId));
    }

    private Task<decimal> ResolveUmaDailyAsync(int companyId, CancellationToken ct) =>
        StatutoryReferenceResolver.ResolveUmaDailyAsync(_context, companyId, ct: ct);

    private static PayrollMinimumWageZoneLegacyDto ToMinWageDto(PayrollMinimumWageZoneLegacyRecord x, string? msg) =>
        new(x.Id, x.FechaInicio, x.ZonaA, x.ZonaB, x.ZonaC, x.CompanyId, msg);
}
