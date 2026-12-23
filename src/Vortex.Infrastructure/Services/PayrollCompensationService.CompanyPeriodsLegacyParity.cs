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
    public async Task<Result<IReadOnlyList<PayrollCatalogLegacyDto>>> ListIndependentPeriodCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollCatalogLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollCatalogDefinitionRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.PeriodoIndependiente)
            .OrderBy(x => x.Codigo)
            .Select(x => new PayrollCatalogLegacyDto(
                x.Id,
                x.CompanyId,
                x.Codigo,
                x.Nombre,
                x.TieneCategorias,
                x.TipoIsr,
                x.Porcentaje,
                x.PeriodoIndependiente,
                x.Timbrar,
                x.EsAsimilado,
                x.IntegraLiquidaciones,
                x.IntegraBitacoras,
                x.TipoAjusteComplemento,
                x.SoloNomina2,
                "OK"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollCatalogLegacyDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<PayrollCompanyPeriodLegacyDto>>> ListCompanyPeriodsLegacyAsync(
        int companyId,
        int? idNominaTipoPeriodo = null,
        int? ejercicio = null,
        string? batchToken = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollCompanyPeriodLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollCompanyPeriodLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (idNominaTipoPeriodo.HasValue && idNominaTipoPeriodo.Value > 0)
            query = query.Where(x => x.IdNominaTipoPeriodo == idNominaTipoPeriodo.Value);

        if (ejercicio.HasValue && ejercicio.Value > 0)
            query = query.Where(x => x.Ejercicio == ejercicio.Value);

        if (!string.IsNullOrWhiteSpace(batchToken))
        {
            var tokenTrim = batchToken.Trim();
            query = query.Where(x => x.BatchToken == tokenTrim);
        }

        var headers = await query
            .OrderByDescending(x => x.Ejercicio)
            .ThenBy(x => x.FechaInicio)
            .ThenBy(x => x.Periodo)
            .ToListAsync(ct);

        var ids = headers.Select(h => h.Id).ToList();
        var configs = ids.Count == 0
            ? new Dictionary<int, PayrollCompanyPeriodConfigRecord>()
            : await _context.PayrollCompanyPeriodConfigRecords
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted && ids.Contains(c.CompanyPeriodId))
                .ToDictionaryAsync(c => c.CompanyPeriodId, ct);

        var list = headers
            .Select(h => MapCompanyPeriodDto(h, configs.GetValueOrDefault(h.Id), "OK"))
            .ToList();

        return Result<IReadOnlyList<PayrollCompanyPeriodLegacyDto>>.Success(list);
    }

    public async Task<Result<PayrollCompanyPeriodLegacyDto>> GetCompanyPeriodByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollCompanyPeriodLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _context.PayrollCompanyPeriodLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (header == null)
            return Result<PayrollCompanyPeriodLegacyDto>.Failure("Periodo de nómina de empresa no encontrado.", "NOT_FOUND");

        var config = await _context.PayrollCompanyPeriodConfigRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyPeriodId == header.Id && c.CompanyId == companyId && !c.IsDeleted, ct);

        return Result<PayrollCompanyPeriodLegacyDto>.Success(MapCompanyPeriodDto(header, config, "OK"));
    }

    public async Task<Result<PayrollCompanyPeriodLegacyDto>> SaveCompanyPeriodLegacyAsync(
        SavePayrollCompanyPeriodLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollCompanyPeriodLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.EsAguinaldo && string.IsNullOrWhiteSpace(request.TipoCalculoIsr))
            return Result<PayrollCompanyPeriodLegacyDto>.Failure("Debes Seleccionar un tipo de cálculo de ISR", "AGUINALDO_ISR_TYPE_REQUIRED");

        if (string.IsNullOrWhiteSpace(request.Periodo))
            return Result<PayrollCompanyPeriodLegacyDto>.Failure("El periodo es requerido.", "VALIDATION_ERROR");

        if (request.FechaFin.Date < request.FechaInicio.Date)
            return Result<PayrollCompanyPeriodLegacyDto>.Failure("La fecha fin no puede ser menor a la fecha inicio.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var ejercicio = request.Ejercicio > 0 ? request.Ejercicio : request.FechaInicio.Year;
        var mes = request.Mes is >= 1 and <= 12 ? request.Mes : request.FechaInicio.Month;
        var bimestre = request.Bimestre > 0 ? request.Bimestre : ((mes - 1) / 2) + 1;
        var diasAnio = request.DiasAnio > 0 ? request.DiasAnio : (DateTime.IsLeapYear(ejercicio) ? 366 : 365);

        PayrollCompanyPeriodLegacyRecord header;
        if (request.Id > 0)
        {
            var existing = await _context.PayrollCompanyPeriodLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<PayrollCompanyPeriodLegacyDto>.Failure("Periodo de nómina de empresa no encontrado.", "NOT_FOUND");

            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            header = existing;
        }
        else
        {
            header = new PayrollCompanyPeriodLegacyRecord
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollCompanyPeriodLegacyRecords.AddAsync(header, ct);
        }

        header.IdNominaTipoPeriodo = request.IdNominaTipoPeriodo;
        header.TipoPeriodoNombre = request.TipoPeriodoNombre?.Trim() ?? string.Empty;
        header.Ejercicio = ejercicio;
        header.Mes = mes;
        header.Periodo = request.Periodo.Trim();
        header.FechaInicio = request.FechaInicio;
        header.FechaFin = request.FechaFin;
        header.FechaPago = request.FechaPago == default ? request.FechaFin : request.FechaPago;
        header.EsInicioMes = request.EsInicioMes;
        header.EsFinMes = request.EsFinMes;
        header.EsInicioBimestre = request.EsInicioBimestre;
        header.EsFinBimestre = request.EsFinBimestre;
        header.EsInicioEjercicio = request.EsInicioEjercicio;
        header.EsFinEjercicio = request.EsFinEjercicio;
        header.Bimestre = bimestre;

        await _context.SaveChangesAsync(ct);

        var config = await _context.PayrollCompanyPeriodConfigRecords
            .FirstOrDefaultAsync(c => c.CompanyPeriodId == header.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);

        if (config == null)
        {
            config = new PayrollCompanyPeriodConfigRecord
            {
                CompanyPeriodId = header.Id,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollCompanyPeriodConfigRecords.AddAsync(config, ct);
        }
        else
        {
            config.UpdatedAtUtc = DateTime.UtcNow;
            config.UpdatedBy = actor;
        }

        ApplyCompanyPeriodConfigFields(config, diasAnio, request.DiasBimestre, request.EsAguinaldo, request.Asimilado, request.Ptu,
            request.CalculaImpuestos, request.TablaMensual, request.TablaSemanal, request.NoFiscal,
            request.PeriodicidadPago, request.IdTipoPeriocidadPagoSat, request.TipoCalculoIsr,
            request.RentaNetaPtu, request.PorcentajeParticipacionPtu, request.IdTipoNomina, request.NoGeneraProvision);

        await _context.SaveChangesAsync(ct);
        return Result<PayrollCompanyPeriodLegacyDto>.Success(MapCompanyPeriodDto(header, config, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteCompanyPeriodLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _context.PayrollCompanyPeriodLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (header == null)
            return Result<string>.Failure("Periodo de nómina de empresa no encontrado.", "NOT_FOUND");

        if (header.HasActiveReceipts)
            return Result<string>.Failure("No se pudo eliminar el periodo porque tiene recibos relacionados.", "PERIOD_HAS_ACTIVE_RECEIPTS");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        header.IsDeleted = true;
        header.DeletedAtUtc = now;
        header.DeletedBy = actor;

        var config = await _context.PayrollCompanyPeriodConfigRecords
            .FirstOrDefaultAsync(c => c.CompanyPeriodId == header.Id && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (config != null)
        {
            config.IsDeleted = true;
            config.DeletedAtUtc = now;
            config.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    public async Task<Result<string>> DeleteCompanyPeriodReceiptsLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _context.PayrollCompanyPeriodLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (header == null)
            return Result<string>.Failure("Periodo de nómina de empresa no encontrado.", "NOT_FOUND");

        if (header.HasAuthorizedOrPaidReceipts)
        {
            return Result<string>.Failure(
                "No se pueden eliminar los recibos, ya que existen recibos autorizados y/o pagados",
                "RECEIPTS_AUTHORIZED_OR_PAID");
        }

        header.HasActiveReceipts = false;
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se ha eliminado el registro.");
    }
}
