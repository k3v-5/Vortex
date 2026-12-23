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

public partial class PayrollService
{
    public async Task<Result<IReadOnlyList<PayrollWeekTypeLegacyDto>>> ListWeekTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollWeekTypeLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollWeekTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.Name.ToUpper().Contains(term) ||
                (x.Description != null && x.Description.ToUpper().Contains(term)));
        }

        var items = await query
            .OrderBy(x => x.Id)
            .Select(x => MapWeekTypeDto(x, ""))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollWeekTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollWeekTypeLegacyDto>> GetWeekTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollWeekTypeLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (id <= 0)
            return Result<PayrollWeekTypeLegacyDto>.Failure("Tipo de semana no encontrado.", "NOT_FOUND");

        var entity = await _dbContext.PayrollWeekTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        return entity is null
            ? Result<PayrollWeekTypeLegacyDto>.Failure("Tipo de semana no encontrado.", "NOT_FOUND")
            : Result<PayrollWeekTypeLegacyDto>.Success(MapWeekTypeDto(entity, ""));
    }

    public async Task<Result<PayrollWeekTypeLegacyDto>> SaveWeekTypeLegacyAsync(
        int companyId,
        SavePayrollWeekTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollWeekTypeLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var nombre = (request.Nombre ?? string.Empty).Trim();
        var descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 100)
            return Result<PayrollWeekTypeLegacyDto>.Failure("El campo Nombre es requerido y máximo 100 caracteres.", "VALIDATION_ERROR");

        if (descripcion is not null && descripcion.Length > 500)
            return Result<PayrollWeekTypeLegacyDto>.Failure("La Descripción no puede superar 500 caracteres.", "VALIDATION_ERROR");

        var nombreUpper = nombre.ToUpperInvariant();
        var duplicate = await _dbContext.PayrollWeekTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.CompanyId == companyId &&
                !x.IsDeleted &&
                x.Id != request.Id &&
                x.Name.ToUpper() == nombreUpper, ct);

        if (duplicate)
            return Result<PayrollWeekTypeLegacyDto>.Failure("Ya existe un tipo de semana activo con ese nombre.", "CONFLICT");

        var now = DateTime.UtcNow;
        PayrollWeekTypeCatalogRecord? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.PayrollWeekTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (entity is null)
                return Result<PayrollWeekTypeLegacyDto>.Failure("Tipo de semana no encontrado.", "NOT_FOUND");

            entity.Name = nombre;
            entity.Description = descripcion;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new PayrollWeekTypeCatalogRecord
            {
                CompanyId = companyId,
                Name = nombre,
                Description = descripcion,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.PayrollWeekTypeCatalogRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollWeekTypeLegacyDto>.Success(MapWeekTypeDto(entity, "Registro guardado correctamente"));
    }

    public async Task<Result<string>> DeleteWeekTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.PayrollWeekTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de semana no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente");
    }

    private static PayrollWeekTypeLegacyDto MapWeekTypeDto(PayrollWeekTypeCatalogRecord e, string message) =>
        new(e.Id, e.CompanyId, e.Name, e.Description, e.Status, message);
}
