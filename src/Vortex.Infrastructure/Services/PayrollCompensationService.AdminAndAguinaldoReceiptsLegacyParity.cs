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
    // ─── abcNominaReciboAdministrativo.aspx (L352) & abcNominaReciboAguinaldo.aspx (L353) ───

    public async Task<Result<PayrollDefaultPeriodLegacyDto>> GetDefaultPeriodLegacyAsync(
        int companyId,
        string moduleKey = "ADMINISTRATIVO",
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollDefaultPeriodLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var key = NormalizeModuleKey(moduleKey);
        var pref = await _context.PayrollDefaultPeriodPreferenceRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.ModuleKey == key && !x.IsDeleted, ct);

        if (pref == null)
            return Result<PayrollDefaultPeriodLegacyDto>.Failure("No se encontró un periodo default configurado.", "NOT_FOUND");

        var period = await _context.PayrollCompanyPeriodLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == pref.IdPeriodo && p.CompanyId == companyId && !p.IsDeleted, ct);

        return Result<PayrollDefaultPeriodLegacyDto>.Success(new PayrollDefaultPeriodLegacyDto(
            pref.IdPeriodo,
            period?.Periodo ?? pref.IdPeriodo.ToString(),
            period?.TipoPeriodoNombre ?? string.Empty,
            period?.FechaInicio,
            period?.FechaFin,
            companyId));
    }

    public async Task<Result<PayrollDefaultPeriodLegacyDto>> SetDefaultPeriodLegacyAsync(
        int companyId,
        int idPeriodo,
        string user,
        string moduleKey = "ADMINISTRATIVO",
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollDefaultPeriodLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (idPeriodo <= 0)
            return Result<PayrollDefaultPeriodLegacyDto>.Failure("Debe seleccionar un periodo válido.", "INVALID_PERIOD");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var key = NormalizeModuleKey(moduleKey);

        var pref = await _context.PayrollDefaultPeriodPreferenceRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.ModuleKey == key && !x.IsDeleted, ct);

        if (pref == null)
        {
            pref = new PayrollDefaultPeriodPreferenceRecord
            {
                CompanyId = companyId,
                ModuleKey = key,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollDefaultPeriodPreferenceRecords.AddAsync(pref, ct);
        }

        pref.IdPeriodo = idPeriodo;
        pref.UpdatedAtUtc = DateTime.UtcNow;
        pref.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return await GetDefaultPeriodLegacyAsync(companyId, key, ct);
    }

    public async Task<Result<bool>> CanShowGenerateReceiptButtonLegacyAsync(
        int companyId,
        int idPeriodo,
        string receiptKind = "ADMINISTRATIVO",
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<bool>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (idPeriodo <= 0)
            return Result<bool>.Success(false);

        var kind = NormalizeReceiptKind(receiptKind);
        bool hasAuthorized = await _context.PayrollReceiptLegacyHeaderRecords
            .AsNoTracking()
            .AnyAsync(r => r.CompanyId == companyId && r.IdPeriodo == idPeriodo && r.ReceiptKind == kind && !r.IsDeleted && r.IsAutorizado, ct);

        return Result<bool>.Success(!hasAuthorized);
    }

    public async Task<Result<IReadOnlyList<PayrollCategoryLegacyDto>>> ListCategoriesByPayrollLegacyAsync(
        int companyId,
        int? idNomina = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollCategoryLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollCategoryCatalogLegacyRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (idNomina.HasValue && idNomina.Value > 0)
            query = query.Where(c => c.IdNominaAsociada == idNomina.Value);

        var list = await query
            .OrderBy(c => c.Nombre)
            .Select(c => new PayrollCategoryLegacyDto(
                c.Id, c.Nombre, c.IdNominaAsociada, c.Sdi, c.SueldoSemanal, c.SueldoMensual, c.CompanyId, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollCategoryLegacyDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>> GenerateReceiptsLegacyAsync(
        string receiptKind,
        GenerateLegacyReceiptsRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdPeriodo <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure("Debe seleccionar un periodo.", "MISSING_PERIOD");

        if (request.HasUnauthorizedPeriods)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "No se puede generar la nómina ya que uno o más periodos no están autorizados, favor de autorizarlos para proceder",
                "PERIODS_NOT_AUTHORIZED");

        var kind = NormalizeReceiptKind(receiptKind);
        var noNominaFilter = request.NoNomina?.Trim();

        bool alreadyAuthorized = await _context.PayrollReceiptLegacyHeaderRecords
            .AsNoTracking()
            .AnyAsync(r => r.CompanyId == request.CompanyId
                && r.IdPeriodo == request.IdPeriodo
                && r.ReceiptKind == kind
                && !r.IsDeleted
                && r.IsAutorizado
                && (string.IsNullOrEmpty(noNominaFilter) || r.NoNomina == noNominaFilter), ct);

        if (alreadyAuthorized)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "Los Recibos de este periodo se encuentran autorizados, Favor de desautorizarlos para poder regenerar",
                "PERIOD_AUTHORIZED");

        if (request.Workers == null || request.Workers.Count == 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "No se encontró información de el(los) trabajador(es) para generar. Favor de verificar que el(los) trabajador(es) esten configurados correctamente",
                "NO_WORKERS");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var existingDrafts = await _context.PayrollReceiptLegacyHeaderRecords
            .Where(r => r.CompanyId == request.CompanyId
                && r.IdPeriodo == request.IdPeriodo
                && r.ReceiptKind == kind
                && !r.IsDeleted
                && !r.IsAutorizado
                && (string.IsNullOrEmpty(noNominaFilter) || r.NoNomina == noNominaFilter))
            .ToListAsync(ct);

        foreach (var old in existingDrafts)
        {
            old.IsDeleted = true;
            old.DeletedAtUtc = DateTime.UtcNow;
            old.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);

        var createdHeaders = new List<PayrollReceiptLegacyHeaderRecord>();
        foreach (var w in request.Workers)
        {
            var header = new PayrollReceiptLegacyHeaderRecord
            {
                CompanyId = request.CompanyId,
                ReceiptKind = kind,
                IdPeriodo = request.IdPeriodo,
                NoNomina = string.IsNullOrWhiteSpace(w.NoNomina) ? (noNominaFilter ?? string.Empty) : w.NoNomina.Trim(),
                IdTrabajador = w.IdTrabajador,
                Trabajador = w.Trabajador.Trim(),
                TrabajadorRfc = w.TrabajadorRfc.Trim(),
                Nss = w.Nss.Trim(),
                FechaIngreso = w.FechaIngreso,
                Contrato = w.Contrato.Trim(),
                TipoJornada = string.IsNullOrWhiteSpace(w.TipoJornada) ? "DIURNA" : w.TipoJornada.Trim(),
                IdNomina = w.IdNomina,
                IdCategoria = w.IdCategoria,
                IdBase = w.IdBase,
                IdDepartamento = w.IdDepartamento,
                Sdi = w.Sdi,
                SalarioBaseCotApar = w.SalarioBaseCotApar,
                DiasPeriodo = w.DiasPeriodo,
                DiasTrabajados = w.DiasTrabajados,
                IsAutorizado = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollReceiptLegacyHeaderRecords.AddAsync(header, ct);
            await _context.SaveChangesAsync(ct);
            createdHeaders.Add(header);

            var lines = new List<PayrollReceiptLegacyConceptLineRecord>();
            if (w.PercepcionBaseImporte > 0m)
            {
                lines.Add(new PayrollReceiptLegacyConceptLineRecord
                {
                    CompanyId = request.CompanyId,
                    ReceiptId = header.Id,
                    LineType = "P",
                    IdConcepto = 1,
                    ConceptoNombre = kind == "AGUINALDO" ? "Aguinaldo" : "Sueldos y Salarios",
                    Importe = w.PercepcionBaseImporte,
                    ImporteGravado = w.PercepcionBaseImporte,
                    ImporteExento = 0m,
                    CreatedBy = actor
                });
            }
            if (w.DeduccionIsrImporte > 0m)
            {
                lines.Add(new PayrollReceiptLegacyConceptLineRecord
                {
                    CompanyId = request.CompanyId,
                    ReceiptId = header.Id,
                    LineType = "D",
                    IdConcepto = 2,
                    ConceptoNombre = "ISR Retenido",
                    Importe = w.DeduccionIsrImporte,
                    ImporteGravado = w.DeduccionIsrImporte,
                    ImporteExento = 0m,
                    CreatedBy = actor
                });
            }
            if (kind is not ("AGUINALDO" or "PTU") && w.ObligacionPatronalImporte > 0m)
            {
                lines.Add(new PayrollReceiptLegacyConceptLineRecord
                {
                    CompanyId = request.CompanyId,
                    ReceiptId = header.Id,
                    LineType = "OP",
                    IdConcepto = 3,
                    ConceptoNombre = "Cuota IMSS Patronal",
                    Importe = w.ObligacionPatronalImporte,
                    CreatedBy = actor
                });
            }

            if (lines.Count > 0)
            {
                await _context.PayrollReceiptLegacyConceptLineRecords.AddRangeAsync(lines, ct);
                await _context.SaveChangesAsync(ct);
            }
        }

        return await ListReceiptsLegacyAsync(kind, request.CompanyId, request.IdPeriodo, noNominaFilter, null, null, 0, 0, 0, 0, ct);
    }

    public async Task<Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>> ListReceiptsLegacyAsync(
        string receiptKind,
        int companyId,
        int idPeriodo,
        string? noNomina = null,
        string? operador = null,
        string? rfc = null,
        int idNomina = 0,
        int idCategoria = 0,
        int idBase = 0,
        int idDepartamento = 0,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var kind = NormalizeReceiptKind(receiptKind);
        var query = _context.PayrollReceiptLegacyHeaderRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.ReceiptKind == kind && !r.IsDeleted);

        if (idPeriodo > 0) query = query.Where(r => r.IdPeriodo == idPeriodo);
        if (!string.IsNullOrWhiteSpace(noNomina)) query = query.Where(r => r.NoNomina == noNomina.Trim());
        if (!string.IsNullOrWhiteSpace(operador))
        {
            var term = operador.Trim().ToUpperInvariant();
            query = query.Where(r => r.Trabajador.ToUpper().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var rTerm = rfc.Trim().ToUpperInvariant();
            query = query.Where(r => r.TrabajadorRfc.ToUpper().Contains(rTerm));
        }
        if (idNomina > 0) query = query.Where(r => r.IdNomina == idNomina);
        if (idCategoria > 0) query = query.Where(r => r.IdCategoria == idCategoria);
        if (idBase > 0) query = query.Where(r => r.IdBase == idBase);
        if (idDepartamento > 0) query = query.Where(r => r.IdDepartamento == idDepartamento);

        var headers = await query.OrderBy(r => r.Trabajador).ToListAsync(ct);
        var ids = headers.Select(h => h.Id).ToList();
        var lines = ids.Count == 0
            ? new List<PayrollReceiptLegacyConceptLineRecord>()
            : await _context.PayrollReceiptLegacyConceptLineRecords
                .AsNoTracking()
                .Where(l => l.CompanyId == companyId && ids.Contains(l.ReceiptId) && !l.IsDeleted)
                .ToListAsync(ct);

        var result = headers.Select(h =>
        {
            var hLines = lines.Where(l => l.ReceiptId == h.Id).ToList();
            decimal p = hLines.Where(l => l.LineType == "P").Sum(l => l.Importe);
            decimal d = hLines.Where(l => l.LineType == "D").Sum(l => l.Importe);
            decimal op = hLines.Where(l => l.LineType == "OP").Sum(l => l.Importe);
            return new PayrollLegacyReceiptSummaryDto(
                h.Id, h.ReceiptKind, h.IdPeriodo, h.NoNomina, h.IdTrabajador, h.Trabajador,
                h.TrabajadorRfc, h.IdNomina, h.IdCategoria, h.IdBase, h.IdDepartamento,
                p, d, op, p - d, h.IsAutorizado, h.CompanyId);
        }).ToList();

        return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Success(result);
    }

    private static string NormalizeModuleKey(string? moduleKey)
        => string.IsNullOrWhiteSpace(moduleKey) ? "ADMINISTRATIVO" : moduleKey.Trim().ToUpperInvariant();

    private static string NormalizeReceiptKind(string? receiptKind)
        => (receiptKind ?? string.Empty).Trim().ToUpperInvariant() switch
        {
            "AGUINALDO" or "AGL" => "AGUINALDO",
            "PTU" => "PTU",
            "EXTRAORDINARIO" or "EXT" => "EXTRAORDINARIO",
            "OPE_BITACORA" or "OPEBITACORA" or "OPEBIT" => "OPE_BITACORA",
            "OPE_LIQ" or "OPELIQ" => "OPE_LIQ",
            "PENSION_ALIMENTICIA" or "PENSIONALIMENTICIA" or "PENSION" => "PENSION_ALIMENTICIA",
            "USA" => "USA",
            _ => "ADMINISTRATIVO"
        };
}
