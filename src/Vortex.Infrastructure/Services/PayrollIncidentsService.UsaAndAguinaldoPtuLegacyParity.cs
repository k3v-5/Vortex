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
    public async Task<Result<PayrollLayoutUploadResultDto>> UploadPayrollUsaLayoutLegacyAsync(
        UploadPayrollUsaLayoutLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollLayoutUploadResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.TipoCambio <= 0m)
            return Result<PayrollLayoutUploadResultDto>.Failure("Debe ingresar un Tipo de Cambio", "MISSING_EXCHANGE_RATE");

        if (string.IsNullOrWhiteSpace(request.NombreArchivo))
            return Result<PayrollLayoutUploadResultDto>.Failure("Ocurrio un error al subir el archivo.", "MISSING_FILE");

        if (request.Rows == null || request.Rows.Count == 0)
            return Result<PayrollLayoutUploadResultDto>.Failure("El archivo de layout no contiene registros.", "EMPTY_ROWS");

        var rowErrors = new List<PayrollLayoutRowErrorDto>();
        for (int i = 0; i < request.Rows.Count; i++)
        {
            var r = request.Rows[i];
            if (string.IsNullOrWhiteSpace(r.Trabajador) || string.IsNullOrWhiteSpace(r.Concepto) || r.Importe <= 0m)
                rowErrors.Add(new PayrollLayoutRowErrorDto(i + 1, "Trabajador, concepto e importe positivo son obligatorios."));
        }

        if (rowErrors.Count > 0)
        {
            return Result<PayrollLayoutUploadResultDto>.Success(new PayrollLayoutUploadResultDto(
                false, 0, 0, "Se detectaron errores de validación en las filas del layout USA.", rowErrors));
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var header = new PayrollLegacyLayoutHeaderRecord
        {
            CompanyId = request.CompanyId,
            LayoutCategory = "USA",
            TipoSeleccion = "USA",
            IdPeriodo = 0,
            NombreArchivo = request.NombreArchivo.Trim(),
            TipoCambio = decimal.Round(request.TipoCambio, 6, MidpointRounding.AwayFromZero),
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

    public async Task<Result<IReadOnlyList<PayrollUsaLayoutHeaderLegacyDto>>> ListPayrollUsaLayoutHeadersLegacyAsync(
        int companyId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollUsaLayoutHeaderLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollLegacyLayoutHeaderRecords
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && h.LayoutCategory == "USA" && !h.IsDeleted);

        if (!string.IsNullOrWhiteSpace(user))
            query = query.Where(h => h.UsuarioCarga == user.Trim());

        var list = await query
            .OrderByDescending(h => h.Id)
            .Select(h => new PayrollUsaLayoutHeaderLegacyDto(
                h.Id, h.LayoutCategory, h.TipoCambio, h.NombreArchivo, h.UsuarioCarga, h.TotalInsertado, h.Estatus, h.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollUsaLayoutHeaderLegacyDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<AguinaldoIncidentImpactConfigDto>>> ListAguinaldoPtuIncidencesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AguinaldoIncidentImpactConfigDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var list = await _context.AguinaldoIncidentImpactConfigs
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.IncidentTypeCode)
            .Select(x => new AguinaldoIncidentImpactConfigDto(
                x.Id, x.CompanyId, x.IncidentTypeId, x.IncidentTypeCode, x.IncidentTypeName,
                x.DeductsFromAguinaldoDays, x.DeductsFromPtuDays, x.MaxForgivableAbsencesPerYear, x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AguinaldoIncidentImpactConfigDto>>.Success(list);
    }

    public async Task<Result<AguinaldoIncidentImpactConfigDto>> ToggleAguinaldoPtuIncidenceFlagLegacyAsync(
        int companyId,
        int id,
        string targetFlag,
        bool enabled,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AguinaldoIncidentImpactConfigDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var normalizedFlag = (targetFlag ?? string.Empty).Trim().ToUpperInvariant();
        if (normalizedFlag is not ("AGUINALDO" or "PTU"))
            return Result<AguinaldoIncidentImpactConfigDto>.Failure("Indicador de incidencia inválido.", "INVALID_FLAG");

        var entity = await _context.AguinaldoIncidentImpactConfigs
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
        {
            return Result<AguinaldoIncidentImpactConfigDto>.Failure(
                "No se pudo habilitar el concepto, por favor contacte a soporte.",
                "NOT_FOUND");
        }

        if (normalizedFlag == "AGUINALDO")
            entity.DeductsFromAguinaldoDays = enabled;
        else
            entity.DeductsFromPtuDays = enabled;

        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<AguinaldoIncidentImpactConfigDto>.Success(new AguinaldoIncidentImpactConfigDto(
            entity.Id, entity.CompanyId, entity.IncidentTypeId, entity.IncidentTypeCode,
            entity.IncidentTypeName, entity.DeductsFromAguinaldoDays, entity.DeductsFromPtuDays,
            entity.MaxForgivableAbsencesPerYear, entity.Status));
    }
}
