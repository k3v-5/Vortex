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
    public async Task<Result<IReadOnlyList<TireTypeCatalogLegacyDto>>> ListTireTypesLegacyAsync(
        int companyId,
        int? id = null,
        string? nombre = null,
        string? marca = null,
        string? modelo = null,
        string? medida = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TireTypeCatalogLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TireTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.Status == "ACTIVO");

        if (id.HasValue && id.Value > 0)
            query = query.Where(t => t.Id == id.Value);
        if (!string.IsNullOrWhiteSpace(nombre))
            query = query.Where(t => t.Name.ToLower().Contains(nombre.Trim().ToLowerInvariant()));
        if (!string.IsNullOrWhiteSpace(marca))
            query = query.Where(t => t.Brand.ToLower().Contains(marca.Trim().ToLowerInvariant()));
        if (!string.IsNullOrWhiteSpace(modelo))
            query = query.Where(t => t.Model.ToLower().Contains(modelo.Trim().ToLowerInvariant()));
        if (!string.IsNullOrWhiteSpace(medida))
            query = query.Where(t => t.Size.ToLower().Contains(medida.Trim().ToLowerInvariant()));

        var list = await query
            .OrderBy(t => t.Name)
            .Select(t => new TireTypeCatalogLegacyDto(
                t.Id,
                t.CompanyId,
                t.Name,
                t.Brand,
                t.Model,
                t.ConstructionType,
                t.Size,
                t.MaxLoad,
                t.MaxSpeed,
                t.InitialDepth32nds,
                t.EstimatedUsefulLifeKm,
                t.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireTypeCatalogLegacyDto>>.Success(list);
    }

    public async Task<Result<TireTypeCatalogLegacyDto>> GetTireTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireTypeCatalogLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.TireTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Status == "ACTIVO" && t.Id == id, ct);

        if (entity is null)
            return Result<TireTypeCatalogLegacyDto>.Failure("Tipo de llanta no encontrado.", "NOT_FOUND");

        return Result<TireTypeCatalogLegacyDto>.Success(MapTireTypeCatalogDto(entity, string.Empty));
    }

    public async Task<Result<TireTypeCatalogLegacyDto>> SaveTireTypeLegacyAsync(
        int companyId,
        SaveTireTypeCatalogLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireTypeCatalogLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Marca))
            return Result<TireTypeCatalogLegacyDto>.Failure("La marca es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.Modelo))
            return Result<TireTypeCatalogLegacyDto>.Failure("El modelo es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.Medida))
            return Result<TireTypeCatalogLegacyDto>.Failure("La medida es obligatoria.");
        if (request.ProfundidadInicial < 0 || request.ProfundidadInicial > 32)
            return Result<TireTypeCatalogLegacyDto>.Failure("La profundidad inicial debe estar entre 0 y 32 (32avos).");
        if (request.VidaUtilEstimadaKm < 0m)
            return Result<TireTypeCatalogLegacyDto>.Failure("La vida útil estimada en KM debe ser mayor o igual a 0.");

        var brand = request.Marca.Trim().ToUpperInvariant();
        var model = request.Modelo.Trim().ToUpperInvariant();
        var size = request.Medida.Trim().ToUpperInvariant();
        var construction = request.TipoConstruccion?.Trim().ToUpperInvariant() ?? string.Empty;
        var speed = request.VelMax?.Trim().ToUpperInvariant() ?? string.Empty;
        var composed = string.Join(" ", new[]
        {
            brand, model, size, request.CargaMax?.ToString() ?? string.Empty, speed
        }.Where(s => !string.IsNullOrWhiteSpace(s)));
        var name = string.IsNullOrWhiteSpace(request.Nombre)
            ? composed
            : request.Nombre.Trim().ToUpperInvariant();

        var duplicate = await _dbContext.TireTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(
                t => !t.IsDeleted
                     && t.CompanyId == companyId
                     && t.Status == "ACTIVO"
                     && t.Name.ToUpper() == name
                     && t.Id != request.Id,
                ct);

        if (duplicate)
            return Result<TireTypeCatalogLegacyDto>.Failure($"Ya existe un tipo de llanta registrado con nombre '{name}'.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        TireTypeCatalogRecord entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.TireTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Status == "ACTIVO" && t.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
                return Result<TireTypeCatalogLegacyDto>.Failure("Tipo de llanta no encontrado.", "NOT_FOUND");

            entity.Name = name;
            entity.Brand = brand;
            entity.Model = model;
            entity.ConstructionType = construction;
            entity.Size = size;
            entity.MaxLoad = request.CargaMax;
            entity.MaxSpeed = speed;
            entity.InitialDepth32nds = request.ProfundidadInicial;
            entity.EstimatedUsefulLifeKm = request.VidaUtilEstimadaKm;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new TireTypeCatalogRecord
            {
                CompanyId = companyId,
                Name = name,
                Brand = brand,
                Model = model,
                ConstructionType = construction,
                Size = size,
                MaxLoad = request.CargaMax,
                MaxSpeed = speed,
                InitialDepth32nds = request.ProfundidadInicial,
                EstimatedUsefulLifeKm = request.VidaUtilEstimadaKm,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };

            await _dbContext.TireTypeCatalogRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireTypeCatalogLegacyDto>.Success(
            MapTireTypeCatalogDto(entity, "El registro fue guardado correctamente."));
    }

    public async Task<Result<string>> DeleteTireTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.TireTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Status == "ACTIVO" && t.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de llanta no encontrado.", "NOT_FOUND");

        var usedInTires = await _dbContext.TireAssetCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.TireTypeId == id, ct);
        var usedInRetread = !usedInTires && await _dbContext.TireRetreadOrderDetailItems
            .IgnoreQueryFilters()
            .AnyAsync(d => !d.IsDeleted && d.CompanyId == companyId
                && _dbContext.TireAssetCatalogRecords.IgnoreQueryFilters()
                    .Any(a => a.Id == d.TireId && a.TireTypeId == id), ct);
        var usedInProducts = !usedInTires && !usedInRetread && await _dbContext.ProductMasterLegacyRecords
            .IgnoreQueryFilters()
            .AnyAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.TireTypeId == id, ct);

        if (usedInTires || usedInRetread || usedInProducts)
            return Result<string>.Failure("No se puede eliminar el tipo de llanta porque está asignado a llantas, renovados o productos activos.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fue eliminado correctamente.");
    }

    private static TireTypeCatalogLegacyDto MapTireTypeCatalogDto(TireTypeCatalogRecord entity, string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Brand,
            entity.Model,
            entity.ConstructionType,
            entity.Size,
            entity.MaxLoad,
            entity.MaxSpeed,
            entity.InitialDepth32nds,
            entity.EstimatedUsefulLifeKm,
            entity.Status,
            message);
}
