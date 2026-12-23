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

public partial class GeographicTerritoryService
{
    public async Task<Result<IReadOnlyList<SoilTypeLegacyDto>>> ListSoilTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SoilTypeLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.SoilTerrainTypes
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.Code.ToUpper().Contains(term) ||
                x.Description.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.Description)
            .Select(x => MapSoilTypeLegacyDto(x, ""))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SoilTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<SoilTypeLegacyDto>> GetSoilTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SoilTypeLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (id <= 0)
            return Result<SoilTypeLegacyDto>.Failure("Tipo de suelo no encontrado.", "NOT_FOUND");

        var entity = await _dbContext.SoilTerrainTypes
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted && x.IsActive, ct);

        return entity is null
            ? Result<SoilTypeLegacyDto>.Failure("Tipo de suelo no encontrado.", "NOT_FOUND")
            : Result<SoilTypeLegacyDto>.Success(MapSoilTypeLegacyDto(entity, ""));
    }

    public async Task<Result<SoilTypeLegacyDto>> SaveSoilTypeLegacyAsync(
        int companyId,
        SaveSoilTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SoilTypeLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var nombreUpper = (request.Nombre ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(nombreUpper) || nombreUpper.Length > 50)
            return Result<SoilTypeLegacyDto>.Failure("Ingresar un Nombre!.", "VALIDATION_ERROR");

        if (request.FactorResistencia <= 0m || request.FactorDesgasteLlanta <= 0m)
            return Result<SoilTypeLegacyDto>.Failure("Los factores de resistencia y desgaste deben ser mayores a 0.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var duplicateName = await _dbContext.SoilTerrainTypes
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.CompanyId == companyId &&
                !x.IsDeleted &&
                x.Id != request.Id &&
                x.Description.ToUpper() == nombreUpper, ct);

        if (duplicateName)
            return Result<SoilTypeLegacyDto>.Failure("Ya existe un tipo de suelo registrado con ese nombre.", "CONFLICT");

        var now = DateTime.UtcNow;
        var categoria = string.IsNullOrWhiteSpace(request.CategoriaTerreno)
            ? "PAVIMENTO"
            : request.CategoriaTerreno.Trim().ToUpperInvariant();

        SoilTerrainTypeRecord? entity;
        string msg;

        if (request.Id > 0)
        {
            entity = await _dbContext.SoilTerrainTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (entity is null)
                return Result<SoilTypeLegacyDto>.Failure("Tipo de suelo no encontrado.", "NOT_FOUND");

            if (!string.IsNullOrWhiteSpace(request.Codigo))
            {
                var requestedCode = request.Codigo.Trim().ToUpperInvariant();
                if (requestedCode.Length > 30)
                    return Result<SoilTypeLegacyDto>.Failure("El Código no puede superar 30 caracteres.", "VALIDATION_ERROR");

                var duplicateCode = await _dbContext.SoilTerrainTypes
                    .IgnoreQueryFilters()
                    .AnyAsync(x => x.CompanyId == companyId && x.Id != entity.Id && x.Code.ToUpper() == requestedCode, ct);
                if (duplicateCode)
                    return Result<SoilTypeLegacyDto>.Failure("Ya existe un tipo de suelo con ese código.", "CONFLICT");

                entity.Code = requestedCode;
            }

            entity.Description = nombreUpper;
            entity.TerrainCategory = categoria;
            entity.RollingResistanceFactor = request.FactorResistencia;
            entity.TireWearImpactFactor = request.FactorDesgasteLlanta;
            entity.RequiresAllTerrainTractor = request.RequiereDobleTraccion;
            entity.IsActive = true;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            msg = "Tipo de suelo actualizado correctamente.";
        }
        else
        {
            var code = await ResolveUniqueSoilCodeAsync(companyId, request.Codigo, ct);
            if (code is null)
                return Result<SoilTypeLegacyDto>.Failure("Ya existe un tipo de suelo con ese código.", "CONFLICT");

            entity = new SoilTerrainTypeRecord
            {
                CompanyId = companyId,
                Code = code,
                Description = nombreUpper,
                TerrainCategory = categoria,
                RollingResistanceFactor = request.FactorResistencia,
                TireWearImpactFactor = request.FactorDesgasteLlanta,
                RequiresAllTerrainTractor = request.RequiereDobleTraccion,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.SoilTerrainTypes.Add(entity);
            msg = "Tipo de suelo guardado correctamente.";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<SoilTypeLegacyDto>.Success(MapSoilTypeLegacyDto(entity, msg));
    }

    public async Task<Result<string>> DeleteSoilTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (id <= 0)
            return Result<string>.Failure("Debe Seleccionar un registro a eliminar!.", "VALIDATION_ERROR");

        var entity = await _dbContext.SoilTerrainTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de suelo no encontrado.", "NOT_FOUND");

        var linkedTireId = await _dbContext.TireAssetCatalogRecords
            .IgnoreQueryFilters()
            .Where(t =>
                t.CompanyId == companyId &&
                !t.IsDeleted &&
                t.SoilTerrainTypeId == id)
            .Select(t => t.Id)
            .FirstOrDefaultAsync(ct);

        if (linkedTireId > 0)
            return Result<string>.Failure($"El registro no se puede eliminar porque esta ligado a la Llanta con id: {linkedTireId}", "CONFLICT");

        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro ha sido eliminado correctamente!");
    }

    private async Task<string?> ResolveUniqueSoilCodeAsync(int companyId, string? requestedCode, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(requestedCode))
        {
            var codeUpper = requestedCode.Trim().ToUpperInvariant();
            if (codeUpper.Length > 30)
                return null;

            bool exists = await _dbContext.SoilTerrainTypes
                .IgnoreQueryFilters()
                .AnyAsync(x => x.CompanyId == companyId && x.Code.ToUpper() == codeUpper, ct);
            return exists ? null : codeUpper;
        }

        int seq = await _dbContext.SoilTerrainTypes
            .IgnoreQueryFilters()
            .CountAsync(x => x.CompanyId == companyId, ct) + 1;
        string candidate;
        do
        {
            candidate = $"SUE-{seq:D4}";
            seq++;
        }
        while (await _dbContext.SoilTerrainTypes.IgnoreQueryFilters().AnyAsync(x => x.CompanyId == companyId && x.Code == candidate, ct));

        return candidate;
    }

    private static SoilTypeLegacyDto MapSoilTypeLegacyDto(SoilTerrainTypeRecord e, string message) =>
        new(e.Id, e.CompanyId, e.Code, e.Description, e.TerrainCategory, e.RollingResistanceFactor, e.TireWearImpactFactor, e.RequiresAllTerrainTractor, e.IsActive, message);
}
