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

public partial class PayrollIncidentsService
{
    public async Task<Result<PayrollLayoutUploadResultDto>> UploadPayrollConceptLayoutLegacyAsync(
        string layoutCategory,
        UploadPayrollConceptLayoutLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollLayoutUploadResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var category = NormalizeLayoutCategory(layoutCategory);
        var selectionType = category == "FONACOT" ? "FONACOT" : (request.TipoSeleccion ?? "PERIODO").Trim().ToUpperInvariant();

        if (category != "FONACOT" && selectionType == "PERIODO" && request.IdPeriodo <= 0)
            return Result<PayrollLayoutUploadResultDto>.Failure("Debe seleccionar un periodo para poder subir el layout", "MISSING_PERIOD");

        if (category == "ORDINARY" && selectionType == "FECHA" && (request.FechaInicio == null || request.FechaFin == null))
            return Result<PayrollLayoutUploadResultDto>.Failure("Debe seleccionar fecha inicio y fecha fin para poder subir el layout", "MISSING_DATE_RANGE");

        if (category == "FONACOT" && string.IsNullOrWhiteSpace(request.NombreArchivo))
            return Result<PayrollLayoutUploadResultDto>.Failure("Debe seleccionar un archivo para poder hacer la carga", "MISSING_FILE");

        if (category == "EXTRAORDINARY" && selectionType == "PERIODO")
        {
            bool periodAlreadyHasLayout = await _context.PayrollLegacyLayoutHeaderRecords
                .AsNoTracking()
                .AnyAsync(h => h.CompanyId == request.CompanyId
                    && h.LayoutCategory == "EXTRAORDINARY"
                    && h.IdPeriodo == request.IdPeriodo
                    && !h.IsDeleted, ct);

            if (periodAlreadyHasLayout)
                return Result<PayrollLayoutUploadResultDto>.Failure("El periodo seleccionado ya cuenta con un layout cargado.", "DUPLICATE_EXTRAORDINARY_PERIOD");
        }

        if (request.Rows == null || request.Rows.Count == 0)
            return Result<PayrollLayoutUploadResultDto>.Failure("El archivo de layout no contiene registros.", "EMPTY_ROWS");

        var rowErrors = new List<PayrollLayoutRowErrorDto>();
        for (int i = 0; i < request.Rows.Count; i++)
        {
            var r = request.Rows[i];
            int rowNumber = i + 1;
            if (string.IsNullOrWhiteSpace(r.Trabajador) || string.IsNullOrWhiteSpace(r.Concepto) || r.Importe <= 0m)
                rowErrors.Add(new PayrollLayoutRowErrorDto(rowNumber, "Trabajador, concepto e importe positivo son obligatorios."));
        }

        if (rowErrors.Count > 0)
        {
            return Result<PayrollLayoutUploadResultDto>.Success(new PayrollLayoutUploadResultDto(
                false, 0, 0, "Se detectaron errores de validación en las filas del layout.", rowErrors));
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var header = new PayrollLegacyLayoutHeaderRecord
        {
            CompanyId = request.CompanyId,
            LayoutCategory = category,
            TipoSeleccion = selectionType,
            IdPeriodo = request.IdPeriodo,
            NoNomina = request.NoNomina,
            FechaInicio = selectionType == "FECHA" ? request.FechaInicio : null,
            FechaFin = selectionType == "FECHA" ? request.FechaFin : null,
            NombreArchivo = request.NombreArchivo.Trim(),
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
            NoNomina = r.NoNomina ?? request.NoNomina,
            Concepto = r.Concepto.Trim(),
            TipoConcepto = string.IsNullOrWhiteSpace(r.TipoConcepto) ? "PERCEPCION" : r.TipoConcepto.Trim().ToUpperInvariant(),
            Importe = r.Importe,
            Referencia = r.Referencia?.Trim(),
            IsEnabled = true,
            Estatus = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        }).ToList();

        await _context.PayrollLegacyLayoutDetailRecords.AddRangeAsync(details, ct);
        await _context.SaveChangesAsync(ct);

        return Result<PayrollLayoutUploadResultDto>.Success(new PayrollLayoutUploadResultDto(
            true,
            header.Id,
            details.Count,
            $"Se registraron {details.Count} conceptos",
            Array.Empty<PayrollLayoutRowErrorDto>()));
    }

    public async Task<Result<IReadOnlyList<PayrollLayoutHeaderLegacyDto>>> ListPayrollLayoutHeadersLegacyAsync(
        string layoutCategory,
        int companyId,
        string? user = null,
        int? noNomina = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollLayoutHeaderLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var category = NormalizeLayoutCategory(layoutCategory);
        var query = _context.PayrollLegacyLayoutHeaderRecords
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && h.LayoutCategory == category && !h.IsDeleted);

        if (!string.IsNullOrWhiteSpace(user))
            query = query.Where(h => h.UsuarioCarga == user.Trim());

        if (noNomina.HasValue && noNomina.Value > 0)
            query = query.Where(h => h.NoNomina == noNomina.Value);

