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

public partial class ItAssetsService
{
    public async Task<Result<IReadOnlyList<ComputerEquipmentTypeLegacyDto>>> ListComputerTypesLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ComputerEquipmentTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.ComputerTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.IsActive && t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(t =>
                t.Description.ToLower().Contains(term) ||
                t.Code.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(t => t.Description)
            .Select(t => new ComputerEquipmentTypeLegacyDto(
                t.Id,
                t.CompanyId,
                t.Code,
                t.Description,
                t.IsActive,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ComputerEquipmentTypeLegacyDto>>.Success(list);
    }

    public async Task<Result<ComputerEquipmentTypeLegacyDto>> GetComputerTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ComputerEquipmentTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.ComputerTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == id, ct);

        if (entity is null)
            return Result<ComputerEquipmentTypeLegacyDto>.Failure("Tipo de equipo de cómputo no encontrado.", "NOT_FOUND");

        return Result<ComputerEquipmentTypeLegacyDto>.Success(new ComputerEquipmentTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Description,
            entity.IsActive,
            string.Empty));
    }

    public async Task<Result<ComputerEquipmentTypeLegacyDto>> SaveComputerTypeLegacyAsync(
        int companyId,
        SaveComputerEquipmentTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ComputerEquipmentTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Descripcion))
            return Result<ComputerEquipmentTypeLegacyDto>.Failure("Debes escribir una descripción para poder guardar.");

        var normalizedDesc = request.Descripcion.Trim().ToUpperInvariant();
        var editingId = request.Id ?? 0;

        var duplicateDesc = await _dbContext.ComputerTypes
            .IgnoreQueryFilters()
            .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id != editingId &&
                           t.Description.ToUpper() == normalizedDesc, ct);

        if (duplicateDesc)
            return Result<ComputerEquipmentTypeLegacyDto>.Failure(
                $"Ya existe un tipo de equipo con la descripción '{normalizedDesc}'.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        ComputerType entity;

        if (editingId > 0)
        {
            var found = await _dbContext.ComputerTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == editingId, ct);

            if (found is null)
                return Result<ComputerEquipmentTypeLegacyDto>.Failure("Tipo de equipo de cómputo no encontrado.", "NOT_FOUND");

            entity = found;
            entity.Description = normalizedDesc;

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var explicitCode = NormalizeComputerTypeCode(request.Code);
                var duplicateCode = await _dbContext.ComputerTypes
                    .IgnoreQueryFilters()
                    .AnyAsync(t => t.CompanyId == companyId && t.Id != editingId && t.Code == explicitCode, ct);
                if (duplicateCode)
                    return Result<ComputerEquipmentTypeLegacyDto>.Failure(
                        $"Ya existe un tipo de equipo con la clave '{explicitCode}'.", "CONFLICT");
                entity.Code = explicitCode;
            }

            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var code = !string.IsNullOrWhiteSpace(request.Code)
                ? NormalizeComputerTypeCode(request.Code)
                : await GenerateUniqueComputerTypeCodeAsync(companyId, normalizedDesc, ct);

            var duplicateCode = await _dbContext.ComputerTypes
                .IgnoreQueryFilters()
                .AnyAsync(t => t.CompanyId == companyId && t.Code == code, ct);

            if (duplicateCode)
                return Result<ComputerEquipmentTypeLegacyDto>.Failure(
                    $"Ya existe un tipo de equipo con la clave '{code}'.", "CONFLICT");

            entity = new ComputerType
            {
                CompanyId = companyId,
                Code = code,
                Description = normalizedDesc,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.ComputerTypes.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<ComputerEquipmentTypeLegacyDto>.Success(new ComputerEquipmentTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Description,
            entity.IsActive,
            "El registro se guardó correctamente."));
    }

    public async Task<Result<string>> DeleteComputerTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("Debe Seleccionar un registro a eliminar.");

        var entity = await _dbContext.ComputerTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de equipo de cómputo no encontrado.", "NOT_FOUND");

        var inUse = await _dbContext.ComputerAssets
            .IgnoreQueryFilters()
            .AnyAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.ComputerTypeId == id, ct);

        if (inUse)
            return Result<string>.Failure(
                "No se puede eliminar el tipo de equipo porque está asignado a activos de cómputo.", "CONFLICT");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Tipo de Equipo de Computo eliminado correctamente");
    }

    private async Task<string> GenerateUniqueComputerTypeCodeAsync(int companyId, string description, CancellationToken ct)
    {
        var baseCode = NormalizeComputerTypeCode(description);
        var candidate = baseCode;
        var suffix = 1;

        while (await _dbContext.ComputerTypes
                   .IgnoreQueryFilters()
                   .AnyAsync(t => t.CompanyId == companyId && t.Code == candidate, ct))
        {
            var tag = $"_{suffix++}";
            var maxLen = Math.Max(1, 50 - tag.Length);
            candidate = $"{baseCode[..Math.Min(baseCode.Length, maxLen)]}{tag}";
        }

        return candidate;
    }

    private static string NormalizeComputerTypeCode(string raw)
    {
        var chars = raw.Trim().ToUpperInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '_')
            .ToArray();
        var cleaned = new string(chars).Trim('_');
        if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "EQUIPO";
        return cleaned.Length > 50 ? cleaned[..50] : cleaned;
    }
}
