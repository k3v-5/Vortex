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
    // ─── abcNominaReciboPtu.aspx (L361), abcNominaReciboEditarPTU.aspx (L356) & abcNominaReciboExtraordinario.aspx (L357) ───

    public async Task<Result<PayrollPtuPeriodSummaryLegacyDto>> GetPtuInformationLegacyAsync(
        int companyId,
        int idPeriodo,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollPtuPeriodSummaryLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var summary = await _context.PayrollPtuPeriodSummaryRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.IdPeriodo == idPeriodo && !x.IsDeleted, ct);

        if (summary == null)
            return Result<PayrollPtuPeriodSummaryLegacyDto>.Failure(
                "No se encontró el recibo por favor contacte a soporte", "NOT_FOUND");

        return Result<PayrollPtuPeriodSummaryLegacyDto>.Success(ToPtuSummaryDto(summary));
    }

    public async Task<Result<PayrollPtuPeriodSummaryLegacyDto>> UpsertPtuInformationLegacyAsync(
        SavePayrollPtuPeriodSummaryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollPtuPeriodSummaryLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdPeriodo <= 0 || request.RentaNetaPTU < 0m || request.PorcentajeParticipacionPtuOrZero() < 0m)
            return Result<PayrollPtuPeriodSummaryLegacyDto>.Failure(
                "Ocurrio un error al obtener la informacion del recibo", "INVALID_PTU_INFO");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var summary = await _context.PayrollPtuPeriodSummaryRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.IdPeriodo == request.IdPeriodo && !x.IsDeleted, ct);

        if (summary == null)
        {
            summary = new PayrollPtuPeriodSummaryRecord
            {
                CompanyId = request.CompanyId,
                IdPeriodo = request.IdPeriodo,
                FiscalYear = request.FiscalYear > 0 ? request.FiscalYear : DateTime.UtcNow.Year,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollPtuPeriodSummaryRecords.AddAsync(summary, ct);
        }

        decimal montoParticipacion = Math.Round(request.RentaNetaPTU * (request.PorcentajeParticipacionPTU / 100m), 2);
        decimal halfPool = montoParticipacion / 2m;
        decimal factorIngresos = request.TotalRemuneracionPagada > 0m
            ? Math.Round(halfPool / request.TotalRemuneracionPagada, 8)
            : 0m;
        decimal factorDias = request.TotalDiasTrabajados > 0m
            ? Math.Round(halfPool / request.TotalDiasTrabajados, 8)
            : 0m;

        summary.FiscalYear = request.FiscalYear > 0 ? request.FiscalYear : summary.FiscalYear;
        summary.RentaNetaPtu = request.RentaNetaPTU;
        summary.PorcentajeParticipacionPtu = request.PorcentajeParticipacionPTU;
        summary.MontoParticipacion = montoParticipacion;
        summary.TotalRemuneracionPagada = request.TotalRemuneracionPagada;
        summary.TotalDiasTrabajados = request.TotalDiasTrabajados;
        summary.FactorIngresos = factorIngresos;
        summary.FactorDias = factorDias;
        summary.Observaciones = (request.Observaciones ?? string.Empty).Trim();
        summary.UpdatedAtUtc = DateTime.UtcNow;
        summary.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollPtuPeriodSummaryLegacyDto>.Success(ToPtuSummaryDto(summary));
    }

    public async Task<Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>> GeneratePtuReceiptsLegacyAsync(
        GeneratePayrollPtuReceiptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdPeriodo <= 0 || request.Workers == null || request.Workers.Count == 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "No se pudo generar el recibo, por favor contacte a soporte.", "NO_WORKERS");

        var summary = await _context.PayrollPtuPeriodSummaryRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.IdPeriodo == request.IdPeriodo && !x.IsDeleted, ct);

        if (summary == null)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "No se encontró el recibo por favor contacte a soporte", "PTU_INFO_NOT_FOUND");

        var noNominaFilter = request.NoNomina?.Trim();
        bool alreadyAuthorized = await _context.PayrollReceiptLegacyHeaderRecords
            .AsNoTracking()
            .AnyAsync(r => r.CompanyId == request.CompanyId
                && r.IdPeriodo == request.IdPeriodo
                && r.ReceiptKind == "PTU"
                && !r.IsDeleted
                && r.IsAutorizado
                && (string.IsNullOrEmpty(noNominaFilter) || r.NoNomina == noNominaFilter), ct);

        if (alreadyAuthorized)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "Los Recibos de este periodo se encuentran autorizados, Favor de desautorizarlos para poder regenerar",
                "PERIOD_AUTHORIZED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var drafts = await _context.PayrollReceiptLegacyHeaderRecords
            .Where(r => r.CompanyId == request.CompanyId
                && r.IdPeriodo == request.IdPeriodo
                && r.ReceiptKind == "PTU"
                && !r.IsDeleted
                && !r.IsAutorizado
                && (string.IsNullOrEmpty(noNominaFilter) || r.NoNomina == noNominaFilter))
            .ToListAsync(ct);

        foreach (var old in drafts)
        {
            old.IsDeleted = true;
            old.DeletedAtUtc = DateTime.UtcNow;
            old.DeletedBy = actor;
        }
        await _context.SaveChangesAsync(ct);

        foreach (var w in request.Workers)
        {
            decimal ptuIngresos = Math.Round(w.RemuneracionAnualDevengada * summary.FactorIngresos, 2);
            decimal ptuDias = Math.Round(w.DiasTrabajadosAnio * summary.FactorDias, 2);
            decimal rawTotal = ptuIngresos + ptuDias;

            decimal appliedCap = Math.Max(w.TopeTresMesesSalario, w.TopePromedioTresAnios);
            decimal finalPtu = appliedCap > 0m ? Math.Min(rawTotal, appliedCap) : rawTotal;

            var header = new PayrollReceiptLegacyHeaderRecord
            {
                CompanyId = request.CompanyId,
                ReceiptKind = "PTU",
                IdPeriodo = request.IdPeriodo,
                NoNomina = string.IsNullOrWhiteSpace(w.NoNomina) ? (noNominaFilter ?? string.Empty) : w.NoNomina.Trim(),
                IdTrabajador = w.IdTrabajador,
                Trabajador = w.Trabajador.Trim(),
                TrabajadorRfc = w.TrabajadorRfc.Trim(),
                Nss = w.Nss.Trim(),
                FechaIngreso = DateTime.UtcNow.Date,
                Contrato = w.Contrato.Trim(),
                TipoJornada = "DIURNA",
                IdNomina = w.IdNomina,
                IdCategoria = w.IdCategoria,
                IdBase = w.IdBase,
                Sdi = w.Sdi,
                SalarioBaseCotApar = w.SalarioBaseCotApar,
                DiasPeriodo = (int)Math.Round(w.DiasTrabajadosAnio),
                DiasTrabajados = (int)Math.Round(w.DiasTrabajadosAnio),
                IsAutorizado = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollReceiptLegacyHeaderRecords.AddAsync(header, ct);
            await _context.SaveChangesAsync(ct);

            var lines = new List<PayrollReceiptLegacyConceptLineRecord>
            {
                new()
                {
                    CompanyId = request.CompanyId,
                    ReceiptId = header.Id,
                    LineType = "P",
                    IdConcepto = 10,
                    ConceptoNombre = "PTU (Participación de Utilidades)",
                    Importe = finalPtu,
                    ImporteGravado = finalPtu,
                    ImporteExento = 0m,
                    CreatedBy = actor
                }
            };

            if (w.IsrRetenido > 0m)
            {
                lines.Add(new PayrollReceiptLegacyConceptLineRecord
                {
                    CompanyId = request.CompanyId,
                    ReceiptId = header.Id,
                    LineType = "D",
                    IdConcepto = 2,
                    ConceptoNombre = "ISR Retenido PTU",
                    Importe = w.IsrRetenido,
                    ImporteGravado = w.IsrRetenido,
                    ImporteExento = 0m,
                    CreatedBy = actor
                });
            }

            if (w.OtrasDeducciones > 0m)
            {
                lines.Add(new PayrollReceiptLegacyConceptLineRecord
                {
                    CompanyId = request.CompanyId,
                    ReceiptId = header.Id,
                    LineType = "D",
                    IdConcepto = 20,
                    ConceptoNombre = "Otras Deducciones PTU",
                    Importe = w.OtrasDeducciones,
                    ImporteGravado = w.OtrasDeducciones,
                    ImporteExento = 0m,
                    CreatedBy = actor
                });
            }

            await _context.PayrollReceiptLegacyConceptLineRecords.AddRangeAsync(lines, ct);
            await _context.SaveChangesAsync(ct);
        }

        return await ListReceiptsLegacyAsync("PTU", request.CompanyId, request.IdPeriodo, noNominaFilter, null, null, 0, 0, 0, 0, ct);
    }

    public async Task<Result<IReadOnlyList<PayrollAbsenceTypeOptionDto>>> ListAbsenceTypesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollAbsenceTypeOptionDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.DriverAbsenceTypeCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.Status == "ACTIVO" && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Select(x => new PayrollAbsenceTypeOptionDto(x.Id, x.Code, x.Name, x.PaidDayPercentage > 0 || x.DiscountMode == "CON_GOCE"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollAbsenceTypeOptionDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>> RegenerateExtraordinaryReceiptsLegacyAsync(
        RegenerateExtraordinaryReceiptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdPeriodo <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "Ocurrio un error al generar el recibo, por favor contacte a soporte.", "INVALID_PERIOD");

        if (request.Workers != null && request.Workers.Count > 0)
        {
            return await GenerateReceiptsLegacyAsync(
                "EXTRAORDINARIO",
                new GenerateLegacyReceiptsRequest(request.CompanyId, request.IdPeriodo, request.NoNomina, request.User, false, request.Workers),
                ct);
        }

        var noNominaFilter = request.NoNomina?.Trim();
        var drafts = await _context.PayrollReceiptLegacyHeaderRecords
            .Where(r => r.CompanyId == request.CompanyId
                && r.IdPeriodo == request.IdPeriodo
                && r.ReceiptKind == "EXTRAORDINARIO"
                && !r.IsDeleted
                && !r.IsAutorizado
                && (string.IsNullOrEmpty(noNominaFilter) || r.NoNomina == noNominaFilter))
            .ToListAsync(ct);

        if (drafts.Count == 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "No se encontraron recibos extraordinarios pendientes por regenerar en el periodo.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var draft in drafts)
        {
            if (request.AjustePercepcionExtra > 0m)
            {
                await _context.PayrollReceiptLegacyConceptLineRecords.AddAsync(new PayrollReceiptLegacyConceptLineRecord
                {
                    CompanyId = request.CompanyId,
                    ReceiptId = draft.Id,
                    LineType = "P",
                    IdConcepto = 50,
                    ConceptoNombre = "Percepción Extraordinaria Regenerada",
                    Importe = request.AjustePercepcionExtra,
                    ImporteGravado = request.AjustePercepcionExtra,
                    ImporteExento = 0m,
                    CreatedBy = actor
                }, ct);
            }

            if (request.AjusteDeduccionExtra > 0m)
            {
                await _context.PayrollReceiptLegacyConceptLineRecords.AddAsync(new PayrollReceiptLegacyConceptLineRecord
                {
                    CompanyId = request.CompanyId,
                    ReceiptId = draft.Id,
                    LineType = "D",
                    IdConcepto = 51,
                    ConceptoNombre = "Deducción Extraordinaria Regenerada",
                    Importe = request.AjusteDeduccionExtra,
                    ImporteGravado = request.AjusteDeduccionExtra,
                    ImporteExento = 0m,
                    CreatedBy = actor
                }, ct);
            }

            draft.UpdatedAtUtc = DateTime.UtcNow;
            draft.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return await ListReceiptsLegacyAsync("EXTRAORDINARIO", request.CompanyId, request.IdPeriodo, noNominaFilter, null, null, 0, 0, 0, 0, ct);
    }

    private static PayrollPtuPeriodSummaryLegacyDto ToPtuSummaryDto(PayrollPtuPeriodSummaryRecord s) =>
        new(s.Id, s.IdPeriodo, s.FiscalYear, s.RentaNetaPtu, s.PorcentajeParticipacionPtu, s.MontoParticipacion,
            s.TotalRemuneracionPagada, s.TotalDiasTrabajados, s.FactorIngresos, s.FactorDias, s.IsAutorizado, s.Observaciones, s.CompanyId);
}

internal static class PtuRequestExtensions
{
    internal static decimal PorcentajeParticipacionPtuOrZero(this SavePayrollPtuPeriodSummaryLegacyRequest request)
        => request.PorcentajeParticipacionPTU;
}
