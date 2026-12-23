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

public partial class TripProfitabilityService
{
    public async Task<Result<IReadOnlyList<TripClosureTypeLegacyDto>>> ListClosureTypesLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TripClosureTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TripClosureTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.IsActive && t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(t =>
                t.Name.ToLower().Contains(term) ||
                t.Code.ToLower().Contains(term) ||
                t.Description.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(t => t.Name)
            .Select(t => new TripClosureTypeLegacyDto(
                t.Id,
                t.CompanyId,
                t.Code,
                t.Name,
                t.Description,
                t.RequiresSupervisorApproval,
                t.DeductsOperatingBonus,
                t.IsActive,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripClosureTypeLegacyDto>>.Success(list);
    }

    public async Task<Result<TripClosureTypeLegacyDto>> GetClosureTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripClosureTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.TripClosureTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == id, ct);

        if (entity is null)
            return Result<TripClosureTypeLegacyDto>.Failure("Tipo de cierre de viaje no encontrado.", "NOT_FOUND");

        return Result<TripClosureTypeLegacyDto>.Success(new TripClosureTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.Description,
            entity.RequiresSupervisorApproval,
            entity.DeductsOperatingBonus,
            entity.IsActive,
            string.Empty));
    }

    public async Task<Result<TripClosureTypeLegacyDto>> SaveClosureTypeLegacyAsync(
        int companyId,
        SaveTripClosureTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripClosureTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<TripClosureTypeLegacyDto>.Failure("Favor de capturar el Nombre.");

        var normalizedName = request.Nombre.Trim();
        var editingId = request.Id ?? 0;

        var duplicateName = await _dbContext.TripClosureTypes
            .IgnoreQueryFilters()
            .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id != editingId &&
                           t.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicateName)
            return Result<TripClosureTypeLegacyDto>.Failure(
                $"Ya existe un tipo de cierre con el nombre '{normalizedName}'.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        TripClosureType entity;

        if (editingId > 0)
        {
            var found = await _dbContext.TripClosureTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == editingId, ct);

            if (found is null)
                return Result<TripClosureTypeLegacyDto>.Failure("Tipo de cierre de viaje no encontrado.", "NOT_FOUND");

            entity = found;
            entity.Name = normalizedName;
            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var explicitCode = NormalizeClosureCode(request.Code);
                var duplicateCode = await _dbContext.TripClosureTypes
                    .IgnoreQueryFilters()
                    .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id != editingId &&
                                   t.Code == explicitCode, ct);
                if (duplicateCode)
                    return Result<TripClosureTypeLegacyDto>.Failure(
                        $"Ya existe un tipo de cierre con la clave '{explicitCode}'.", "CONFLICT");
                entity.Code = explicitCode;
            }
            if (request.Description is not null)
                entity.Description = request.Description.Trim();
            entity.RequiresSupervisorApproval = request.RequiresSupervisorApproval;
            entity.DeductsOperatingBonus = request.DeductsOperatingBonus;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var code = !string.IsNullOrWhiteSpace(request.Code)
                ? NormalizeClosureCode(request.Code)
                : await GenerateUniqueClosureCodeAsync(companyId, normalizedName, ct);

            var duplicateCode = await _dbContext.TripClosureTypes
                .IgnoreQueryFilters()
                .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Code == code, ct);

            if (duplicateCode)
                return Result<TripClosureTypeLegacyDto>.Failure(
                    $"Ya existe un tipo de cierre con la clave '{code}'.", "CONFLICT");

            entity = new TripClosureType
            {
                CompanyId = companyId,
                Code = code,
                Name = normalizedName,
                Description = request.Description?.Trim() ?? string.Empty,
                RequiresSupervisorApproval = request.RequiresSupervisorApproval,
                DeductsOperatingBonus = request.DeductsOperatingBonus,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.TripClosureTypes.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<TripClosureTypeLegacyDto>.Success(new TripClosureTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.Description,
            entity.RequiresSupervisorApproval,
            entity.DeductsOperatingBonus,
            entity.IsActive,
            "Registro guardado correctamente."));
    }

    public async Task<Result<string>> DeleteClosureTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("Debe seleccionar un registro válido a eliminar.");

        var entity = await _dbContext.TripClosureTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de cierre de viaje no encontrado.", "NOT_FOUND");

        var inUse = await _dbContext.TripProfitabilities
            .IgnoreQueryFilters()
            .AnyAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.ClosureTypeId == id, ct);

        if (inUse)
            return Result<string>.Failure(
                "No se puede eliminar el tipo de cierre porque está ligado a viajes cerrados.", "CONFLICT");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Registro Eliminado.");
    }

    private async Task<string> GenerateUniqueClosureCodeAsync(int companyId, string nombre, CancellationToken ct)
    {
        var baseCode = NormalizeClosureCode(nombre);
        var candidate = baseCode;
        var suffix = 1;

        while (await _dbContext.TripClosureTypes
                   .IgnoreQueryFilters()
                   .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Code == candidate, ct))
        {
            var tag = $"_{suffix++}";
            var maxLen = Math.Max(1, 50 - tag.Length);
            candidate = $"{baseCode[..Math.Min(baseCode.Length, maxLen)]}{tag}";
        }

        return candidate;
    }

    private static string NormalizeClosureCode(string raw)
    {
        var chars = raw.Trim().ToUpperInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '_')
            .ToArray();
        var cleaned = new string(chars).Trim('_');
        if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "CIERRE";
        return cleaned.Length > 50 ? cleaned[..50] : cleaned;
    }
}
