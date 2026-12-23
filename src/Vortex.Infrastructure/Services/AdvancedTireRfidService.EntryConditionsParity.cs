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
    public async Task<Result<TireEntryConditionLegacyDto>> GetEntryConditionByIdLegacyAsync(
        int id,
        CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var item = await _dbContext.TireConditionCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (item == null)
            return Result<TireEntryConditionLegacyDto>.Failure("No se pudo cargar la informacion, porfavor intentelo de nuevo o contactea soporte");

        return Result<TireEntryConditionLegacyDto>.Success(new TireEntryConditionLegacyDto(
            item.Id,
            item.CompanyId,
            item.ConditionName,
            string.Empty));
    }

    public async Task<Result<TireEntryConditionLegacyDto>> SaveEntryConditionLegacyAsync(
        SaveTireEntryConditionLegacyDto dto,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return Result<TireEntryConditionLegacyDto>.Failure("No se pudo registrar su condición de entrada");

        var companyId = _tenantContext.CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(dto.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : dto.User.Trim();
        TireConditionCatalog entity;

        if (dto.Id > 0)
        {
            var existing = await _dbContext.TireConditionCatalogs
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<TireEntryConditionLegacyDto>.Failure("No se pudo registrar su condición de entrada");

            existing.ConditionName = dto.Nombre.Trim();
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
                ConditionCode = $"ENT-{count:D4}",
                ConditionName = dto.Nombre.Trim(),
                Description = dto.Nombre.Trim(),
                IsUsableInOperation = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.TireConditionCatalogs.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireEntryConditionLegacyDto>.Success(new TireEntryConditionLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ConditionName,
            "La condición de entrada se agregó correcamente"));
    }

    public async Task<Result<string>> DeleteEntryConditionLegacyAsync(
        int id,
        string? user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Debe seleccionar un registro para poder eliminarlo");

        var companyId = _tenantContext.CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        var existing = await _dbContext.TireConditionCatalogs
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Ocurrio un error al eliminar el registro, porfavor intentelo mas tarde");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro se ha eliminado.");
    }
}
