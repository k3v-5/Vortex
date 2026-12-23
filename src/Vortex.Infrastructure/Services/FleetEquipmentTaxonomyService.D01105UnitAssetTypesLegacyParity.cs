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

public partial class FleetEquipmentTaxonomyService
{
    public async Task<Result<IReadOnlyList<UnitAssetTypeCatalogDto>>> ListUnitAssetTypesLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitAssetTypeCatalogDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _dbContext.FleetUnitAssetTypeCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(x => x.Code.Contains(term) || x.Name.ToUpper().Contains(term));
        }

        IReadOnlyList<UnitAssetTypeCatalogDto> items = await query
            .OrderBy(x => x.Name)
            .Select(x => new UnitAssetTypeCatalogDto(x.Id, x.CompanyId, x.Code, x.Name, x.SubType, x.Description, x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitAssetTypeCatalogDto>>.Success(items);
    }

    public async Task<Result<UnitAssetTypeCatalogDto>> GetUnitAssetTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitAssetTypeCatalogDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await _dbContext.FleetUnitAssetTypeCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO", ct);

        return item is null
            ? Result<UnitAssetTypeCatalogDto>.Failure("Tipo de activo de unidad no encontrado.", "NOT_FOUND")
            : Result<UnitAssetTypeCatalogDto>.Success(MapUnitAssetTypeDto(item));
    }

    public async Task<Result<UnitAssetTypeCatalogDto>> SaveUnitAssetTypeLegacyAsync(
        int companyId,
        SaveUnitAssetTypeCatalogRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitAssetTypeCatalogDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var normalizedSubType = request.SubType?.Trim().ToUpperInvariant() ?? string.Empty;
        if (normalizedSubType is not ("CONMOTOR" or "ARRASTRE"))
            return Result<UnitAssetTypeCatalogDto>.Failure("SubTipo inválido. Use CONMOTOR o ARRASTRE.", "VALIDATION");

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var cleanName = request.Name.Trim();
        var cleanDescription = request.Description?.Trim() ?? string.Empty;
        var editingId = request.Id ?? 0;

        var duplicateCode = await _dbContext.FleetUnitAssetTypeCatalogItems
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.CompanyId == companyId &&
                !x.IsDeleted &&
                x.Status == "ACTIVO" &&
                x.Id != editingId &&
                x.Code == normalizedCode, ct);

        if (duplicateCode)
            return Result<UnitAssetTypeCatalogDto>.Failure($"Ya existe un tipo de activo activo con código {normalizedCode}.", "DUPLICATE_CODE");

        var actor = string.IsNullOrWhiteSpace(user) ? (string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()) : user.Trim();
        var now = DateTime.UtcNow;
        FleetUnitAssetTypeCatalogItem? entity;

        if (editingId > 0)
        {
            entity = await _dbContext.FleetUnitAssetTypeCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == editingId && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (entity is null)
                return Result<UnitAssetTypeCatalogDto>.Failure("Tipo de activo de unidad no encontrado.", "NOT_FOUND");

            entity.Code = normalizedCode;
            entity.Name = cleanName;
            entity.SubType = normalizedSubType;
            entity.Description = cleanDescription;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new FleetUnitAssetTypeCatalogItem
            {
                CompanyId = companyId,
                Code = normalizedCode,
                Name = cleanName,
                SubType = normalizedSubType,
                Description = cleanDescription,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.FleetUnitAssetTypeCatalogItems.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<UnitAssetTypeCatalogDto>.Success(MapUnitAssetTypeDto(entity));
    }

    public async Task<Result<string>> DeleteUnitAssetTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _dbContext.FleetUnitAssetTypeCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de activo de unidad no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Tipo de Activo Eliminado Correctamente");
    }

    private static UnitAssetTypeCatalogDto MapUnitAssetTypeDto(FleetUnitAssetTypeCatalogItem e) =>
        new(e.Id, e.CompanyId, e.Code, e.Name, e.SubType, e.Description, e.Status);
}
