using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EquipmentChecklistService
{
    public async Task<Result<LegacyTaskClassificationDto>> GetLegacyTaskClassificationByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.TaskClassifications
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<LegacyTaskClassificationDto>.Failure("Registro no encontrado.");

        return Result<LegacyTaskClassificationDto>.Success(new LegacyTaskClassificationDto(
            item.Id,
            item.CompanyId,
            item.Name,
            item.Description,
            item.ExternalMaintenanceAccountId,
            item.InternalMaintenanceAccountId,
            item.ExternalMaintenanceAccountName,
            item.InternalMaintenanceAccountName,
            string.Empty
        ));
    }

    public async Task<Result<LegacyTaskClassificationDto>> SaveLegacyTaskClassificationAsync(
        int companyId,
        SaveLegacyTaskClassificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<LegacyTaskClassificationDto>.Failure("Nombre es requerido.");

        var name = request.Nombre.Trim();
        var desc = request.Descripcion?.Trim() ?? string.Empty;
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        TaskClassification entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.TaskClassifications
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<LegacyTaskClassificationDto>.Failure("No se pudo guardar, por favor contacte a soporte");

            existing.Name = name;
            existing.Description = desc;
            existing.ExternalMaintenanceAccountId = request.CtaMttoExt;
            existing.InternalMaintenanceAccountId = request.CtaMttoInt;
            existing.ExternalMaintenanceAccountName = request.NomCtaMttoExt?.Trim();
            existing.InternalMaintenanceAccountName = request.NomCtaMttoInt?.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var code = $"TC-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
            entity = new TaskClassification
            {
                CompanyId = companyId,
                Code = code,
                Name = name,
                VehicleSystem = "GENERAL",
                Description = desc,
                ExternalMaintenanceAccountId = request.CtaMttoExt,
                InternalMaintenanceAccountId = request.CtaMttoInt,
                ExternalMaintenanceAccountName = request.NomCtaMttoExt?.Trim(),
                InternalMaintenanceAccountName = request.NomCtaMttoInt?.Trim(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.TaskClassifications.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<LegacyTaskClassificationDto>.Success(new LegacyTaskClassificationDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.ExternalMaintenanceAccountId,
            entity.InternalMaintenanceAccountId,
            entity.ExternalMaintenanceAccountName,
            entity.InternalMaintenanceAccountName,
            "Guardado Correctamente"
        ));
    }

    public async Task<Result<string>> DeleteLegacyTaskClassificationAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var existing = await _dbContext.TaskClassifications
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<LegacyPreventativeClassificationDto>> GetLegacyPreventativeClassificationByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.PreventativeClassifications
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<LegacyPreventativeClassificationDto>.Failure("Registro no encontrado.");

        return Result<LegacyPreventativeClassificationDto>.Success(new LegacyPreventativeClassificationDto(
            item.Id,
            item.CompanyId,
            item.Name,
            item.ScopeDescription,
            string.Empty
        ));
    }

    public async Task<Result<LegacyPreventativeClassificationDto>> SaveLegacyPreventativeClassificationAsync(
        int companyId,
        SaveLegacyPreventativeClassificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<LegacyPreventativeClassificationDto>.Failure("Nombre es requerido.");

        var name = request.Nombre.Trim();
        var desc = request.Descripcion?.Trim() ?? string.Empty;
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        PreventativeClassification entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.PreventativeClassifications
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<LegacyPreventativeClassificationDto>.Failure("Ocurrió un error al guardar, contacte a soporte.");

            existing.Name = name;
            existing.ScopeDescription = desc;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var code = $"PC-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
            entity = new PreventativeClassification
            {
                CompanyId = companyId,
                Code = code,
                Name = name,
                ScopeDescription = desc,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.PreventativeClassifications.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<LegacyPreventativeClassificationDto>.Success(new LegacyPreventativeClassificationDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.ScopeDescription,
            "Se guardó correctamente."
        ));
    }

    public async Task<Result<string>> DeleteLegacyPreventativeClassificationAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var existing = await _dbContext.PreventativeClassifications
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("Ocurrió un error al eliminar, contacte a soporte.");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se eliminó correctamente.");
    }
}
