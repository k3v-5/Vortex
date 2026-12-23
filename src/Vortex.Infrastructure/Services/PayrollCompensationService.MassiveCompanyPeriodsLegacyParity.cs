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
    public async Task<Result<IReadOnlyList<PayrollMassivePeriodTokenLegacyDto>>> ListMassivePeriodTokensLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollMassivePeriodTokenLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var rows = await _context.PayrollCompanyPeriodLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.BatchToken != null && x.BatchToken != string.Empty)
            .Select(x => new
            {
                BatchToken = x.BatchToken!,
                x.Ejercicio,
                x.TipoPeriodoNombre,
                x.FechaInicio,
                x.FechaFin
            })
            .ToListAsync(ct);

        var grouped = rows
            .GroupBy(x => x.BatchToken)
            .Select(g => new PayrollMassivePeriodTokenLegacyDto(
                g.Key,
                companyId,
                g.Count(),
                g.Min(x => x.Ejercicio),
                g.Select(x => x.TipoPeriodoNombre).FirstOrDefault() ?? string.Empty,
                g.Min(x => x.FechaInicio),
                g.Max(x => x.FechaFin)))
            .OrderByDescending(t => t.FechaInicio)
            .ToList();

        return Result<IReadOnlyList<PayrollMassivePeriodTokenLegacyDto>>.Success(grouped);
    }

    public async Task<Result<GenerateMassiveCompanyPeriodsResultDto>> GenerateMassiveCompanyPeriodsLegacyAsync(
        GenerateMassiveCompanyPeriodsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<GenerateMassiveCompanyPeriodsResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (!request.FechaInicio.HasValue || request.FechaInicio.Value == default)
            return Result<GenerateMassiveCompanyPeriodsResultDto>.Failure("Favor De Capturar La Fecha Inicio", "MISSING_START_DATE");

        if (request.EsAguinaldo && string.IsNullOrWhiteSpace(request.TipoCalculoIsr))
            return Result<GenerateMassiveCompanyPeriodsResultDto>.Failure("Debes Seleccionar un tipo de cálculo de ISR", "AGUINALDO_ISR_TYPE_REQUIRED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var baseToken = $"{SanitizeTokenPrefix(actor)}{DateTime.UtcNow:MMddHHmm}";
        bool tokenExists = await _context.PayrollCompanyPeriodLegacyRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.BatchToken == baseToken, ct);
        var token = tokenExists ? $"{baseToken}{DateTime.UtcNow:ssfff}" : baseToken;

        var startCursor = request.FechaInicio.Value.Date;
        int fiscalYear = startCursor.Year;
        var yearEnd = new DateTime(fiscalYear, 12, 31);
        int periodDays = ResolveMassivePeriodDays(request.DiasPeriodo, request.PeriodicidadPago);
        int periodNum = request.PeriodoInicial > 0 ? request.PeriodoInicial : 1;
        int maxCount = request.MaxPeriodos is > 0 ? Math.Min(request.MaxPeriodos.Value, 366) : 366;
        int diasAnio = DateTime.IsLeapYear(fiscalYear) ? 366 : 365;

        var headers = new List<PayrollCompanyPeriodLegacyRecord>();
        while (startCursor <= yearEnd && headers.Count < maxCount)
        {
            var endCursor = startCursor.AddDays(periodDays - 1);
            if (endCursor > yearEnd) endCursor = yearEnd;

            int month = startCursor.Month;
            int bimestre = ((month - 1) / 2) + 1;
            var nextStart = endCursor.AddDays(1);

            headers.Add(new PayrollCompanyPeriodLegacyRecord
            {
                CompanyId = request.CompanyId,
                IdNominaTipoPeriodo = request.IdNominaTipoPeriodo,
                TipoPeriodoNombre = request.TipoPeriodoNombre?.Trim() ?? string.Empty,
                Ejercicio = fiscalYear,
                Mes = month,
                Periodo = periodNum.ToString(),
                FechaInicio = startCursor,
                FechaFin = endCursor,
                FechaPago = endCursor,
                EsInicioMes = startCursor.Month != startCursor.AddDays(-1).Month,
                EsFinMes = nextStart.Month != startCursor.Month || endCursor == yearEnd,
                EsInicioBimestre = headers.Count == 0 && (month % 2 == 1) && startCursor.Day == 1,
                EsFinBimestre = (month % 2 == 0) && (nextStart.Month != month || endCursor == yearEnd),
                EsInicioEjercicio = headers.Count == 0,
                EsFinEjercicio = endCursor >= yearEnd || (headers.Count + 1) >= maxCount,
                Bimestre = bimestre,
                BatchToken = token,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });

            startCursor = nextStart;
            periodNum++;
        }

        await _context.PayrollCompanyPeriodLegacyRecords.AddRangeAsync(headers, ct);
        await _context.SaveChangesAsync(ct);

        var configs = new List<PayrollCompanyPeriodConfigRecord>(headers.Count);
        foreach (var h in headers)
        {
            var cfg = new PayrollCompanyPeriodConfigRecord
            {
                CompanyPeriodId = h.Id,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            ApplyCompanyPeriodConfigFields(cfg, diasAnio, (h.FechaFin - h.FechaInicio).Days + 1, request.EsAguinaldo, request.Asimilado, request.Ptu,
                request.CalculaImpuestos, request.TablaMensual, request.TablaSemanal, request.NoFiscal,
                request.PeriodicidadPago, request.IdTipoPeriocidadPagoSat, request.TipoCalculoIsr,
                request.RentaNetaPtu, request.PorcentajeParticipacionPtu, request.IdTipoNomina, request.NoGeneraProvision);
            configs.Add(cfg);
        }

        await _context.PayrollCompanyPeriodConfigRecords.AddRangeAsync(configs, ct);
        await _context.SaveChangesAsync(ct);

        var dtos = headers.Select((h, i) => MapCompanyPeriodDto(h, configs[i], "OK")).ToList();
        return Result<GenerateMassiveCompanyPeriodsResultDto>.Success(
            new GenerateMassiveCompanyPeriodsResultDto(token, dtos.Count, dtos, "Se han generado los periodos."));
    }

    public async Task<Result<string>> DeleteCompanyPeriodsByTokenLegacyAsync(
        int companyId,
        string token,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var trimmedToken = token?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedToken))
            return Result<string>.Failure("El token es requerido.", "VALIDATION_ERROR");

        var headers = await _context.PayrollCompanyPeriodLegacyRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.BatchToken == trimmedToken)
            .ToListAsync(ct);

        if (headers.Count == 0)
            return Result<string>.Failure("No se encontraron periodos relacionados al Token especificado.", "NOT_FOUND");

        if (headers.Any(h => h.HasActiveReceipts || h.HasAuthorizedOrPaidReceipts))
        {
            return Result<string>.Failure(
                "No se pueden eliminar los periodos del token porque existen recibos relacionados o autorizados/pagados.",
                "RECEIPTS_BLOCKING_DELETE");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var ids = headers.Select(h => h.Id).ToList();

        foreach (var h in headers)
        {
            h.IsDeleted = true;
            h.DeletedAtUtc = now;
            h.DeletedBy = actor;
        }

        var configs = await _context.PayrollCompanyPeriodConfigRecords
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && ids.Contains(c.CompanyPeriodId))
            .ToListAsync(ct);
        foreach (var c in configs)
        {
            c.IsDeleted = true;
            c.DeletedAtUtc = now;
            c.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminaron los Periodos relacionados al Token: " + trimmedToken);
    }

    private static void ApplyCompanyPeriodConfigFields(
        PayrollCompanyPeriodConfigRecord config,
        int diasAnio,
        int diasBimestre,
        bool esAguinaldo,
        bool asimilado,
        bool ptu,
        bool calculaImpuestos,
        bool tablaMensual,
        bool tablaSemanal,
        bool noFiscal,
        string? periodicidadPago,
        int idTipoPeriocidadPagoSat,
        string? tipoCalculoIsr,
        decimal rentaNetaPtu,
        decimal porcentajeParticipacionPtu,
        int idTipoNomina,
        bool noGeneraProvision)
    {
        config.DiasAnio = diasAnio;
        config.DiasBimestre = diasBimestre;
        config.EsAguinaldo = esAguinaldo;
        config.Asimilado = asimilado;
        config.Ptu = ptu;
        config.CalculaImpuestos = calculaImpuestos;
        config.TablaMensual = tablaMensual;
        config.TablaSemanal = tablaSemanal;
        config.NoFiscal = noFiscal;
        config.PeriodicidadPago = periodicidadPago?.Trim();
        config.IdTipoPeriocidadPagoSat = idTipoPeriocidadPagoSat;
        config.TipoCalculoIsr = tipoCalculoIsr?.Trim();
        config.RentaNetaPtu = rentaNetaPtu;
        config.PorcentajeParticipacionPtu = porcentajeParticipacionPtu;
        config.IdTipoNomina = idTipoNomina;
        config.NoGeneraProvision = noGeneraProvision;
    }

    private static int ResolveMassivePeriodDays(int requestedDays, string? periodicidad)
    {
        if (requestedDays > 0) return requestedDays;
        var norm = (periodicidad ?? string.Empty).Trim().ToUpperInvariant();
        if (norm.Contains("QUINCENAL", StringComparison.Ordinal)) return 15;
        if (norm.Contains("CATORCENAL", StringComparison.Ordinal)) return 14;
        if (norm.Contains("DECENAL", StringComparison.Ordinal)) return 10;
        if (norm.Contains("MENSUAL", StringComparison.Ordinal)) return 30;
        return 7;
    }

    private static string SanitizeTokenPrefix(string actor)
    {
        var chars = actor.Where(char.IsLetterOrDigit).ToArray();
        return chars.Length == 0 ? "SYS" : new string(chars).ToUpperInvariant();
    }

    private static PayrollCompanyPeriodLegacyDto MapCompanyPeriodDto(
        PayrollCompanyPeriodLegacyRecord h,
        PayrollCompanyPeriodConfigRecord? c,
        string message) =>
        new(
            h.Id,
            h.CompanyId,
            h.IdNominaTipoPeriodo,
            h.TipoPeriodoNombre,
            h.Ejercicio,
            h.Mes,
            h.Periodo,
            h.FechaInicio,
            h.FechaFin,
            h.FechaPago,
            h.EsInicioMes,
            h.EsFinMes,
            h.EsInicioBimestre,
            h.EsFinBimestre,
            h.EsInicioEjercicio,
            h.EsFinEjercicio,
            h.Bimestre,
            c?.DiasAnio ?? (DateTime.IsLeapYear(h.Ejercicio) ? 366 : 365),
            c?.DiasBimestre ?? 0,
            c?.EsAguinaldo ?? false,
            c?.Asimilado ?? false,
            c?.Ptu ?? false,
            c?.CalculaImpuestos ?? false,
            c?.TablaMensual ?? false,
            c?.TablaSemanal ?? false,
            c?.NoFiscal ?? false,
            c?.PeriodicidadPago,
            c?.IdTipoPeriocidadPagoSat ?? 0,
            c?.TipoCalculoIsr,
            c?.RentaNetaPtu ?? 0m,
            c?.PorcentajeParticipacionPtu ?? 0m,
            c?.IdTipoNomina ?? 0,
            c?.NoGeneraProvision ?? false,
            h.BatchToken,
            !h.HasAuthorizedOrPaidReceipts,
            h.HasActiveReceipts,
            h.HasAuthorizedOrPaidReceipts,
            c?.Estatus ?? "ACTIVO",
            message);
}
