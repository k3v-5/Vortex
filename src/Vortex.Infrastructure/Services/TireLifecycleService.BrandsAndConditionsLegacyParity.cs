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
    public async Task<Result<IReadOnlyList<TireBrandModelAssignmentLegacyDto>>> ListTireBrandAssignmentsLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<TireBrandModelAssignmentLegacyDto>>.Failure("Empresa inválida.");
        }

        var query = _dbContext.TireBrandModelAssignmentRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x => x.BrandName.ToLower().Contains(term) ||
                                     (x.ModelName != null && x.ModelName.ToLower().Contains(term)) ||
                                     (x.BrandSeries != null && x.BrandSeries.ToLower().Contains(term)));
        }

        var list = await query
            .OrderByDescending(x => x.Id)
            .Take(100)
            .Select(x => MapToBrandAssignmentDto(x))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireBrandModelAssignmentLegacyDto>>.Success(list);
    }

    public async Task<Result<TireBrandModelAssignmentLegacyDto>> GetTireBrandAssignmentByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireBrandModelAssignmentLegacyDto>.Failure("Empresa inválida.");
        }

        var record = await _dbContext.TireBrandModelAssignmentRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (record is null)
        {
            return Result<TireBrandModelAssignmentLegacyDto>.Failure("Asignación de llanta no encontrada.");
        }

        return Result<TireBrandModelAssignmentLegacyDto>.Success(MapToBrandAssignmentDto(record));
    }

    public async Task<Result<TireBrandModelAssignmentLegacyDto>> SaveTireBrandAssignmentLegacyAsync(
        int companyId,
        SaveTireBrandModelAssignmentLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireBrandModelAssignmentLegacyDto>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Marca))
        {
            return Result<TireBrandModelAssignmentLegacyDto>.Failure("Marca de llanta requerida.");
        }

        TireBrandModelAssignmentRecord entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.TireBrandModelAssignmentRecords
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.Id.Value, ct)
                ?? throw new InvalidOperationException("Registro no encontrado.");

            entity.BrandId = request.IdMarca;
            entity.BrandName = request.Marca;
            entity.ModelId = request.IdModelo ?? entity.ModelId;
            entity.ModelName = request.Modelo ?? entity.ModelName;
            entity.SizeId = request.IdMedida ?? entity.SizeId;
            entity.SizeName = request.Medida ?? entity.SizeName;
            entity.TireNumber = request.NumeroDeLlanta;
            entity.BrandSeries = request.SerieMarca ?? entity.BrandSeries;
            entity.Cost = request.Costo;
            entity.PurchaseDate = request.FechaCompra ?? entity.PurchaseDate;
            entity.CurrentUnitId = request.IdUnidadActual ?? entity.CurrentUnitId;
            entity.CurrentUnitType = request.TipoUnidadActual ?? entity.CurrentUnitType;
            entity.CurrentPositionId = request.IdPosicionActual ?? entity.CurrentPositionId;
            entity.KilometersTraveled = request.KmsRecorridos;
            entity.EntryCondition = request.CondicionDeEntrada ?? entity.EntryCondition;
            entity.InitialDepthId = request.IdProfundidadInicial ?? entity.InitialDepthId;
            entity.TireTreadType = request.TipoPiso ?? entity.TireTreadType;
            entity.Observations = request.Observaciones ?? entity.Observations;
            entity.ControlSeries = request.SerieControl ?? entity.ControlSeries;
            entity.DotCode = request.Dot ?? entity.DotCode;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;
        }
        else
        {
            entity = new TireBrandModelAssignmentRecord
            {
                CompanyId = companyId,
                BrandId = request.IdMarca,
                BrandName = request.Marca,
                ModelId = request.IdModelo,
                ModelName = request.Modelo,
                SizeId = request.IdMedida,
                SizeName = request.Medida,
                TireNumber = request.NumeroDeLlanta,
                BrandSeries = request.SerieMarca,
                Cost = request.Costo,
                PurchaseDate = request.FechaCompra ?? DateTime.UtcNow,
                CurrentUnitId = request.IdUnidadActual,
                CurrentUnitType = request.TipoUnidadActual,
                CurrentPositionId = request.IdPosicionActual,
                KilometersTraveled = request.KmsRecorridos,
                EntryCondition = request.CondicionDeEntrada,
                InitialDepthId = request.IdProfundidadInicial,
                TireTreadType = request.TipoPiso,
                Observations = request.Observaciones,
                ControlSeries = request.SerieControl,
                DotCode = request.Dot,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            await _dbContext.TireBrandModelAssignmentRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireBrandModelAssignmentLegacyDto>.Success(MapToBrandAssignmentDto(entity));
    }

    public async Task<Result<string>> DeleteTireBrandAssignmentLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa inválida.");
        }

        var entity = await _dbContext.TireBrandModelAssignmentRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (entity is null)
        {
            return Result<string>.Failure("Registro no encontrado para eliminar.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El Registro fue eliminado exitosamente");
    }

    public async Task<Result<IReadOnlyList<TireConditionCatalogLegacyDto>>> ListTireConditionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<TireConditionCatalogLegacyDto>>.Failure("Empresa inválida.");
        }

        var list = await _dbContext.TireConditionCatalogRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.ConditionName)
            .Select(x => new TireConditionCatalogLegacyDto(
                x.Id, x.CompanyId, x.ConditionCode, x.ConditionName, x.Description, x.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireConditionCatalogLegacyDto>>.Success(list);
    }

    public async Task<Result<TireConditionCatalogLegacyDto>> SaveTireConditionLegacyAsync(
        int companyId,
        SaveTireConditionLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireConditionCatalogLegacyDto>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.ConditionName))
        {
            return Result<TireConditionCatalogLegacyDto>.Failure("Nombre de condición requerido.");
        }

        var code = string.IsNullOrWhiteSpace(request.ConditionCode)
            ? request.ConditionName.Trim().ToUpperInvariant().Replace(" ", "_")
            : request.ConditionCode.Trim().ToUpperInvariant();

        var existing = await _dbContext.TireConditionCatalogRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.ConditionCode == code, ct);

        if (existing is not null)
        {
            existing.ConditionName = request.ConditionName;
            existing.Description = request.Description ?? existing.Description;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
        }
        else
        {
            existing = new TireConditionCatalogRecord
            {
                CompanyId = companyId,
                ConditionCode = code,
                ConditionName = request.ConditionName,
                Description = request.Description,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            await _dbContext.TireConditionCatalogRecords.AddAsync(existing, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireConditionCatalogLegacyDto>.Success(new TireConditionCatalogLegacyDto(
            existing.Id, existing.CompanyId, existing.ConditionCode, existing.ConditionName,
            existing.Description, existing.IsActive));
    }

    private static TireBrandModelAssignmentLegacyDto MapToBrandAssignmentDto(TireBrandModelAssignmentRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.BrandId,
            x.BrandName,
            x.ModelId,
            x.ModelName,
            x.SizeId,
            x.SizeName,
            x.TireNumber,
            x.BrandSeries,
            x.Cost,
            x.PurchaseDate,
            x.CurrentUnitId,
            x.CurrentUnitType,
            x.CurrentPositionId,
            x.KilometersTraveled,
            x.EntryCondition,
            x.InitialDepthId,
            x.TireTreadType,
            x.Observations,
            x.ControlSeries,
            x.DotCode
        );
}
