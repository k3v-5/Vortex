using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<WorkshopMechanicalSystemOperationResultDto>> SaveWorkshopMechanicalSystemLegacyAsync(
        SaveWorkshopMechanicalSystemLegacyDto request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<WorkshopMechanicalSystemOperationResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<WorkshopMechanicalSystemOperationResultDto>.Failure("El nombre del sistema es requerido.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        WorkshopMechanicalSystemLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.WorkshopMechanicalSystemLegacyRecords
                .FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted, ct);

            if (existing == null)
                return Result<WorkshopMechanicalSystemOperationResultDto>.Failure("Sistema mecánico no encontrado.", "NOT_FOUND");

            if (existing.IsGlobalSystemRecord || existing.CompanyId != request.CompanyId)
            {
                return Result<WorkshopMechanicalSystemOperationResultDto>.Failure(
                    "No tiene permisos para editar, guardar o eliminar este registro",
                    "FORBIDDEN");
            }

            existing.Nombre = request.Nombre.Trim();
            existing.Descripcion = request.Descripcion?.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new WorkshopMechanicalSystemLegacyRecord
            {
                Nombre = request.Nombre.Trim(),
                Descripcion = request.Descripcion?.Trim(),
                IsGlobalSystemRecord = request.IsGlobalSystemRecord,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.WorkshopMechanicalSystemLegacyRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopMechanicalSystemOperationResultDto>.Success(
            new WorkshopMechanicalSystemOperationResultDto(true, entity.Id, $"El registro <b>{entity.Id}</b> fue Agregado!."));
    }

    public async Task<Result<WorkshopMechanicalSystemLegacyDto>> GetWorkshopMechanicalSystemByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkshopMechanicalSystemLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _dbContext.WorkshopMechanicalSystemLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted && (s.CompanyId == companyId || s.IsGlobalSystemRecord), ct);

        if (entity == null)
            return Result<WorkshopMechanicalSystemLegacyDto>.Failure("Sistema mecánico no encontrado.", "NOT_FOUND");

        return Result<WorkshopMechanicalSystemLegacyDto>.Success(
            new WorkshopMechanicalSystemLegacyDto(entity.Id, entity.Nombre, entity.Descripcion, entity.IsGlobalSystemRecord, entity.CompanyId));
    }

    public async Task<Result<string>> DeleteWorkshopMechanicalSystemLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.WorkshopMechanicalSystemLegacyRecords
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Sistema mecánico no encontrado.", "NOT_FOUND");

        if (existing.IsGlobalSystemRecord || existing.CompanyId != companyId)
            return Result<string>.Failure("No tiene permisos para editar, guardar o eliminar este registro", "FORBIDDEN");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Sistema eliminado correctamente.");
    }

    public async Task<Result<WorkshopMaintenanceTaskOperationResultDto>> SaveWorkshopMaintenanceTaskLegacyAsync(
        SaveWorkshopMaintenanceTaskLegacyDto request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<WorkshopMaintenanceTaskOperationResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Nombre) || request.IdMttoSistema <= 0)
        {
            return Result<WorkshopMaintenanceTaskOperationResultDto>.Failure(
                "El nombre de la tarea y el sistema mecánico son requeridos.",
                "VALIDATION_ERROR");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var estatus = string.IsNullOrWhiteSpace(request.Estatus) ? "ACTIVO" : request.Estatus.Trim().ToUpperInvariant();

        WorkshopMaintenanceTaskLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.WorkshopMaintenanceTaskLegacyRecords
                .FirstOrDefaultAsync(t => t.Id == request.Id && t.CompanyId == request.CompanyId && !t.IsDeleted, ct);

            if (existing == null)
                return Result<WorkshopMaintenanceTaskOperationResultDto>.Failure("Tarea de mantenimiento no encontrada.", "NOT_FOUND");

            existing.Nombre = request.Nombre.Trim();
            existing.Descripcion = request.Descripcion?.Trim();
            existing.Estatus = estatus;
            existing.IdClasificacion = request.IdClasificacion;
            existing.AnexarAOrdenMtto = request.AnexarAOrdenMtto;
            existing.IdMttoSistema = request.IdMttoSistema;
            existing.HorasEstandar = request.HorasEstandar;
            existing.MinutosEstandar = request.MinutosEstandar;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new WorkshopMaintenanceTaskLegacyRecord
            {
                Nombre = request.Nombre.Trim(),
                Descripcion = request.Descripcion?.Trim(),
                Estatus = estatus,
                IdClasificacion = request.IdClasificacion,
                AnexarAOrdenMtto = request.AnexarAOrdenMtto,
                IdMttoSistema = request.IdMttoSistema,
                HorasEstandar = request.HorasEstandar,
                MinutosEstandar = request.MinutosEstandar,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.WorkshopMaintenanceTaskLegacyRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopMaintenanceTaskOperationResultDto>.Success(
            new WorkshopMaintenanceTaskOperationResultDto(true, entity.Id, $"El registro {entity.Id} fue Agregado!."));
    }

    public async Task<Result<WorkshopMaintenanceTaskLegacyDto>> GetWorkshopMaintenanceTaskByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkshopMaintenanceTaskLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _dbContext.WorkshopMaintenanceTaskLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (entity == null)
            return Result<WorkshopMaintenanceTaskLegacyDto>.Failure("Tarea de mantenimiento no encontrada.", "NOT_FOUND");

        return Result<WorkshopMaintenanceTaskLegacyDto>.Success(new WorkshopMaintenanceTaskLegacyDto(
            entity.Id,
            entity.Nombre,
            entity.Descripcion,
            entity.Estatus,
            entity.IdClasificacion,
            entity.AnexarAOrdenMtto,
            entity.IdMttoSistema,
            entity.HorasEstandar,
            entity.MinutosEstandar,
            entity.CompanyId));
    }

    public async Task<Result<string>> DeleteWorkshopMaintenanceTaskLegacyAsync(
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
            return Result<string>.Failure("Tarea de mantenimiento no encontrada.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.Estatus = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Tarea Eliminada Correctamente.");
    }
}
