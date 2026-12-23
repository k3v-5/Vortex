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

public partial class TrailerInterchangeService
{
    public async Task<Result<IReadOnlyList<TrailerExchangeUnitCatalogDto>>> ListExchangeUnitCatalogLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TrailerExchangeUnitCatalogDto>>.Failure("La empresa es obligatoria.", "VALIDATION_ERROR");

        var query = _context.TrailerExchangeUnitCatalogs
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(x => x.UnitTypeName.ToUpper().Contains(term) || x.ExchangeCategory.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.ExchangeCategory)
            .ThenBy(x => x.UnitTypeName)
            .Select(x => MapExchangeCatalogDto(x))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TrailerExchangeUnitCatalogDto>>.Success(items);
    }

    public async Task<Result<TrailerExchangeUnitCatalogDto>> GetExchangeUnitCatalogByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<TrailerExchangeUnitCatalogDto>.Failure("Empresa e identificador válidos son obligatorios.", "VALIDATION_ERROR");

        var item = await _context.TrailerExchangeUnitCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (item is null)
            return Result<TrailerExchangeUnitCatalogDto>.Failure($"Tipo de unidad para intercambio {id} no encontrado.", "NOT_FOUND");

        return Result<TrailerExchangeUnitCatalogDto>.Success(MapExchangeCatalogDto(item));
    }

    public async Task<Result<TrailerExchangeUnitCatalogDto>> SaveExchangeUnitCatalogLegacyAsync(
        SaveTrailerExchangeUnitCatalogRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<TrailerExchangeUnitCatalogDto>.Failure("La empresa es obligatoria.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.UnitTypeName))
            return Result<TrailerExchangeUnitCatalogDto>.Failure("El tipo de unidad es requerido.", "VALIDATION_ERROR");
        if (request.AxleCount is < 1 or > 20)
            return Result<TrailerExchangeUnitCatalogDto>.Failure("El número de ejes debe estar entre 1 y 20.", "VALIDATION_ERROR");

        var category = request.ExchangeCategory?.Trim().ToUpperInvariant() ?? string.Empty;
        if (category != "TRACTO" && category != "CAJA")
            return Result<TrailerExchangeUnitCatalogDto>.Failure("El tipo de intercambio debe ser TRACTO o CAJA.", "VALIDATION_ERROR");

        var typeName = request.UnitTypeName.Trim().ToUpperInvariant();
        var duplicateExists = await _context.TrailerExchangeUnitCatalogs
            .AsNoTracking()
            .AnyAsync(x =>
                x.CompanyId == request.CompanyId &&
                !x.IsDeleted &&
                x.Id != request.Id &&
                x.ExchangeCategory == category &&
                x.UnitTypeName == typeName,
                ct);

        if (duplicateExists)
        {
            return Result<TrailerExchangeUnitCatalogDto>.Failure(
                $"Ya existe un tipo '{typeName}' registrado para '{category}' en esta empresa.",
                "CONFLICT");
        }

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");
        var now = DateTime.UtcNow;

        TrailerExchangeUnitCatalog entity;
        if (request.Id > 0)
        {
            var found = await _context.TrailerExchangeUnitCatalogs
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (found is null)
                return Result<TrailerExchangeUnitCatalogDto>.Failure($"Registro {request.Id} no encontrado.", "NOT_FOUND");
            entity = found;
        }
        else
        {
            entity = new TrailerExchangeUnitCatalog
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.TrailerExchangeUnitCatalogs.Add(entity);
        }

        entity.UnitTypeName = typeName;
        entity.AxleCount = request.AxleCount;
        entity.ExchangeCategory = category;
        entity.Notes = request.Notes?.Trim();
        entity.Status = "ACTIVO";
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<TrailerExchangeUnitCatalogDto>.Success(MapExchangeCatalogDto(entity));
    }

    public async Task<Result<string>> DeleteExchangeUnitCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Empresa e identificador válidos son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.TrailerExchangeUnitCatalogs
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure($"Tipo de unidad para intercambio {id} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Tipo de unidad para intercambio '{entity.UnitTypeName}' eliminado correctamente.");
    }

    private static TrailerExchangeUnitCatalogDto MapExchangeCatalogDto(TrailerExchangeUnitCatalog entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.UnitTypeName,
            entity.AxleCount,
            entity.ExchangeCategory,
            entity.Status,
            entity.Notes);
}
