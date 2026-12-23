using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedTireRfidService
{
    public async Task<Result<TireConditionLegacyDto>> GetTireConditionByIdLegacyAsync(
        int id,
        CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        if (companyId <= 0)
            return Result<TireConditionLegacyDto>.Failure("Empresa requerida.");

        var item = await _dbContext.TireConditionCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (item == null)
            return Result<TireConditionLegacyDto>.Failure("Condición de llanta no encontrada.");

        return Result<TireConditionLegacyDto>.Success(new TireConditionLegacyDto(
            item.Id,
            item.CompanyId,
            item.ConditionName,
            string.Empty));
    }

    public async Task<Result<TireConditionLegacyDto>> SaveTireConditionLegacyAsync(
        SaveTireConditionLegacyDto dto,
        CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        if (companyId <= 0 || string.IsNullOrWhiteSpace(dto.Nombre))
            return Result<TireConditionLegacyDto>.Failure("No se pudo guardar la condición de llanta.");

        var performer = string.IsNullOrWhiteSpace(dto.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : dto.User.Trim();
        TireConditionCatalog entity;

        if (dto.Id > 0)
        {
            var existing = await _dbContext.TireConditionCatalogs
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<TireConditionLegacyDto>.Failure("Condición de llanta no encontrada.");

            existing.ConditionName = dto.Nombre.Trim();
            existing.Description = dto.Nombre.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var count = await _dbContext.TireConditionCatalogs.CountAsync(x => x.CompanyId == companyId, ct) + 1;
            entity = new TireConditionCatalog
            {
                CompanyId = companyId,
                ConditionCode = $"COND-{count:D4}",
                ConditionName = dto.Nombre.Trim(),
                Description = dto.Nombre.Trim(),
                IsUsableInOperation = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.TireConditionCatalogs.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireConditionLegacyDto>.Success(new TireConditionLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ConditionName,
            $"El registro <b>{entity.Id}</b> fue actualizado!."));
    }

    public async Task<Result<string>> DeleteTireConditionLegacyAsync(
        int id,
        string? user,
        CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Registro inválido para eliminar.");

        var performer = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();
        var existing = await _dbContext.TireConditionCatalogs
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Condición de llanta no encontrada.");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El Registro fue eliminado exitosamente");
    }
}
