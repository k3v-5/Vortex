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
    // ─── abcNominaReciboOpeBitacora.aspx (L358), abcNominaReciboOpeLiq.aspx (L359) & abcNominaReciboPensionAlimenticia.aspx (L360) ───

    public async Task<Result<IReadOnlyList<PayrollOperatingBaseOptionDto>>> ListOperatingBasesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollOperatingBaseOptionDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.OperatingBases
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status == "ACTIVO")
            .OrderBy(b => b.Order)
            .ThenBy(b => b.Name)
            .Select(b => new PayrollOperatingBaseOptionDto(b.Id, b.Code, b.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollOperatingBaseOptionDto>>.Success(items);
    }

    public async Task<Result<PayrollOperativeLogbookSourceDto>> SaveOperativeLogbookSourceLegacyAsync(
        SavePayrollOperativeLogbookSourceRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollOperativeLogbookSourceDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdPeriodo <= 0 || request.IdTrabajador <= 0 || string.IsNullOrWhiteSpace(request.Trabajador))
            return Result<PayrollOperativeLogbookSourceDto>.Failure("Periodo y operador son requeridos.", "INVALID_LOGBOOK");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PayrollOperativeLogbookSourceRecord
        {
            CompanyId = request.CompanyId,
            IdPeriodo = request.IdPeriodo,
            NoNomina = (request.NoNomina ?? string.Empty).Trim(),
            IdTrabajador = request.IdTrabajador,
            Trabajador = request.Trabajador.Trim(),
            TrabajadorRfc = request.TrabajadorRfc.Trim(),
            Nss = request.Nss.Trim(),
            Contrato = request.Contrato.Trim(),
            IdNomina = request.IdNomina,
            IdCategoria = request.IdCategoria,
            IdBase = request.IdBase,
            LogbookFolio = request.LogbookFolio.Trim(),
            TotalViajes = request.TotalViajes,
            KilometrosRecorridos = request.KilometrosRecorridos,
            SueldoBaseImporte = request.SueldoBaseImporte,
            ComisionViajeImporte = request.ComisionViajeImporte,
            BonosBitacoraImporte = request.BonosBitacoraImporte,
            DeduccionIsrImporte = request.DeduccionIsrImporte,
            IsIntegrated = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        await _context.PayrollOperativeLogbookSourceRecords.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);

        return Result<PayrollOperativeLogbookSourceDto>.Success(ToLogbookSourceDto(entity));
    }

    public async Task<Result<IReadOnlyList<PayrollOperativeLogbookSourceDto>>> ListOperativeLogbookSourcesLegacyAsync(
        int companyId,
        int idPeriodo,
        string? noNomina = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollOperativeLogbookSourceDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollOperativeLogbookSourceRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IdPeriodo == idPeriodo && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(noNomina))
            query = query.Where(x => x.NoNomina == noNomina.Trim());

        var items = await query.OrderBy(x => x.Id).Select(x => ToLogbookSourceDto(x)).ToListAsync(ct);
        return Result<IReadOnlyList<PayrollOperativeLogbookSourceDto>>.Success(items);
    }

    public async Task<Result<LegacyProcedureMessageResultDto>> IntegrateOperativeLogbooksLegacyAsync(
        IntegrateOperativePayrollLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacyProcedureMessageResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var noNominaFilter = request.NoNomina?.Trim();
        var sources = await _context.PayrollOperativeLogbookSourceRecords
            .Where(s => s.CompanyId == request.CompanyId
                && s.IdPeriodo == request.IdPeriodo
                && !s.IsDeleted
                && (string.IsNullOrEmpty(noNominaFilter) || s.NoNomina == noNominaFilter))
            .ToListAsync(ct);

        if (sources.Count == 0)
            return Result<LegacyProcedureMessageResultDto>.Success(new LegacyProcedureMessageResultDto(
                false, -1, "No se encontraron bitácoras operativas pendientes para el periodo.", 0, Array.Empty<PayrollLegacyReceiptSummaryDto>()));

        var workers = sources.Select(s => new PayrollReceiptGenerationWorkerInput(
            s.IdTrabajador,
            string.IsNullOrWhiteSpace(s.NoNomina) ? (noNominaFilter ?? string.Empty) : s.NoNomina,
            s.Trabajador, s.TrabajadorRfc, s.Nss, DateTime.UtcNow.Date, s.Contrato, "DIURNA",
            s.IdNomina, s.IdCategoria, s.IdBase, 0,
            0m, 0m,
            Math.Max(0, s.TotalViajes), Math.Max(0, s.TotalViajes),
            s.SueldoBaseImporte + s.ComisionViajeImporte + s.BonosBitacoraImporte,
            s.DeduccionIsrImporte, 0m)).ToList();

        var genResult = await GenerateReceiptsLegacyAsync(
            "OPE_BITACORA",
            new GenerateLegacyReceiptsRequest(request.CompanyId, request.IdPeriodo, noNominaFilter, request.User, false, workers),
            ct);

        if (!genResult.IsSuccess)
            return Result<LegacyProcedureMessageResultDto>.Success(new LegacyProcedureMessageResultDto(
                false, -1, genResult.Error ?? "Ocurrio un error al generar el recibo, por favor contacte a soporte.", 0, Array.Empty<PayrollLegacyReceiptSummaryDto>()));

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var s in sources)
        {
            s.IsIntegrated = true;
            s.UpdatedAtUtc = DateTime.UtcNow;
            s.UpdatedBy = actor;
        }
        await _context.SaveChangesAsync(ct);

        return Result<LegacyProcedureMessageResultDto>.Success(new LegacyProcedureMessageResultDto(
            false, sources.Count, $"Se integraron {sources.Count} bitácoras operativas a nómina.", genResult.Value!.Count, genResult.Value));
    }

    public async Task<Result<PayrollOperativeLiquidationSourceDto>> SaveOperativeLiquidationSourceLegacyAsync(
        SavePayrollOperativeLiquidationSourceRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollOperativeLiquidationSourceDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdPeriodo <= 0 || request.IdTrabajador <= 0 || string.IsNullOrWhiteSpace(request.Trabajador))
            return Result<PayrollOperativeLiquidationSourceDto>.Failure("Periodo y operador son requeridos.", "INVALID_LIQUIDATION");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PayrollOperativeLiquidationSourceRecord
        {
            CompanyId = request.CompanyId,
            IdPeriodo = request.IdPeriodo,
            NoNomina = (request.NoNomina ?? string.Empty).Trim(),
            IdTrabajador = request.IdTrabajador,
            Trabajador = request.Trabajador.Trim(),
            TrabajadorRfc = request.TrabajadorRfc.Trim(),
            Nss = request.Nss.Trim(),
            Contrato = request.Contrato.Trim(),
            IdNomina = request.IdNomina,
            IdCategoria = request.IdCategoria,
            IdBase = request.IdBase,
            LiquidationFolio = request.LiquidationFolio.Trim(),
            FleteBrutoImporte = request.FleteBrutoImporte,
            ComisionOperadorImporte = request.ComisionOperadorImporte,
            GastosComprobadosImporte = request.GastosComprobadosImporte,
            AnticiposDeduccionImporte = request.AnticiposDeduccionImporte,
            DeduccionIsrImporte = request.DeduccionIsrImporte,
            IsIntegrated = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        await _context.PayrollOperativeLiquidationSourceRecords.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);

        return Result<PayrollOperativeLiquidationSourceDto>.Success(ToLiquidationSourceDto(entity));
    }

    public async Task<Result<IReadOnlyList<PayrollOperativeLiquidationSourceDto>>> ListOperativeLiquidationSourcesLegacyAsync(
        int companyId,
        int idPeriodo,
        string? noNomina = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollOperativeLiquidationSourceDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollOperativeLiquidationSourceRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IdPeriodo == idPeriodo && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(noNomina))
            query = query.Where(x => x.NoNomina == noNomina.Trim());

        var items = await query.OrderBy(x => x.Id).Select(x => ToLiquidationSourceDto(x)).ToListAsync(ct);
        return Result<IReadOnlyList<PayrollOperativeLiquidationSourceDto>>.Success(items);
    }

    public async Task<Result<LegacyProcedureMessageResultDto>> IntegrateOperativeLiquidationsLegacyAsync(
        IntegrateOperativePayrollLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacyProcedureMessageResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var noNominaFilter = request.NoNomina?.Trim();
        var sources = await _context.PayrollOperativeLiquidationSourceRecords
            .Where(s => s.CompanyId == request.CompanyId
                && s.IdPeriodo == request.IdPeriodo
                && !s.IsDeleted
                && (string.IsNullOrEmpty(noNominaFilter) || s.NoNomina == noNominaFilter))
            .ToListAsync(ct);

        if (sources.Count == 0)
            return Result<LegacyProcedureMessageResultDto>.Success(new LegacyProcedureMessageResultDto(
                false, -1, "No se encontraron liquidaciones operativas pendientes para el periodo.", 0, Array.Empty<PayrollLegacyReceiptSummaryDto>()));

        var workers = sources.Select(s => new PayrollReceiptGenerationWorkerInput(
            s.IdTrabajador,
            string.IsNullOrWhiteSpace(s.NoNomina) ? (noNominaFilter ?? string.Empty) : s.NoNomina,
            s.Trabajador, s.TrabajadorRfc, s.Nss, DateTime.UtcNow.Date, s.Contrato, "DIURNA",
            s.IdNomina, s.IdCategoria, s.IdBase, 0,
            0m, 0m, 7, 7,
            s.ComisionOperadorImporte + s.GastosComprobadosImporte,
            s.AnticiposDeduccionImporte + s.DeduccionIsrImporte, 0m)).ToList();

        var genResult = await GenerateReceiptsLegacyAsync(
            "OPE_LIQ",
            new GenerateLegacyReceiptsRequest(request.CompanyId, request.IdPeriodo, noNominaFilter, request.User, false, workers),
            ct);

        if (!genResult.IsSuccess)
            return Result<LegacyProcedureMessageResultDto>.Success(new LegacyProcedureMessageResultDto(
                false, -1, genResult.Error ?? "Ocurrio un error al generar el recibo, por favor contacte a soporte.", 0, Array.Empty<PayrollLegacyReceiptSummaryDto>()));

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var s in sources)
        {
            s.IsIntegrated = true;
            s.UpdatedAtUtc = DateTime.UtcNow;
            s.UpdatedBy = actor;
        }
        await _context.SaveChangesAsync(ct);

        return Result<LegacyProcedureMessageResultDto>.Success(new LegacyProcedureMessageResultDto(
            false, sources.Count, $"Se integraron {sources.Count} liquidaciones operativas a nómina.", genResult.Value!.Count, genResult.Value));
    }

    public async Task<Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>> GenerateAlimonyReceiptsLegacyAsync(
        GenerateAlimonyReceiptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var period = await _context.PayrollCompanyPeriodLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.IdPeriodo && !p.IsDeleted, ct);

        if (period == null || !period.HasAuthorizedOrPaidReceipts)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "No se pueden generar los recibos ya que el periodo no está autorizados, favor de autorizarlos para proceder",
                "PERIOD_NOT_AUTHORIZED");

        var noNominaFilter = request.NoNomina?.Trim();
        List<PayrollReceiptGenerationWorkerInput> workers;

        if (request.Workers != null && request.Workers.Count > 0)
        {
            workers = request.Workers.Select(w =>
            {
                decimal retention = w.MontoFijoPension > 0m
                    ? w.MontoFijoPension
                    : Math.Round(w.PercepcionBaseImporte * (w.PorcentajePension / 100m), 2);
                return new PayrollReceiptGenerationWorkerInput(
                    w.IdTrabajador,
                    string.IsNullOrWhiteSpace(w.NoNomina) ? (noNominaFilter ?? string.Empty) : w.NoNomina,
                    w.Trabajador, w.TrabajadorRfc, w.Nss, DateTime.UtcNow.Date, w.Contrato, "DIURNA",
                    w.IdNomina, w.IdCategoria, w.IdBase, 0, w.Sdi, w.SalarioBaseCotApar,
                    7, 7, w.PercepcionBaseImporte, retention, 0m);
            }).ToList();
        }
        else
        {
            var activeAlimonies = await _context.EmployeeCourtOrderedAlimonyRecords
                .AsNoTracking()
                .Where(a => a.CompanyId == request.CompanyId && a.Status == "ACTIVO" && a.ApplyToOrdinaries && !a.IsDeleted)
                .ToListAsync(ct);

            workers = activeAlimonies.Select(a => new PayrollReceiptGenerationWorkerInput(
                a.EmployeeId,
                noNominaFilter ?? "1",
                a.EmployeeFullName, string.Empty, string.Empty, DateTime.UtcNow.Date, a.CourtOrderNumber, "DIURNA",
                1, 0, 0, 0, 0m, 0m, 7, 7,
                a.FixedDiscountAmount > 0m ? a.FixedDiscountAmount : 0m,
                a.FixedDiscountAmount, 0m)).ToList();
        }

        if (workers.Count == 0)
            return Result<IReadOnlyList<PayrollLegacyReceiptSummaryDto>>.Failure(
                "No se pudo generar el recibo, por favor contacte a soporte.", "NO_WORKERS");

        return await GenerateReceiptsLegacyAsync(
            "PENSION_ALIMENTICIA",
            new GenerateLegacyReceiptsRequest(request.CompanyId, request.IdPeriodo, noNominaFilter, request.User, false, workers),
            ct);
    }

    private static PayrollOperativeLogbookSourceDto ToLogbookSourceDto(PayrollOperativeLogbookSourceRecord x) =>
        new(x.Id, x.IdPeriodo, x.NoNomina, x.IdTrabajador, x.Trabajador, x.TrabajadorRfc, x.LogbookFolio,
            x.TotalViajes, x.KilometrosRecorridos, x.SueldoBaseImporte, x.ComisionViajeImporte, x.BonosBitacoraImporte,
            x.DeduccionIsrImporte, x.IsIntegrated, x.CompanyId);

    private static PayrollOperativeLiquidationSourceDto ToLiquidationSourceDto(PayrollOperativeLiquidationSourceRecord x) =>
        new(x.Id, x.IdPeriodo, x.NoNomina, x.IdTrabajador, x.Trabajador, x.TrabajadorRfc, x.LiquidationFolio,
            x.FleteBrutoImporte, x.ComisionOperadorImporte, x.GastosComprobadosImporte, x.AnticiposDeduccionImporte,
            x.DeduccionIsrImporte, x.IsIntegrated, x.CompanyId);
}
