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
    // ─── abcNominaReciboAdministrativo.aspx period concept & incidence layouts ───

    public async Task<Result<PayrollLayoutUploadResultDto>> UploadAdminPeriodLayoutLegacyAsync(
        string layoutKind,
        UploadAdminPeriodLayoutLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollLayoutUploadResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdPeriodo <= 0)
            return Result<PayrollLayoutUploadResultDto>.Failure("Debe seleccionar un periodo para poder subir el layout", "MISSING_PERIOD");

        if (request.Rows == null || request.Rows.Count == 0)
            return Result<PayrollLayoutUploadResultDto>.Failure("No se pudo registrar la informacion, por favor contacte a soporte", "EMPTY_ROWS");

        var category = NormalizePeriodLayoutCategory(layoutKind);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var header = new PayrollLegacyLayoutHeaderRecord
        {
            CompanyId = request.CompanyId,
            LayoutCategory = category,
            TipoSeleccion = "PERIODO",
            IdPeriodo = request.IdPeriodo,
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin,
            NombreArchivo = string.IsNullOrWhiteSpace(request.NombreArchivo) ? $"{category}.xlsx" : request.NombreArchivo.Trim(),
            UsuarioCarga = actor,
            TotalInsertado = request.Rows.Count,
            Estatus = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };
        await _context.PayrollLegacyLayoutHeaderRecords.AddAsync(header, ct);
        await _context.SaveChangesAsync(ct);

        var details = request.Rows.Select((r, idx) => new PayrollLegacyLayoutDetailRecord
        {
            CompanyId = request.CompanyId,
            IdLayout = header.Id,
            RowNumber = idx + 1,
            Trabajador = r.Trabajador.Trim(),
            NoNomina = r.NoNomina,
            Concepto = r.Concepto.Trim(),
            TipoConcepto = string.IsNullOrWhiteSpace(r.TipoConcepto) ? category : r.TipoConcepto.Trim().ToUpperInvariant(),
            Importe = r.Importe,
            Referencia = r.Referencia?.Trim(),
            IsEnabled = true,
            Estatus = "ACTIVO",
            CreatedBy = actor
        }).ToList();

        await _context.PayrollLegacyLayoutDetailRecords.AddRangeAsync(details, ct);
        await _context.SaveChangesAsync(ct);

        var msg = category switch
        {
            "INCIDENCIAS" => $"Se registraron {details.Count} incidencias",
            "BONOS_DIA" => $"Se registraron {details.Count} Bonos",
            _ => $"Se registraron {details.Count} conceptos"
        };

        return Result<PayrollLayoutUploadResultDto>.Success(new PayrollLayoutUploadResultDto(
            true, header.Id, details.Count, msg, Array.Empty<PayrollLayoutRowErrorDto>()));
    }

    public async Task<Result<IReadOnlyList<PayrollLayoutHeaderLegacyDto>>> ListAdminPeriodLayoutsLegacyAsync(
        string layoutKind,
        int companyId,
        int idPeriodo,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollLayoutHeaderLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var category = NormalizePeriodLayoutCategory(layoutKind);
        var query = _context.PayrollLegacyLayoutHeaderRecords
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && h.LayoutCategory == category && h.IdPeriodo == idPeriodo && !h.IsDeleted);

        if (!string.IsNullOrWhiteSpace(user))
            query = query.Where(h => h.UsuarioCarga == user.Trim());

        var items = await query
            .OrderByDescending(h => h.Id)
            .Select(h => new PayrollLayoutHeaderLegacyDto(
                h.Id, h.LayoutCategory, h.TipoSeleccion, h.IdPeriodo, h.NoNomina,
                h.FechaInicio, h.FechaFin, h.NombreArchivo, h.UsuarioCarga, h.TotalInsertado, h.Estatus, h.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollLayoutHeaderLegacyDto>>.Success(items);
    }

    public async Task<Result<string>> DeleteAdminPeriodLayoutLegacyAsync(
        string layoutKind,
        int companyId,
        int idPeriodo,
        int layoutId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var category = NormalizePeriodLayoutCategory(layoutKind);
        var header = await _context.PayrollLegacyLayoutHeaderRecords
            .FirstOrDefaultAsync(h => h.Id == layoutId && h.CompanyId == companyId && h.LayoutCategory == category && h.IdPeriodo == idPeriodo && !h.IsDeleted, ct);

        if (header == null)
            return Result<string>.Failure("Carga de layout no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        header.IsDeleted = true;
        header.Estatus = "ELIMINADO";
        header.DeletedAtUtc = DateTime.UtcNow;
        header.DeletedBy = actor;

        var details = await _context.PayrollLegacyLayoutDetailRecords
            .Where(d => d.CompanyId == companyId && d.IdLayout == layoutId && !d.IsDeleted)
            .ToListAsync(ct);

        foreach (var d in details)
        {
            d.IsDeleted = true;
            d.Estatus = "ELIMINADO";
            d.DeletedAtUtc = DateTime.UtcNow;
            d.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminó correctamente la carga Layout");
    }

    private static string NormalizePeriodLayoutCategory(string? layoutKind)
        => (layoutKind ?? string.Empty).Trim().ToUpperInvariant() switch
        {
            "INCIDENCIAS" => "INCIDENCIAS",
            "BONOS_DIA" or "BONOSDIA" => "BONOS_DIA",
            _ => "ORDINARY"
        };
}