        var items = await query
            .OrderByDescending(h => h.Id)
            .Select(h => new PayrollLayoutHeaderLegacyDto(
                h.Id, h.LayoutCategory, h.TipoSeleccion, h.IdPeriodo, h.NoNomina,
                h.FechaInicio, h.FechaFin, h.NombreArchivo, h.UsuarioCarga, h.TotalInsertado, h.Estatus, h.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollLayoutHeaderLegacyDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<PayrollLayoutDetailLegacyDto>>> ListPayrollLayoutDetailsLegacyAsync(
        string layoutCategory,
        int companyId,
        int layoutId,
        string? trabajador = null,
        int? noNomina = null,
        string? concepto = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollLayoutDetailLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var category = NormalizeLayoutCategory(layoutCategory);
        bool headerExists = await _context.PayrollLegacyLayoutHeaderRecords
            .AsNoTracking()
            .AnyAsync(h => h.Id == layoutId && h.CompanyId == companyId && h.LayoutCategory == category && !h.IsDeleted, ct);

        if (!headerExists)
            return Result<IReadOnlyList<PayrollLayoutDetailLegacyDto>>.Failure("Layout no encontrado.", "NOT_FOUND");

        var query = _context.PayrollLegacyLayoutDetailRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.IdLayout == layoutId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(trabajador))
        {
            var term = trabajador.Trim().ToUpperInvariant();
            query = query.Where(d => d.Trabajador.ToUpper().Contains(term));
        }

        if (noNomina.HasValue && noNomina.Value > 0)
            query = query.Where(d => d.NoNomina == noNomina.Value);

        if (!string.IsNullOrWhiteSpace(concepto))
        {
            var conceptTerm = concepto.Trim().ToUpperInvariant();
            query = query.Where(d => d.Concepto.ToUpper().Contains(conceptTerm));
        }

        var items = await query
            .OrderBy(d => d.RowNumber)
            .Select(d => new PayrollLayoutDetailLegacyDto(
                d.Id, d.IdLayout, d.RowNumber, d.Trabajador, d.NoNomina, d.Concepto,
                d.TipoConcepto, d.Importe, d.Referencia, d.IsEnabled, d.Estatus, d.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollLayoutDetailLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollLayoutDetailLegacyDto>> TogglePayrollLayoutDetailEnabledLegacyAsync(
        int companyId,
        int detailId,
        bool enabled,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollLayoutDetailLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var detail = await _context.PayrollLegacyLayoutDetailRecords
            .FirstOrDefaultAsync(d => d.Id == detailId && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (detail == null)
        {
            return Result<PayrollLayoutDetailLegacyDto>.Failure(
                enabled ? "No se pudo habilitar el concepto, por favor contacte a soporte." : "No se pudo deshabilitar el concepto, por favor contacte a soporte.",
                "NOT_FOUND");
        }

        detail.IsEnabled = enabled;
        detail.UpdatedAtUtc = DateTime.UtcNow;
        detail.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<PayrollLayoutDetailLegacyDto>.Success(new PayrollLayoutDetailLegacyDto(
            detail.Id, detail.IdLayout, detail.RowNumber, detail.Trabajador, detail.NoNomina,
            detail.Concepto, detail.TipoConcepto, detail.Importe, detail.Referencia,
            detail.IsEnabled, detail.Estatus, detail.CompanyId));
    }

    public async Task<Result<string>> DeletePayrollLayoutDetailLegacyAsync(
        string layoutCategory,
        int companyId,
        int detailId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var category = NormalizeLayoutCategory(layoutCategory);
        var detail = await _context.PayrollLegacyLayoutDetailRecords
            .FirstOrDefaultAsync(d => d.Id == detailId && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (detail == null)
            return Result<string>.Failure("No se pudo eliminar el concepto, por favor contacte a soporte.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        detail.IsDeleted = true;
        detail.Estatus = "ELIMINADO";
        detail.DeletedAtUtc = DateTime.UtcNow;
        detail.DeletedBy = actor;
        await _context.SaveChangesAsync(ct);

        if (category == "EXTRAORDINARY")
        {
            bool anyRemaining = await _context.PayrollLegacyLayoutDetailRecords
                .AnyAsync(d => d.CompanyId == companyId && d.IdLayout == detail.IdLayout && !d.IsDeleted, ct);

            if (!anyRemaining)
            {
                var header = await _context.PayrollLegacyLayoutHeaderRecords
                    .FirstOrDefaultAsync(h => h.Id == detail.IdLayout && h.CompanyId == companyId && !h.IsDeleted, ct);
                if (header != null)
                {
                    header.IsDeleted = true;
                    header.Estatus = "ELIMINADO";
                    header.DeletedAtUtc = DateTime.UtcNow;
                    header.DeletedBy = actor;
                    await _context.SaveChangesAsync(ct);
                }

                return Result<string>.Success("El concepto y el layout fueron eliminados exitosamente al no tener más registros.");
            }
        }

        return Result<string>.Success("Concepto eliminado correctamente.");
    }

    public async Task<Result<string>> DeletePayrollLayoutHeaderLegacyAsync(
        string layoutCategory,
        int companyId,
        int layoutId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var category = NormalizeLayoutCategory(layoutCategory);
        var header = await _context.PayrollLegacyLayoutHeaderRecords
            .FirstOrDefaultAsync(h => h.Id == layoutId && h.CompanyId == companyId && h.LayoutCategory == category && !h.IsDeleted, ct);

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

        foreach (var item in details)
        {
            item.IsDeleted = true;
            item.Estatus = "ELIMINADO";
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminó correctamente la carga Layout");
    }

    private static string NormalizeLayoutCategory(string layoutCategory) =>
        layoutCategory.Trim().ToUpperInvariant() switch
        {
            "EXTRAORDINARY" => "EXTRAORDINARY",
            "FONACOT" => "FONACOT",
            "USA" => "USA",
            _ => "ORDINARY"
        };
}
