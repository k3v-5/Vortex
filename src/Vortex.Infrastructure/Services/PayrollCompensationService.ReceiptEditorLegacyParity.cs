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
    // ─── abcNominaReciboEditar.aspx (L354) & abcNominaReciboEditarAguinaldo.aspx (L355) ───

    public async Task<Result<PayrollReceiptEditorHeaderLegacyDto>> GetReceiptEditorHeaderLegacyAsync(
        int companyId,
        int idRecibo,
        string receiptKind = "ADMINISTRATIVO",
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollReceiptEditorHeaderLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var kind = NormalizeReceiptKind(receiptKind);
        var header = await _context.PayrollReceiptLegacyHeaderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == idRecibo && r.CompanyId == companyId && r.ReceiptKind == kind && !r.IsDeleted, ct);

        if (header == null)
            return Result<PayrollReceiptEditorHeaderLegacyDto>.Failure(
                "No se pudo obtener datos del recibo, por favor contacte a soporte o intentelo de nuevo.", "NOT_FOUND");

        var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId, ct);
        var period = await _context.PayrollCompanyPeriodLegacyRecords.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == header.IdPeriodo && p.CompanyId == companyId && !p.IsDeleted, ct);

        int incidenceDays = await _context.PayrollReceiptLegacyDayEntryRecords.AsNoTracking()
            .CountAsync(e => e.CompanyId == companyId
                && e.EntryKind == "INCIDENCIA"
                && e.IdTrabajador == header.IdTrabajador
                && e.IdPeriodo == header.IdPeriodo
                && !e.IsDeleted, ct);

        var periodRange = period == null
            ? string.Empty
            : $"{period.FechaInicio:dd/MM/yyyy} - {period.FechaFin:dd/MM/yyyy}";

        bool editable = !header.IsAutorizado;
        return Result<PayrollReceiptEditorHeaderLegacyDto>.Success(new PayrollReceiptEditorHeaderLegacyDto(
            header.Id,
            header.ReceiptKind,
            header.Contrato,
            company?.BusinessName ?? string.Empty,
            company?.Rfc ?? string.Empty,
            header.NoNomina,
            header.Nss,
            period?.Periodo ?? header.IdPeriodo.ToString(),
            header.TipoJornada,
            header.Trabajador,
            header.TrabajadorRfc,
            header.FechaIngreso,
            header.Sdi,
            header.SalarioBaseCotApar,
            header.DiasPeriodo,
            incidenceDays,
            periodRange,
            Math.Max(0, header.DiasTrabajados - incidenceDays),
            header.CompanyId,
            header.IdPeriodo,
            header.IdTrabajador,
            editable,
            editable,
            kind != "AGUINALDO" && kind != "PTU"));
    }

    public async Task<Result<IReadOnlyList<PayrollReceiptConceptLineLegacyDto>>> ListReceiptConceptLinesLegacyAsync(
        int companyId,
        int idRecibo,
        string tipo,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollReceiptConceptLineLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var lineType = NormalizeConceptLineType(tipo);
        var lines = await _context.PayrollReceiptLegacyConceptLineRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.ReceiptId == idRecibo && l.LineType == lineType && !l.IsDeleted)
            .OrderBy(l => l.Id)
            .Select(l => new PayrollReceiptConceptLineLegacyDto(
                l.Id, l.ReceiptId, l.LineType, l.IdConcepto, l.ConceptoNombre,
                l.Importe, l.ImporteGravado, l.ImporteExento, l.Color, l.ColorLetra, l.IsEditable))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollReceiptConceptLineLegacyDto>>.Success(lines);
    }

    public async Task<Result<PayrollReceiptConceptLineLegacyDto>> AddReceiptConceptLineLegacyAsync(
        AddReceiptConceptLineLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollReceiptConceptLineLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var receipt = await _context.PayrollReceiptLegacyHeaderRecords
            .FirstOrDefaultAsync(r => r.Id == request.IdRecibo && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);

        if (receipt == null)
            return Result<PayrollReceiptConceptLineLegacyDto>.Failure("No se pudo guardar el concepto, por favor contacte a soporte.", "NOT_FOUND");

        if (receipt.IsAutorizado)
            return Result<PayrollReceiptConceptLineLegacyDto>.Failure("El recibo se encuentra autorizado.", "RECEIPT_AUTHORIZED");

        if (request.Importe < 0m || string.IsNullOrWhiteSpace(request.ConceptoNombre))
            return Result<PayrollReceiptConceptLineLegacyDto>.Failure("No se pudo guardar el concepto, por favor contacte a soporte.", "INVALID_LINE");

        var lineType = NormalizeConceptLineType(request.Tipo);
        var gravado = request.ImporteGravado ?? request.Importe;
        var exento = Math.Max(0m, request.Importe - gravado);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var line = new PayrollReceiptLegacyConceptLineRecord
        {
            CompanyId = request.CompanyId,
            ReceiptId = request.IdRecibo,
            LineType = lineType,
            IdConcepto = request.IdConcepto,
            ConceptoNombre = request.ConceptoNombre.Trim(),
            Importe = request.Importe,
            ImporteGravado = Math.Min(request.Importe, gravado),
            ImporteExento = exento,
            IsEditable = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        await _context.PayrollReceiptLegacyConceptLineRecords.AddAsync(line, ct);
        await _context.SaveChangesAsync(ct);

        return Result<PayrollReceiptConceptLineLegacyDto>.Success(ToConceptLineDto(line));
    }

    public async Task<Result<PayrollReceiptConceptLineLegacyDto>> ModifyReceiptConceptAmountLegacyAsync(
        ModifyReceiptConceptAmountLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollReceiptConceptLineLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.Importe < 0m)
            return Result<PayrollReceiptConceptLineLegacyDto>.Failure("No se pudo modificar el importe por favor contacte a soporte.", "INVALID_AMOUNT");

        var line = await _context.PayrollReceiptLegacyConceptLineRecords
            .FirstOrDefaultAsync(l => l.Id == request.IdConceptoLinea && l.ReceiptId == request.IdRecibo && l.CompanyId == request.CompanyId && !l.IsDeleted, ct);

        if (line == null)
            return Result<PayrollReceiptConceptLineLegacyDto>.Failure("No se pudo modificar el importe por favor contacte a soporte.", "NOT_FOUND");

        var receipt = await _context.PayrollReceiptLegacyHeaderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.IdRecibo && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);

        if (receipt == null || receipt.IsAutorizado)
            return Result<PayrollReceiptConceptLineLegacyDto>.Failure("No se pudo modificar el importe por favor contacte a soporte.", "RECEIPT_AUTHORIZED");

        var mode = (request.Tipo ?? "P").Trim().ToUpperInvariant();
        if (mode == "PG")
        {
            line.ImporteGravado = Math.Min(line.Importe, request.Importe);
            line.ImporteExento = Math.Max(0m, line.Importe - line.ImporteGravado);
        }
        else
        {
            line.Importe = request.Importe;
            if (line.LineType == "P" && line.ImporteGravado > request.Importe)
            {
                line.ImporteGravado = request.Importe;
                line.ImporteExento = 0m;
            }
            else if (line.LineType == "P")
            {
                line.ImporteExento = Math.Max(0m, line.Importe - line.ImporteGravado);
            }
        }

        line.UpdatedAtUtc = DateTime.UtcNow;
        line.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<PayrollReceiptConceptLineLegacyDto>.Success(ToConceptLineDto(line));
    }

    public async Task<Result<string>> DeleteReceiptConceptLineLegacyAsync(
        int companyId,
        int idRecibo,
        int lineId,
        string tipo,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var lineType = NormalizeConceptLineType(tipo);
        var line = await _context.PayrollReceiptLegacyConceptLineRecords
            .FirstOrDefaultAsync(l => l.Id == lineId && l.ReceiptId == idRecibo && l.CompanyId == companyId && l.LineType == lineType && !l.IsDeleted, ct);

        if (line == null)
            return Result<string>.Failure("No se pudo eliminar la percepcion, por favor contacte a soporte", "NOT_FOUND");

        var receipt = await _context.PayrollReceiptLegacyHeaderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == idRecibo && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (receipt?.IsAutorizado == true)
            return Result<string>.Failure("No se pudo eliminar la percepcion, por favor contacte a soporte", "RECEIPT_AUTHORIZED");

        line.IsDeleted = true;
        line.DeletedAtUtc = DateTime.UtcNow;
        line.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Registro eliminado correctamente.");
    }

    public async Task<Result<string>> DeleteReceiptWithReasonLegacyAsync(
        DeleteReceiptWithReasonLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _context.PayrollReceiptLegacyHeaderRecords
            .FirstOrDefaultAsync(r => r.Id == request.IdRecibo && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);

        if (header == null || header.IsAutorizado)
            return Result<string>.Failure("No se pudo eliminar el recibo, por favor contacte a soporte", "CANNOT_DELETE_RECEIPT");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        header.MotivoEliminacion = (request.MotivoEliminacion ?? string.Empty).Trim();
        header.IsDeleted = true;
        header.DeletedAtUtc = DateTime.UtcNow;
        header.DeletedBy = actor;

        var lines = await _context.PayrollReceiptLegacyConceptLineRecords
            .Where(l => l.CompanyId == request.CompanyId && l.ReceiptId == header.Id && !l.IsDeleted)
            .ToListAsync(ct);

        foreach (var l in lines)
        {
            l.IsDeleted = true;
            l.DeletedAtUtc = DateTime.UtcNow;
            l.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Recibo Eliminado");
    }

    private static string NormalizeConceptLineType(string? tipo) => (tipo ?? "P").Trim().ToUpperInvariant() switch
    {
        "D" => "D",
        "OP" => "OP",
        _ => "P"
    };

    private static PayrollReceiptConceptLineLegacyDto ToConceptLineDto(PayrollReceiptLegacyConceptLineRecord l) =>
        new(l.Id, l.ReceiptId, l.LineType, l.IdConcepto, l.ConceptoNombre,
            l.Importe, l.ImporteGravado, l.ImporteExento, l.Color, l.ColorLetra, l.IsEditable);
}
