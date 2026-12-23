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

public partial class WorkshopService
{
    public async Task<Result<IReadOnlyList<ServiceTypeCatalogLegacyDto>>> ListServiceTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ServiceTypeCatalogLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.ServiceTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.Code.ToUpper().Contains(term) ||
                x.Name.ToUpper().Contains(term) ||
                (x.Corridor != null && x.Corridor.ToUpper().Contains(term)));
        }

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => MapServiceTypeDto(x, ""))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ServiceTypeCatalogLegacyDto>>.Success(items);
    }

    public async Task<Result<ServiceTypeCatalogLegacyDto>> GetServiceTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ServiceTypeCatalogLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (id <= 0)
            return Result<ServiceTypeCatalogLegacyDto>.Failure("Tipo de servicio no encontrado.", "NOT_FOUND");

        var entity = await _dbContext.ServiceTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        return entity is null
            ? Result<ServiceTypeCatalogLegacyDto>.Failure("Tipo de servicio no encontrado.", "NOT_FOUND")
            : Result<ServiceTypeCatalogLegacyDto>.Success(MapServiceTypeDto(entity, ""));
    }

    public async Task<Result<ServiceTypeCatalogLegacyDto>> SaveServiceTypeLegacyAsync(
        int companyId,
        SaveServiceTypeCatalogLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ServiceTypeCatalogLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var codigo = (request.Codigo ?? string.Empty).Trim().ToUpperInvariant();
        var nombre = (request.Nombre ?? string.Empty).Trim();
        var corredor = string.IsNullOrWhiteSpace(request.Corredor) ? null : request.Corredor.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        if (string.IsNullOrWhiteSpace(codigo) || codigo.Length > 20)
            return Result<ServiceTypeCatalogLegacyDto>.Failure("Ingresar el Código.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50)
            return Result<ServiceTypeCatalogLegacyDto>.Failure("Ingresar el Nombre.", "VALIDATION_ERROR");

        if (corredor is not null && corredor.Length > 20)
            return Result<ServiceTypeCatalogLegacyDto>.Failure("El Corredor no puede superar 20 caracteres.", "VALIDATION_ERROR");

        var nombreUpper = nombre.ToUpperInvariant();
        var duplicate = await _dbContext.ServiceTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.CompanyId == companyId &&
                !x.IsDeleted &&
                x.Id != request.Id &&
                (x.Code.ToUpper() == codigo || x.Name.ToUpper() == nombreUpper), ct);

        if (duplicate)
            return Result<ServiceTypeCatalogLegacyDto>.Failure("Ya existe un tipo de servicio activo con ese código o nombre.", "CONFLICT");

        var now = DateTime.UtcNow;
        ServiceTypeCatalogRecord? entity;
        string msg;

        if (request.Id > 0)
        {
            entity = await _dbContext.ServiceTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (entity is null)
                return Result<ServiceTypeCatalogLegacyDto>.Failure("Tipo de servicio no encontrado.", "NOT_FOUND");

            entity.Code = codigo;
            entity.Name = nombre;
            entity.Corridor = corredor;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            msg = "Tipo de servicio actualizado correctamente.";
        }
        else
        {
            entity = new ServiceTypeCatalogRecord
            {
                CompanyId = companyId,
                Code = codigo,
                Name = nombre,
                Corridor = corredor,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.ServiceTypeCatalogRecords.Add(entity);
            msg = "Tipo de servicio registrado correctamente.";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ServiceTypeCatalogLegacyDto>.Success(MapServiceTypeDto(entity, msg));
    }

    public async Task<Result<string>> DeleteServiceTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.ServiceTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de servicio no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Tipo de servicio eliminado correctamente.");
    }

    private static ServiceTypeCatalogLegacyDto MapServiceTypeDto(ServiceTypeCatalogRecord e, string message) =>
        new(e.Id, e.CompanyId, e.Code, e.Name, e.Corridor, e.Status, message);
}
