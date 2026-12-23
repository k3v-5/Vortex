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

public partial class FleetAccessoryAndEquipmentService
{
    public async Task<IReadOnlyList<FleetAccessoryClassificationDto>> GetAccessoryClassificationsAsync(
        long companyId,
        string? kind = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.FleetAccessoryClassifications
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(kind))
        {
            var normalizedKind = kind.Trim().ToUpperInvariant();
            query = query.Where(c => c.ClassificationKind == normalizedKind);
        }

        return await query
            .OrderBy(c => c.ClassificationKind)
            .ThenBy(c => c.Name)
            .Select(c => new FleetAccessoryClassificationDto(
                c.Id,
                c.CompanyId,
                c.ClassificationKind,
                c.Name,
                c.IsActive,
                string.Empty))
            .ToListAsync(ct);
    }

    public async Task<Result<FleetAccessoryClassificationDto>> GetAccessoryClassificationByIdAsync(
        long companyId,
        long id,
        CancellationToken ct = default)
    {
        var item = await _dbContext.FleetAccessoryClassifications
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (item == null)
            return Result<FleetAccessoryClassificationDto>.Failure("Clasificación no encontrada.");

        return Result<FleetAccessoryClassificationDto>.Success(
            new FleetAccessoryClassificationDto(item.Id, item.CompanyId, item.ClassificationKind, item.Name, item.IsActive, string.Empty));
    }

    public async Task<Result<FleetAccessoryClassificationDto>> SaveAccessoryClassificationAsync(
        long companyId,
        SaveFleetAccessoryClassificationRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<FleetAccessoryClassificationDto>.Failure("El campo Nombre es obligatorio.");

        var kind = string.IsNullOrWhiteSpace(request.ClassificationKind)
            ? "TIPO"
            : request.ClassificationKind.Trim().ToUpperInvariant();

        if (kind != "TIPO" && kind != "SUBTIPO")
            return Result<FleetAccessoryClassificationDto>.Failure("Tipo de clasificación inválido (TIPO o SUBTIPO).");

        var name = request.Name.Trim();
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        FleetAccessoryClassification entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.FleetAccessoryClassifications
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == companyId && !c.IsDeleted, ct);

            if (existing == null)
                return Result<FleetAccessoryClassificationDto>.Failure("Ocurrió un error al guardar el registro.");

            existing.ClassificationKind = kind;
            existing.Name = name;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new FleetAccessoryClassification
            {
                CompanyId = companyId,
                ClassificationKind = kind,
                Name = name,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.FleetAccessoryClassifications.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<FleetAccessoryClassificationDto>.Success(
            new FleetAccessoryClassificationDto(
                entity.Id,
                entity.CompanyId,
                entity.ClassificationKind,
                entity.Name,
                entity.IsActive,
                "Registro guardado correctamente."));
    }

    public async Task<Result<string>> DeleteAccessoryClassificationAsync(
        long companyId,
        long id,
        string user,
        CancellationToken ct = default)
    {
        var existing = await _dbContext.FleetAccessoryClassifications
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Ocurrió un error al eliminar el registro.");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente.");
    }
}
