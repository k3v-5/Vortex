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
    // ─── abcNominaReciboEditar.aspx & abcNominaReciboEditarAguinaldo.aspx day entries (incidences & daily bonuses) ───

    public async Task<Result<IReadOnlyList<PayrollFixedDailyBonusOptionDto>>> ListFixedDailyBonusesCatalogLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollFixedDailyBonusOptionDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollFixedDailyBonusCatalogRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && b.IsActive && !b.IsDeleted)
            .OrderBy(b => b.Nombre)
            .Select(b => new PayrollFixedDailyBonusOptionDto(b.Id, b.Codigo, b.Nombre, b.ImporteDiario))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollFixedDailyBonusOptionDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<PayrollReceiptDayEntryLegacyDto>>> ListReceiptDayEntriesLegacyAsync(
        int companyId,
        int idTrabajador,
        int idPeriodo,
        string entryKind,
        string? from = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollReceiptDayEntryLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.Equals(from?.Trim(), "AGL", StringComparison.OrdinalIgnoreCase))
            return Result<IReadOnlyList<PayrollReceiptDayEntryLegacyDto>>.Success(Array.Empty<PayrollReceiptDayEntryLegacyDto>());

        var kind = NormalizeDayEntryKind(entryKind);
        var list = await _context.PayrollReceiptLegacyDayEntryRecords
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.EntryKind == kind && e.IdTrabajador == idTrabajador && e.IdPeriodo == idPeriodo && !e.IsDeleted)
            .OrderBy(e => e.Fecha)
            .Select(e => new PayrollReceiptDayEntryLegacyDto(
                e.Id, e.EntryKind, e.IdTrabajador, e.IdPeriodo, e.Fecha, e.Codigo, e.Descripcion, e.Horas, e.Importe))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollReceiptDayEntryLegacyDto>>.Success(list);
    }

    public async Task<Result<PayrollReceiptDayEntryLegacyDto>> SaveReceiptDayEntryLegacyAsync(
        string entryKind,
        SaveReceiptDayEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollReceiptDayEntryLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var kind = NormalizeDayEntryKind(entryKind);
        var code = (request.Codigo ?? string.Empty).Trim();
        var day = request.Fecha.Date;

        bool duplicate = await _context.PayrollReceiptLegacyDayEntryRecords
            .AsNoTracking()
            .AnyAsync(e => e.CompanyId == request.CompanyId
                && e.EntryKind == kind
                && e.IdTrabajador == request.IdTrabajador
                && e.IdPeriodo == request.IdPeriodo
                && e.Fecha == day
                && e.Codigo == code
                && !e.IsDeleted, ct);

        if (duplicate)
        {
            var msg = kind == "BONO_DIA"
                ? "No se pudo insertar el registro, favor de verificar los bonos del trabajador"
                : "No se pudo insertar la incidencia, favor de verificar las incidencias del trabajador";
            return Result<PayrollReceiptDayEntryLegacyDto>.Failure(msg, "DUPLICATE_DAY_ENTRY");
        }

        var bonusCatalog = kind == "BONO_DIA"
            ? await _context.PayrollFixedDailyBonusCatalogRecords.AsNoTracking()
                .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && (b.Codigo == code || b.Id.ToString() == code) && !b.IsDeleted, ct)
            : null;

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entry = new PayrollReceiptLegacyDayEntryRecord
        {
            CompanyId = request.CompanyId,
            EntryKind = kind,
            IdTrabajador = request.IdTrabajador,
            IdPeriodo = request.IdPeriodo,
            Fecha = day,
            Codigo = code,
            Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? (bonusCatalog?.Nombre ?? code) : request.Descripcion.Trim(),
            Horas = request.Horas,
            Importe = request.Importe ?? bonusCatalog?.ImporteDiario ?? 0m,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        await _context.PayrollReceiptLegacyDayEntryRecords.AddAsync(entry, ct);
        await _context.SaveChangesAsync(ct);

        return Result<PayrollReceiptDayEntryLegacyDto>.Success(new PayrollReceiptDayEntryLegacyDto(
            entry.Id, entry.EntryKind, entry.IdTrabajador, entry.IdPeriodo,
            entry.Fecha, entry.Codigo, entry.Descripcion, entry.Horas, entry.Importe));
    }

    public async Task<Result<string>> DeleteReceiptDayEntryLegacyAsync(
        string entryKind,
        int companyId,
        int idRecibo,
        int idTrabajador,
        int idPeriodo,
        DateTime fecha,
        string codigo,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var kind = NormalizeDayEntryKind(entryKind);
        var day = fecha.Date;
        var code = (codigo ?? string.Empty).Trim();

        var entry = await _context.PayrollReceiptLegacyDayEntryRecords
            .FirstOrDefaultAsync(e => e.CompanyId == companyId
                && e.EntryKind == kind
                && e.IdTrabajador == idTrabajador
                && e.IdPeriodo == idPeriodo
                && e.Fecha == day
                && e.Codigo == code
                && !e.IsDeleted, ct);

        if (entry == null)
            return Result<string>.Failure("Registro diario no encontrado.", "NOT_FOUND");

        entry.IsDeleted = true;
        entry.DeletedAtUtc = DateTime.UtcNow;
        entry.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se eliminó el registro diario.");
    }

    private static string NormalizeDayEntryKind(string? kind)
        => string.Equals(kind?.Trim(), "BONO_DIA", StringComparison.OrdinalIgnoreCase) ? "BONO_DIA" : "INCIDENCIA";
}
