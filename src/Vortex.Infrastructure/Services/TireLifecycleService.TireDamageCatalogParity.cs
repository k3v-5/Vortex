using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleService
{
    private const string LegacyTireDamageLoadError = "No se pudo cargar la informacion, porfavor intentelo de nuevo o contactea soporte";
    private const string LegacyTireDamageSaveError = "No se pudo registrar su daño";
    private const string LegacyTireDamageDeleteError = "Ocurrió un error, por favor intentelo de nuevo o contacte a soporte.";

    public async Task<Result<IReadOnlyList<TireDamageClassificationDropdownItemDto>>> GetTireDamageClassificationDropdownAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TireDamageClassificationDropdownItemDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.TireDamageTypes
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted && d.IsActive)
            .OrderBy(d => d.Name)
            .Select(d => new TireDamageClassificationDropdownItemDto(d.Id, d.DamageCode, d.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireDamageClassificationDropdownItemDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<TireDamageCatalogLegacyItemDto>>> ListTireDamageCatalogLegacyAsync(
        int companyId,
        int? idFilter = null,
        string? nameFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TireDamageCatalogLegacyItemDto>>.Failure("Empresa requerida.");

        var classifications = _dbContext.TireDamageTypes
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        var query =
            from item in _dbContext.TireDamageCatalogItems.AsNoTracking()
            join cls in classifications on item.DamageClassificationId equals cls.Id into clsJoin
            from cls in clsJoin.DefaultIfEmpty()
            where item.CompanyId == companyId && !item.IsDeleted
            select new
            {
                item.Id,
                item.CompanyId,
                item.DamageClassificationId,
                ClassificationName = cls != null ? cls.Name : null,
                item.TreadPatternTypeId,
                item.Name,
                item.Description,
                item.Status
            };

        if (idFilter.HasValue && idFilter.Value > 0)
            query = query.Where(x => x.Id == idFilter.Value);

        if (!string.IsNullOrWhiteSpace(nameFilter))
        {
            var term = nameFilter.Trim().ToUpperInvariant();
            query = query.Where(x => x.Name.ToUpper().Contains(term));
        }

        var list = await query
            .OrderBy(x => x.Name)
            .Select(x => new TireDamageCatalogLegacyItemDto(
                x.Id,
                x.CompanyId,
                x.DamageClassificationId,
                x.ClassificationName,
                x.TreadPatternTypeId,
                x.Name,
                x.Description,
                x.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireDamageCatalogLegacyItemDto>>.Success(list);
    }

    public async Task<Result<TireDamageCatalogLegacyItemDto>> GetTireDamageCatalogLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireDamageCatalogLegacyItemDto>.Failure("Empresa requerida.");

        var item = await _dbContext.TireDamageCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (item == null)
            return Result<TireDamageCatalogLegacyItemDto>.Failure(LegacyTireDamageLoadError);

        string? classificationName = null;
        if (item.DamageClassificationId.HasValue && item.DamageClassificationId.Value > 0)
        {
            classificationName = await _dbContext.TireDamageTypes
                .AsNoTracking()
                .Where(t => t.Id == item.DamageClassificationId.Value && t.CompanyId == companyId && !t.IsDeleted)
                .Select(t => t.Name)
                .FirstOrDefaultAsync(ct);
        }

        return Result<TireDamageCatalogLegacyItemDto>.Success(new TireDamageCatalogLegacyItemDto(
            item.Id,
            item.CompanyId,
            item.DamageClassificationId,
            classificationName,
            item.TreadPatternTypeId,
            item.Name,
            item.Description,
            item.Status,
            string.Empty));
    }

    public async Task<Result<TireDamageCatalogLegacyItemDto>> SaveTireDamageCatalogLegacyAsync(
        int companyId,
        SaveTireDamageCatalogLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireDamageCatalogLegacyItemDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<TireDamageCatalogLegacyItemDto>.Failure(LegacyTireDamageSaveError);

        string? classificationName = null;
        if (request.DamageClassificationId.HasValue && request.DamageClassificationId.Value > 0)
        {
            var cls = await _dbContext.TireDamageTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    t => t.Id == request.DamageClassificationId.Value && t.CompanyId == companyId && !t.IsDeleted, ct);
            if (cls == null)
                return Result<TireDamageCatalogLegacyItemDto>.Failure(LegacyTireDamageSaveError);
            classificationName = cls.Name;
        }

        var normalizedName = request.Name.Trim().ToUpperInvariant();
        var description = request.Description?.Trim() ?? string.Empty;
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        TireDamageCatalogItem? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.TireDamageCatalogItems
                .FirstOrDefaultAsync(d => d.Id == request.Id && d.CompanyId == companyId && !d.IsDeleted, ct);
            if (entity == null)
                return Result<TireDamageCatalogLegacyItemDto>.Failure(LegacyTireDamageSaveError);

            entity.Name = normalizedName;
            entity.Description = description;
            entity.DamageClassificationId = request.DamageClassificationId is > 0 ? request.DamageClassificationId : null;
            entity.TreadPatternTypeId = request.TreadPatternTypeId is > 0 ? request.TreadPatternTypeId : null;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = performer;
        }
        else
        {
            entity = new TireDamageCatalogItem
            {
                CompanyId = companyId,
                DamageClassificationId = request.DamageClassificationId is > 0 ? request.DamageClassificationId : null,
                TreadPatternTypeId = request.TreadPatternTypeId is > 0 ? request.TreadPatternTypeId : null,
                Name = normalizedName,
                Description = description,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.TireDamageCatalogItems.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<TireDamageCatalogLegacyItemDto>.Success(new TireDamageCatalogLegacyItemDto(
            entity.Id,
            entity.CompanyId,
            entity.DamageClassificationId,
            classificationName,
            entity.TreadPatternTypeId,
            entity.Name,
            entity.Description,
            entity.Status,
            "El daño se registró correctamente"));
    }

    public async Task<Result<string>> DeleteTireDamageCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.TireDamageCatalogItems
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure(LegacyTireDamageDeleteError);

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro se ha eliminado.");
    }
}
