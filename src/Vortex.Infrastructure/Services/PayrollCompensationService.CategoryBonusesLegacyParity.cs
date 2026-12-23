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
    public async Task<Result<IReadOnlyList<PayrollCategoryLegacyDto>>> ListPayrollCategoriesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollCategoryLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollCategoryCatalogLegacyRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.Nombre)
            .Select(c => new PayrollCategoryLegacyDto(
                c.Id, c.Nombre, c.IdNominaAsociada, c.Sdi, c.SueldoSemanal, c.SueldoMensual, c.CompanyId, "OK"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollCategoryLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollCategoryLegacyDto>> SavePayrollCategoryLegacyAsync(
        SavePayrollCategoryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollCategoryLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Nombre) || request.IdNominaAsociada <= 0)
            return Result<PayrollCategoryLegacyDto>.Failure("El nombre de la categoría y la nómina asociada son requeridos.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollCategoryCatalogLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.PayrollCategoryCatalogLegacyRecords
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);
            if (existing == null)
                return Result<PayrollCategoryLegacyDto>.Failure("Categoría no encontrada.", "NOT_FOUND");

            existing.Nombre = request.Nombre.Trim();
            existing.IdNominaAsociada = request.IdNominaAsociada;
            existing.Sdi = request.Sdi;
            existing.SueldoSemanal = request.SueldoSemanal;
            existing.SueldoMensual = request.SueldoMensual;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new PayrollCategoryCatalogLegacyRecord
            {
                Nombre = request.Nombre.Trim(),
                IdNominaAsociada = request.IdNominaAsociada,
                Sdi = request.Sdi,
                SueldoSemanal = request.SueldoSemanal,
                SueldoMensual = request.SueldoMensual,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollCategoryCatalogLegacyRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);
        return Result<PayrollCategoryLegacyDto>.Success(new PayrollCategoryLegacyDto(
            entity.Id, entity.Nombre, entity.IdNominaAsociada, entity.Sdi, entity.SueldoSemanal, entity.SueldoMensual, entity.CompanyId,
            "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeletePayrollCategoryLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.PayrollCategoryCatalogLegacyRecords
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (existing == null)
            return Result<string>.Failure("Categoría no encontrada.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    public async Task<Result<IReadOnlyList<PayrollCategoryBonusLegacyDto>>> ListPayrollCategoryBonusesLegacyAsync(
        int companyId,
        int categoryId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollCategoryBonusLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollCategoryBonusLegacyRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && b.IdCategoria == categoryId && !b.IsDeleted)
            .OrderBy(b => b.Id)
            .Select(b => new PayrollCategoryBonusLegacyDto(
                b.Id, b.IdCategoria, b.IdConceptoPercepcion, b.ConceptoNombre, b.Importe, b.CompanyId, "OK"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollCategoryBonusLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollCategoryBonusLegacyDto>> SavePayrollCategoryBonusLegacyAsync(
        SavePayrollCategoryBonusLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollCategoryBonusLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdCategoria <= 0 || request.IdConceptoPercepcion <= 0 || request.Importe < 0m)
            return Result<PayrollCategoryBonusLegacyDto>.Failure("Categoría, concepto e importe no negativo son requeridos.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var conceptName = string.IsNullOrWhiteSpace(request.ConceptoNombre) ? $"CONCEPTO-{request.IdConceptoPercepcion}" : request.ConceptoNombre.Trim();
        PayrollCategoryBonusLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.PayrollCategoryBonusLegacyRecords
                .FirstOrDefaultAsync(b => b.Id == request.Id && b.CompanyId == request.CompanyId && !b.IsDeleted, ct);
            if (existing == null)
                return Result<PayrollCategoryBonusLegacyDto>.Failure("Bono de categoría no encontrado.", "NOT_FOUND");

            existing.IdCategoria = request.IdCategoria;
            existing.IdConceptoPercepcion = request.IdConceptoPercepcion;
            existing.ConceptoNombre = conceptName;
            existing.Importe = request.Importe;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new PayrollCategoryBonusLegacyRecord
            {
                IdCategoria = request.IdCategoria,
                IdConceptoPercepcion = request.IdConceptoPercepcion,
                ConceptoNombre = conceptName,
                Importe = request.Importe,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollCategoryBonusLegacyRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);
        return Result<PayrollCategoryBonusLegacyDto>.Success(new PayrollCategoryBonusLegacyDto(
            entity.Id, entity.IdCategoria, entity.IdConceptoPercepcion, entity.ConceptoNombre, entity.Importe, entity.CompanyId,
            "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeletePayrollCategoryBonusLegacyAsync(
        int companyId,
        int bonusId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.PayrollCategoryBonusLegacyRecords
            .FirstOrDefaultAsync(b => b.Id == bonusId && b.CompanyId == companyId && !b.IsDeleted, ct);
        if (existing == null)
            return Result<string>.Failure("Bono de categoría no encontrado.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }
}
