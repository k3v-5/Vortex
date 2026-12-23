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
    public async Task<Result<IReadOnlyList<WorkshopTaskClassificationOptionDto>>> ListWorkshopTaskClassificationsDropdownLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkshopTaskClassificationOptionDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var list = await _dbContext.TaskClassifications
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new WorkshopTaskClassificationOptionDto(c.Id, c.Code, c.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkshopTaskClassificationOptionDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<WorkshopSimpleTaskLegacyDto>>> ListWorkshopSimpleTasksLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkshopSimpleTaskLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = from t in _dbContext.WorkshopMaintenanceTaskLegacyRecords.AsNoTracking()
                    join c in _dbContext.TaskClassifications.AsNoTracking()
                        on new { Id = t.IdClasificacion, t.CompanyId } equals new { c.Id, c.CompanyId } into clsJoin
                    from c in clsJoin.DefaultIfEmpty()
                    where t.CompanyId == companyId && !t.IsDeleted && t.Estatus != "ELIMINADO"
                    select new WorkshopSimpleTaskLegacyDto(
                        t.Id,
                        t.CompanyId,
                        t.IdClasificacion,
                        c != null ? c.Name : string.Empty,
                        t.Nombre,
                        t.Descripcion ?? string.Empty,
                        t.Estatus);

        var items = await query.OrderBy(t => t.Name).ToListAsync(ct);
        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            items = items
                .Where(x => x.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || x.Description.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || x.ClassificationName.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return Result<IReadOnlyList<WorkshopSimpleTaskLegacyDto>>.Success(items);
    }

    public async Task<Result<WorkshopSimpleTaskLegacyDto>> GetWorkshopSimpleTaskByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkshopSimpleTaskLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await (from t in _dbContext.WorkshopMaintenanceTaskLegacyRecords.AsNoTracking()
                          join c in _dbContext.TaskClassifications.AsNoTracking()
                              on new { Id = t.IdClasificacion, t.CompanyId } equals new { c.Id, c.CompanyId } into clsJoin
                          from c in clsJoin.DefaultIfEmpty()
                          where t.CompanyId == companyId && t.Id == id && !t.IsDeleted
                          select new WorkshopSimpleTaskLegacyDto(
                              t.Id,
                              t.CompanyId,
                              t.IdClasificacion,
                              c != null ? c.Name : string.Empty,
                              t.Nombre,
                              t.Descripcion ?? string.Empty,
                              t.Estatus))
            .FirstOrDefaultAsync(ct);

        if (item == null)
            return Result<WorkshopSimpleTaskLegacyDto>.Failure("Tarea no encontrada.", "NOT_FOUND");

        return Result<WorkshopSimpleTaskLegacyDto>.Success(item);
    }

    public async Task<Result<WorkshopSimpleTaskLegacyDto>> SaveWorkshopSimpleTaskLegacyAsync(
        int companyId,
        SaveWorkshopSimpleTaskLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkshopSimpleTaskLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<WorkshopSimpleTaskLegacyDto>.Failure("Nombre es requerido.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.Description))
            return Result<WorkshopSimpleTaskLegacyDto>.Failure("Descripción es requerida.", "VALIDATION_ERROR");

        if (request.ClassificationId < 0)
            return Result<WorkshopSimpleTaskLegacyDto>.Failure("Clasificación inválida.", "VALIDATION_ERROR");

        var name = request.Name.Trim();
        var description = request.Description.Trim();
        if (name.Length > 60)
            return Result<WorkshopSimpleTaskLegacyDto>.Failure("El nombre de la tarea no puede exceder 60 caracteres.", "VALIDATION_ERROR");

        string classificationName = string.Empty;
        if (request.ClassificationId > 0)
        {
            var classification = await _dbContext.TaskClassifications
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.ClassificationId && c.CompanyId == companyId && !c.IsDeleted && c.IsActive, ct);

            if (classification == null)
                return Result<WorkshopSimpleTaskLegacyDto>.Failure("Clasificación de tarea no encontrada.", "NOT_FOUND");

            classificationName = classification.Name;
        }

        var duplicate = await _dbContext.WorkshopMaintenanceTaskLegacyRecords
            .AsNoTracking()
            .AnyAsync(t => t.CompanyId == companyId
                && !t.IsDeleted
                && t.Estatus != "ELIMINADO"
                && (!request.Id.HasValue || t.Id != request.Id.Value)
                && t.Nombre.ToUpper() == name.ToUpperInvariant(), ct);

        if (duplicate)
            return Result<WorkshopSimpleTaskLegacyDto>.Failure("Ya existe una tarea activa con el mismo nombre.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        WorkshopMaintenanceTaskLegacyRecord entity;

        if (request.Id is > 0)
        {
            var existing = await _dbContext.WorkshopMaintenanceTaskLegacyRecords
                .FirstOrDefaultAsync(t => t.Id == request.Id.Value && t.CompanyId == companyId && !t.IsDeleted, ct);

            if (existing == null)
                return Result<WorkshopSimpleTaskLegacyDto>.Failure("Tarea no encontrada.", "NOT_FOUND");

            existing.IdClasificacion = request.ClassificationId;
            existing.Nombre = name;
            existing.Descripcion = description;
            existing.Estatus = "ACTIVO";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new WorkshopMaintenanceTaskLegacyRecord
            {
                CompanyId = companyId,
                IdClasificacion = request.ClassificationId,
                Nombre = name,
                Descripcion = description,
                Estatus = "ACTIVO",
                IdMttoSistema = 0,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.WorkshopMaintenanceTaskLegacyRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopSimpleTaskLegacyDto>.Success(new WorkshopSimpleTaskLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.IdClasificacion,
            classificationName,
            entity.Nombre,
            entity.Descripcion ?? string.Empty,
            entity.Estatus));
    }

    public async Task<Result<string>> DeleteWorkshopSimpleTaskLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.WorkshopMaintenanceTaskLegacyRecords
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Tarea no encontrada.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.Estatus = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Eliminado Correctamente");
    }
}
