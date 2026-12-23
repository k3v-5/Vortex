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

public partial class TireLifecycleService
{
    public async Task<Result<IReadOnlyList<TireUsageTypeLegacyDto>>> ListTireUsageTypesLegacyAsync(
        int companyId,
        int? idFilter = null,
        string? nombre = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TireUsageTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TireUsageTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.CompanyId == companyId && u.Status == "ACTIVO");

        if (idFilter.HasValue && idFilter.Value > 0)
            query = query.Where(u => u.Id == idFilter.Value);

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var term = nombre.Trim().ToLowerInvariant();
            query = query.Where(u => u.Name.ToLower().Contains(term) || u.Description.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(u => u.Name)
            .Select(u => new TireUsageTypeLegacyDto(
                u.Id,
                u.CompanyId,
                u.Name,
                u.Description,
                u.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireUsageTypeLegacyDto>>.Success(list);
    }

    public async Task<Result<TireUsageTypeLegacyDto>> GetTireUsageTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireUsageTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.TireUsageTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => !u.IsDeleted && u.CompanyId == companyId && u.Id == id, ct);

        if (entity is null)
            return Result<TireUsageTypeLegacyDto>.Failure("Tipo de uso de llanta no encontrado.", "NOT_FOUND");

        return Result<TireUsageTypeLegacyDto>.Success(new TireUsageTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.Status,
            string.Empty));
    }

    public async Task<Result<TireUsageTypeLegacyDto>> SaveTireUsageTypeLegacyAsync(
        int companyId,
        SaveTireUsageTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireUsageTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<TireUsageTypeLegacyDto>.Failure("El nombre del tipo de uso es requerido.");

        var normalizedName = request.Nombre.Trim();
        var editingId = request.Id ?? 0;

        var duplicate = await _dbContext.TireUsageTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(u => !u.IsDeleted && u.CompanyId == companyId && u.Id != editingId &&
                           u.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicate)
            return Result<TireUsageTypeLegacyDto>.Failure(
                $"Ya existe un tipo de uso con el nombre '{normalizedName}'.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        TireUsageTypeCatalogRecord entity;

        if (editingId > 0)
        {
            var found = await _dbContext.TireUsageTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.CompanyId == companyId && u.Id == editingId, ct);

            if (found is null)
                return Result<TireUsageTypeLegacyDto>.Failure("Tipo de uso de llanta no encontrado.", "NOT_FOUND");

            entity = found;
            entity.Name = normalizedName;
            if (request.Description is not null)
                entity.Description = request.Description.Trim();
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new TireUsageTypeCatalogRecord
            {
                CompanyId = companyId,
                Name = normalizedName,
                Description = request.Description?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.TireUsageTypeCatalogRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<TireUsageTypeLegacyDto>.Success(new TireUsageTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.Status,
            "El Tipo de Uso se agregó correcamente"));
    }

    public async Task<Result<string>> DeleteTireUsageTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("Debe seleccionar un registro para poder eliminarlo");

        var entity = await _dbContext.TireUsageTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => !u.IsDeleted && u.CompanyId == companyId && u.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de uso de llanta no encontrado.", "NOT_FOUND");

        var inUse = await _dbContext.TireAssetCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.UsageTypeId == id, ct);

        if (inUse)
            return Result<string>.Failure(
                "No se puede eliminar el tipo de uso porque está ligado a llantas registradas.", "CONFLICT");

        entity.IsDeleted = true;
        entity.Status = "BAJA";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("El registro se ha eliminado.");
    }
}
