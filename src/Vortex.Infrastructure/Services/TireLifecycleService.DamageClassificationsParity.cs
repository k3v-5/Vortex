using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleService
{
    public async Task<Result<LegacyTireDamageClassificationResultDto>> GetDamageTypeByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var item = await _dbContext.TireDamageTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (item == null)
            return Result<LegacyTireDamageClassificationResultDto>.Failure(
                "No se pudo cargar la informacion, porfavor intentelo mas tarde o llame a soporte");

        return Result<LegacyTireDamageClassificationResultDto>.Success(
            new LegacyTireDamageClassificationResultDto(
                item.Id, item.CompanyId, item.DamageCode, item.Name, item.Description, item.IsActive, string.Empty));
    }

    public async Task<Result<LegacyTireDamageClassificationResultDto>> SaveLegacyDamageTypeAsync(
        SaveLegacyTireDamageClassificationRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<LegacyTireDamageClassificationResultDto>.Failure("No se Pudo Realizar el Registro...");

        var companyId = CurrentCompanyId;
        var name = request.Name.Trim().ToUpperInvariant();
        var description = request.Description?.Trim() ?? string.Empty;
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        TireDamageType entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.TireDamageTypes
                .FirstOrDefaultAsync(d => d.Id == request.Id && d.CompanyId == companyId && !d.IsDeleted, ct);

            if (existing == null)
                return Result<LegacyTireDamageClassificationResultDto>.Failure("No se Pudo Realizar el Registro...");

            existing.Name = name;
            existing.Description = description;
            if (!string.IsNullOrWhiteSpace(request.DamageCode))
                existing.DamageCode = request.DamageCode.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(request.Severity))
                existing.Severity = request.Severity.Trim().ToUpperInvariant();
            existing.RequiresImmediateUnmount = request.RequiresImmediateUnmount;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var damageCode = string.IsNullOrWhiteSpace(request.DamageCode)
                ? $"DMG-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
                : request.DamageCode.Trim().ToUpperInvariant();

            var codeExists = await _dbContext.TireDamageTypes
                .AnyAsync(d => d.CompanyId == companyId && d.DamageCode == damageCode && !d.IsDeleted, ct);
            if (codeExists)
                return Result<LegacyTireDamageClassificationResultDto>.Failure($"El tipo de daño con código '{damageCode}' ya existe.");

            entity = new TireDamageType
            {
                CompanyId = companyId,
                DamageCode = damageCode,
                Name = name,
                Description = description,
                Severity = string.IsNullOrWhiteSpace(request.Severity) ? "MODERADO" : request.Severity.Trim().ToUpperInvariant(),
                RequiresImmediateUnmount = request.RequiresImmediateUnmount,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.TireDamageTypes.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyTireDamageClassificationResultDto>.Success(
            new LegacyTireDamageClassificationResultDto(
                entity.Id,
                entity.CompanyId,
                entity.DamageCode,
                entity.Name,
                entity.Description,
                entity.IsActive,
                "La clasificacion de Daño se Agregó Correctamente"));
    }

    public async Task<Result<string>> DeleteLegacyDamageTypeAsync(
        int id,
        string user,
        CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var existing = await _dbContext.TireDamageTypes
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure(
                "Ocurrió un error al intentar eliminar el registro, por favor intente más tarde o llame a soporte.");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("¡El Registro se ha Eliminado!");
    }
}
