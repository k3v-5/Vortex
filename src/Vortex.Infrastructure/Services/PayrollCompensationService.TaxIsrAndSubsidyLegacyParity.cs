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
    // ─── abcNominaTablaISR.aspx (L368) ───

    public async Task<Result<IReadOnlyList<PayrollTaxIsrBracketLegacyDto>>> ListIsrBracketsLegacyAsync(
        int companyId, string? periodicidad = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollTaxIsrBracketLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollTaxIsrBracketLegacyRecords
            .AsNoTracking()
            .Where(x => (x.CompanyId == companyId || x.CompanyId == 0) && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(periodicidad) && !string.Equals(periodicidad.Trim(), "0", StringComparison.Ordinal))
        {
            var p = periodicidad.Trim().ToUpperInvariant();
            query = query.Where(x => x.Periodicidad.ToUpper() == p);
        }

        var items = await query
            .OrderBy(x => x.Periodicidad)
            .ThenBy(x => x.LimiteInferior)
            .Select(x => new PayrollTaxIsrBracketLegacyDto(
                x.Id, x.VigenteDesde, x.Periodicidad, x.LimiteInferior, x.CuotaFija, x.Porcentaje, x.CompanyId, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollTaxIsrBracketLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollTaxIsrBracketLegacyDto>> GetIsrBracketByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollTaxIsrBracketLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollTaxIsrBracketLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => (x.CompanyId == companyId || x.CompanyId == 0) && x.Id == id && !x.IsDeleted, ct);

        return entity == null
            ? Result<PayrollTaxIsrBracketLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<PayrollTaxIsrBracketLegacyDto>.Success(new PayrollTaxIsrBracketLegacyDto(
                entity.Id, entity.VigenteDesde, entity.Periodicidad, entity.LimiteInferior, entity.CuotaFija, entity.Porcentaje, entity.CompanyId, null));
    }

    public async Task<Result<PayrollTaxIsrBracketLegacyDto>> SaveIsrBracketLegacyAsync(
        SavePayrollTaxIsrBracketLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollTaxIsrBracketLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Periodicidad) || request.VigenteDesde == default || request.LimiteInferior < 0m || request.Porcentaje < 0m)
            return Result<PayrollTaxIsrBracketLegacyDto>.Failure(
                "No se pudo guardado el registro, por favor contacte a soporte.", "INVALID_ISR_DATA");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollTaxIsrBracketLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollTaxIsrBracketLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (entity == null)
                return Result<PayrollTaxIsrBracketLegacyDto>.Failure("No se pudo guardado el registro, por favor contacte a soporte.", "NOT_FOUND");
        }
        else
        {
            entity = new PayrollTaxIsrBracketLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            await _context.PayrollTaxIsrBracketLegacyRecords.AddAsync(entity, ct);
        }

        entity.VigenteDesde = request.VigenteDesde.Date;
        entity.Periodicidad = request.Periodicidad.Trim().ToUpperInvariant();
        entity.LimiteInferior = request.LimiteInferior;
        entity.CuotaFija = request.CuotaFija;
        entity.Porcentaje = request.Porcentaje;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollTaxIsrBracketLegacyDto>.Success(new PayrollTaxIsrBracketLegacyDto(
            entity.Id, entity.VigenteDesde, entity.Periodicidad, entity.LimiteInferior, entity.CuotaFija, entity.Porcentaje, entity.CompanyId,
            "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteIsrBracketLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollTaxIsrBracketLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    public async Task<Result<bool>> CanUserModifyIsrLegacyAsync(
        int companyId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<bool>.Failure("Empresa requerida.", "INVALID_COMPANY");
        var cleanUser = (user ?? string.Empty).Trim();
        bool canModify = !string.IsNullOrWhiteSpace(cleanUser)
            && (cleanUser.Contains("admin", StringComparison.OrdinalIgnoreCase)
                || cleanUser.Contains("fiscal", StringComparison.OrdinalIgnoreCase)
                || cleanUser.Contains("nomina", StringComparison.OrdinalIgnoreCase));
        return Result<bool>.Success(canModify);
    }

    // ─── abcNominaTablaSubsidioEmpleo.aspx (L369) ───

    public async Task<Result<IReadOnlyList<PayrollEmploymentSubsidyBracketLegacyDto>>> ListEmploymentSubsidiesLegacyAsync(
        int companyId, string? periodicidad = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollEmploymentSubsidyBracketLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollEmploymentSubsidyBracketLegacyRecords
            .AsNoTracking()
            .Where(x => (x.CompanyId == companyId || x.CompanyId == 0) && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(periodicidad) && !string.Equals(periodicidad.Trim(), "0", StringComparison.Ordinal))
        {
            var p = periodicidad.Trim().ToUpperInvariant();
            query = query.Where(x => x.Periodicidad.ToUpper() == p);
        }

        var items = await query
            .OrderBy(x => x.Periodicidad)
            .ThenBy(x => x.LimiteInferior)
            .Select(x => new PayrollEmploymentSubsidyBracketLegacyDto(
                x.Id, x.VigenteDesde, x.Periodicidad, x.LimiteInferior, x.Subsidio, x.CompanyId, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollEmploymentSubsidyBracketLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollEmploymentSubsidyBracketLegacyDto>> GetEmploymentSubsidyByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollEmploymentSubsidyBracketLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollEmploymentSubsidyBracketLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => (x.CompanyId == companyId || x.CompanyId == 0) && x.Id == id && !x.IsDeleted, ct);

        return entity == null
            ? Result<PayrollEmploymentSubsidyBracketLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<PayrollEmploymentSubsidyBracketLegacyDto>.Success(new PayrollEmploymentSubsidyBracketLegacyDto(
                entity.Id, entity.VigenteDesde, entity.Periodicidad, entity.LimiteInferior, entity.Subsidio, entity.CompanyId, null));
    }

    public async Task<Result<PayrollEmploymentSubsidyBracketLegacyDto>> SaveEmploymentSubsidyLegacyAsync(
        SavePayrollEmploymentSubsidyBracketLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollEmploymentSubsidyBracketLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Periodicidad) || request.VigenteDesde == default || request.LimiteInferior < 0m || request.Subsidio < 0m)
            return Result<PayrollEmploymentSubsidyBracketLegacyDto>.Failure(
                "No se pudo guardar el registro, por favor contacte a soporte.", "INVALID_SUBSIDY_DATA");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollEmploymentSubsidyBracketLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollEmploymentSubsidyBracketLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (entity == null)
                return Result<PayrollEmploymentSubsidyBracketLegacyDto>.Failure("No se pudo guardar el registro, por favor contacte a soporte.", "NOT_FOUND");
        }
        else
        {
            entity = new PayrollEmploymentSubsidyBracketLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            await _context.PayrollEmploymentSubsidyBracketLegacyRecords.AddAsync(entity, ct);
        }

        entity.VigenteDesde = request.VigenteDesde.Date;
        entity.Periodicidad = request.Periodicidad.Trim().ToUpperInvariant();
        entity.LimiteInferior = request.LimiteInferior;
        entity.Subsidio = request.Subsidio;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollEmploymentSubsidyBracketLegacyDto>.Success(new PayrollEmploymentSubsidyBracketLegacyDto(
            entity.Id, entity.VigenteDesde, entity.Periodicidad, entity.LimiteInferior, entity.Subsidio, entity.CompanyId,
            "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteEmploymentSubsidyLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollEmploymentSubsidyBracketLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }
}
