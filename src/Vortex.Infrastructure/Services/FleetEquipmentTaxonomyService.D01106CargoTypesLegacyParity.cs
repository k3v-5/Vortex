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
    public async Task<Result<IReadOnlyList<CargoTypeLegacyDto>>> ListCargoTypesLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CargoTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.CargoTypeCategories
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.IsActive && c.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(c => c.Name.ToLower().Contains(term) || c.Code.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(c => c.Name)
            .Select(c => new CargoTypeLegacyDto(
                c.Id,
                c.CompanyId,
                c.Code,
                c.Name,
                c.SatClaveProdServDefault,
                c.IsActive,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CargoTypeLegacyDto>>.Success(list);
    }

    public async Task<Result<CargoTypeLegacyDto>> GetCargoTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CargoTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.CargoTypeCategories
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == id, ct);

        if (entity is null)
            return Result<CargoTypeLegacyDto>.Failure("Tipo de carga no encontrado.", "NOT_FOUND");

        return Result<CargoTypeLegacyDto>.Success(new CargoTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.SatClaveProdServDefault,
            entity.IsActive,
            string.Empty));
    }

    public async Task<Result<CargoTypeLegacyDto>> SaveCargoTypeLegacyAsync(
        int companyId,
        SaveCargoTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CargoTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<CargoTypeLegacyDto>.Failure("El campo nombre es obligatorio.");

        var normalizedName = request.Nombre.Trim();
        var editingId = request.Id ?? 0;

        var duplicateName = await _dbContext.CargoTypeCategories
            .IgnoreQueryFilters()
            .AnyAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id != editingId &&
                           c.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicateName)
            return Result<CargoTypeLegacyDto>.Failure(
                $"Ya existe un tipo de carga con el nombre '{normalizedName}'.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        CargoTypeCategory entity;

        if (editingId > 0)
        {
            var found = await _dbContext.CargoTypeCategories
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == editingId, ct);

            if (found is null)
                return Result<CargoTypeLegacyDto>.Failure("Tipo de carga no encontrado.", "NOT_FOUND");

            entity = found;
            entity.Name = normalizedName;
            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var explicitCode = NormalizeCargoCode(request.Code);
                var duplicateCode = await _dbContext.CargoTypeCategories
                    .IgnoreQueryFilters()
                    .AnyAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id != editingId &&
                                   c.Code == explicitCode, ct);
                if (duplicateCode)
                    return Result<CargoTypeLegacyDto>.Failure(
                        $"Ya existe un tipo de carga con la clave '{explicitCode}'.", "CONFLICT");
                entity.Code = explicitCode;
            }
            if (!string.IsNullOrWhiteSpace(request.SatClaveProdServDefault))
                entity.SatClaveProdServDefault = request.SatClaveProdServDefault.Trim();

            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var code = !string.IsNullOrWhiteSpace(request.Code)
                ? NormalizeCargoCode(request.Code)
                : await GenerateUniqueCargoCodeAsync(companyId, normalizedName, ct);

            var duplicateCode = await _dbContext.CargoTypeCategories
                .IgnoreQueryFilters()
                .AnyAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Code == code, ct);

            if (duplicateCode)
                return Result<CargoTypeLegacyDto>.Failure(
                    $"Ya existe un tipo de carga con la clave '{code}'.", "CONFLICT");

            entity = new CargoTypeCategory
            {
                CompanyId = companyId,
                Code = code,
                Name = normalizedName,
                SatClaveProdServDefault = string.IsNullOrWhiteSpace(request.SatClaveProdServDefault)
                    ? "78101802"
                    : request.SatClaveProdServDefault.Trim(),
                InsuranceRiskFactor = 1.0m,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.CargoTypeCategories.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<CargoTypeLegacyDto>.Success(new CargoTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.SatClaveProdServDefault,
            entity.IsActive,
            $"La información del registro {entity.Id} fué guardada con éxito"));
    }

    public async Task<Result<string>> DeleteCargoTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("Es necesario seleccionar un tipo de carga a eliminar.");

        var entity = await _dbContext.CargoTypeCategories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de carga no encontrado.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"La información del registro {entity.Id} fué eliminada con éxito");
    }

    private async Task<string> GenerateUniqueCargoCodeAsync(int companyId, string nombre, CancellationToken ct)
    {
        var baseCode = NormalizeCargoCode(nombre);
        var candidate = baseCode;
        var suffix = 1;

        while (await _dbContext.CargoTypeCategories
                   .IgnoreQueryFilters()
                   .AnyAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Code == candidate, ct))
        {
            var tag = $"_{suffix++}";
            var maxLen = Math.Max(1, 40 - tag.Length);
            candidate = $"{baseCode[..Math.Min(baseCode.Length, maxLen)]}{tag}";
        }

        return candidate;
    }

    private static string NormalizeCargoCode(string raw)
    {
        var chars = raw.Trim().ToUpperInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '_')
            .ToArray();
        var cleaned = new string(chars).Trim('_');
        if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "CARGA";
        return cleaned.Length > 40 ? cleaned[..40] : cleaned;
    }
}
