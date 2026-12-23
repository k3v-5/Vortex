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

public partial class WorkshopService
{
    public async Task<Result<IReadOnlyList<MachineryTaskCatalogDto>>> ListMachineryTasksLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MachineryTaskCatalogDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _dbContext.MachineryTaskCatalogRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.Status != "ELIMINADO")
            .OrderBy(t => t.Name)
            .Select(t => new MachineryTaskCatalogDto(t.Id, t.CompanyId, t.Name, t.Description, t.Status))
            .ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            items = items
                .Where(x => x.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || x.Description.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return Result<IReadOnlyList<MachineryTaskCatalogDto>>.Success(items);
    }

    public async Task<Result<MachineryTaskCatalogDto>> GetMachineryTaskByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MachineryTaskCatalogDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await _dbContext.MachineryTaskCatalogRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.Id == id && !t.IsDeleted)
            .Select(t => new MachineryTaskCatalogDto(t.Id, t.CompanyId, t.Name, t.Description, t.Status))
            .FirstOrDefaultAsync(ct);

        if (item == null)
            return Result<MachineryTaskCatalogDto>.Failure("Tarea de maquinaria no encontrada.", "NOT_FOUND");

        return Result<MachineryTaskCatalogDto>.Success(item);
    }

    public async Task<Result<MachineryTaskCatalogDto>> SaveMachineryTaskLegacyAsync(
        int companyId,
        SaveMachineryTaskLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MachineryTaskCatalogDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<MachineryTaskCatalogDto>.Failure("El nombre de la tarea es requerido.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.Description))
            return Result<MachineryTaskCatalogDto>.Failure("La descripción de la tarea es requerida.", "VALIDATION_ERROR");

        var name = request.Name.Trim();
        var description = request.Description.Trim();
        if (name.Length > 200)
            return Result<MachineryTaskCatalogDto>.Failure("El nombre de la tarea no puede exceder 200 caracteres.", "VALIDATION_ERROR");

        if (description.Length > 600)
            return Result<MachineryTaskCatalogDto>.Failure("La descripción no puede exceder 600 caracteres.", "VALIDATION_ERROR");

        var duplicate = await _dbContext.MachineryTaskCatalogRecords
            .AsNoTracking()
            .AnyAsync(t => t.CompanyId == companyId
                && !t.IsDeleted
                && t.Status != "ELIMINADO"
                && (!request.Id.HasValue || t.Id != request.Id.Value)
                && t.Name.ToUpper() == name.ToUpperInvariant(), ct);

        if (duplicate)
            return Result<MachineryTaskCatalogDto>.Failure("Ya existe una tarea de maquinaria activa con el mismo nombre.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        MachineryTaskCatalogRecord entity;

        if (request.Id is > 0)
        {
            var existing = await _dbContext.MachineryTaskCatalogRecords
                .FirstOrDefaultAsync(t => t.Id == request.Id.Value && t.CompanyId == companyId && !t.IsDeleted, ct);

            if (existing == null)
                return Result<MachineryTaskCatalogDto>.Failure("Tarea de maquinaria no encontrada.", "NOT_FOUND");

            existing.Name = name;
            existing.Description = description;
            existing.Status = "ACTIVO";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new MachineryTaskCatalogRecord
            {
                CompanyId = companyId,
                Name = name,
                Description = description,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.MachineryTaskCatalogRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<MachineryTaskCatalogDto>.Success(
            new MachineryTaskCatalogDto(entity.Id, entity.CompanyId, entity.Name, entity.Description, entity.Status));
    }

    public async Task<Result<string>> DeleteMachineryTaskLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.MachineryTaskCatalogRecords
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Tarea de maquinaria no encontrada.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.Status = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Registro eliminado correctamente.");
    }
}
