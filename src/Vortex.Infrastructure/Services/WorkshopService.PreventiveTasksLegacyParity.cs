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
    public async Task<Result<WorkshopPreventiveTaskOperationResultDto>> SaveWorkshopPreventiveTaskLegacyAsync(
        SaveWorkshopPreventiveTaskLegacyDto request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<WorkshopPreventiveTaskOperationResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Nombre) || request.IdMttoSistema <= 0)
        {
            return Result<WorkshopPreventiveTaskOperationResultDto>.Failure(
                "El nombre de la tarea preventiva y el sistema mecánico son requeridos.",
                "VALIDATION_ERROR");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var estatus = string.IsNullOrWhiteSpace(request.Estatus) ? "ACTIVO" : request.Estatus.Trim().ToUpperInvariant();
        var unitMeasure = string.IsNullOrWhiteSpace(request.TipoUnidadMedida) ? "KM" : request.TipoUnidadMedida.Trim().ToUpperInvariant();

        WorkshopPreventiveTaskLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.WorkshopPreventiveTaskLegacyRecords
                .FirstOrDefaultAsync(t => t.Id == request.Id && t.CompanyId == request.CompanyId && !t.IsDeleted, ct);

            if (existing == null)
                return Result<WorkshopPreventiveTaskOperationResultDto>.Failure("Tarea preventiva no encontrada.", "NOT_FOUND");

            existing.Nombre = request.Nombre.Trim();
            existing.Descripcion = request.Descripcion?.Trim();
            existing.Estatus = estatus;
            existing.PrimerServicioKm = request.PrimerServicioKm;
            existing.PrimerServicioHs = request.PrimerServicioHs;
            existing.CadaKm = request.CadaKm;
            existing.CadaHs = request.CadaHs;
            existing.AvisoKm1 = request.AvisoKm1;
            existing.AvisoHs1 = request.AvisoHs1;
            existing.AvisoKm2 = request.AvisoKm2;
            existing.AvisoHs2 = request.AvisoHs2;
            existing.EsPreventivo = true;
            existing.ReportePreventivos = request.ReportePreventivos;
            existing.IdMttoSistema = request.IdMttoSistema;
            existing.IdMttoAccion = request.IdMttoAccion;
            existing.Codigo = request.Codigo?.Trim();
            existing.IdClasificacionPreventivo = request.IdClasificacionPreventivo;
            existing.TipoUnidadMedida = unitMeasure;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new WorkshopPreventiveTaskLegacyRecord
            {
                Nombre = request.Nombre.Trim(),
                Descripcion = request.Descripcion?.Trim(),
                Estatus = estatus,
                PrimerServicioKm = request.PrimerServicioKm,
                PrimerServicioHs = request.PrimerServicioHs,
                CadaKm = request.CadaKm,
                CadaHs = request.CadaHs,
                AvisoKm1 = request.AvisoKm1,
                AvisoHs1 = request.AvisoHs1,
                AvisoKm2 = request.AvisoKm2,
                AvisoHs2 = request.AvisoHs2,
                EsPreventivo = true,
                ReportePreventivos = request.ReportePreventivos,
                IdMttoSistema = request.IdMttoSistema,
                IdMttoAccion = request.IdMttoAccion,
                Codigo = request.Codigo?.Trim(),
                IdClasificacionPreventivo = request.IdClasificacionPreventivo,
                TipoUnidadMedida = unitMeasure,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.WorkshopPreventiveTaskLegacyRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopPreventiveTaskOperationResultDto>.Success(
            new WorkshopPreventiveTaskOperationResultDto(true, entity.Id, $"El registro <b>{entity.Id}</b> fue Agregado!."));
    }

    public async Task<Result<WorkshopPreventiveTaskLegacyDto>> GetWorkshopPreventiveTaskByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkshopPreventiveTaskLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _dbContext.WorkshopPreventiveTaskLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (entity == null)
            return Result<WorkshopPreventiveTaskLegacyDto>.Failure("Tarea preventiva no encontrada.", "NOT_FOUND");

        return Result<WorkshopPreventiveTaskLegacyDto>.Success(new WorkshopPreventiveTaskLegacyDto(
            entity.Id,
            entity.Nombre,
            entity.Descripcion,
            entity.Estatus,
            entity.PrimerServicioKm,
            entity.PrimerServicioHs,
            entity.CadaKm,
            entity.CadaHs,
            entity.AvisoKm1,
            entity.AvisoHs1,
            entity.AvisoKm2,
            entity.AvisoHs2,
            entity.EsPreventivo,
            entity.ReportePreventivos,
            entity.IdMttoSistema,
            entity.IdMttoAccion,
            entity.Codigo,
            entity.IdClasificacionPreventivo,
            entity.TipoUnidadMedida,
            entity.CompanyId));
    }

    public async Task<Result<string>> DeleteWorkshopPreventiveTaskLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.WorkshopPreventiveTaskLegacyRecords
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Tarea preventiva no encontrada.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.Estatus = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Registro Eliminado Correctamente.");
    }

    public async Task<Result<IReadOnlyList<WorkshopTaskActionDetailLegacyDto>>> ListWorkshopTaskActionDetailsLegacyAsync(
        int companyId,
        int taskId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkshopTaskActionDetailLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _dbContext.WorkshopPreventiveTaskActionDetailLegacyRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.IdMttoTarea == taskId && !d.IsDeleted)
            .OrderBy(d => d.Id)
            .Select(d => new WorkshopTaskActionDetailLegacyDto(
                d.Id,
                d.IdMttoTarea,
                d.IdMttoSistema,
                d.IdMttoAccion,
                d.Observaciones,
                d.HorasManoObra,
                d.HorasTotales,
                d.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkshopTaskActionDetailLegacyDto>>.Success(items);
    }

    public async Task<Result<WorkshopTaskActionDetailLegacyDto>> AddWorkshopTaskActionDetailLegacyAsync(
        SaveWorkshopTaskActionDetailLegacyDto request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<WorkshopTaskActionDetailLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdMttoTarea <= 0 || request.IdMttoSistema <= 0 || request.IdMttoAccion <= 0)
        {
            return Result<WorkshopTaskActionDetailLegacyDto>.Failure(
                "La tarea, el sistema y la acción mecánica son requeridos.",
                "VALIDATION_ERROR");
        }

        var detail = new WorkshopPreventiveTaskActionDetailLegacyRecord
        {
            IdMttoTarea = request.IdMttoTarea,
            IdMttoSistema = request.IdMttoSistema,
            IdMttoAccion = request.IdMttoAccion,
            Observaciones = request.Observaciones?.Trim().ToUpperInvariant(),
            HorasManoObra = request.HorasManoObra,
            HorasTotales = request.HorasTotales,
            CompanyId = request.CompanyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };

        await _dbContext.WorkshopPreventiveTaskActionDetailLegacyRecords.AddAsync(detail, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopTaskActionDetailLegacyDto>.Success(new WorkshopTaskActionDetailLegacyDto(
            detail.Id,
            detail.IdMttoTarea,
            detail.IdMttoSistema,
            detail.IdMttoAccion,
            detail.Observaciones,
            detail.HorasManoObra,
            detail.HorasTotales,
            detail.CompanyId));
    }

    public async Task<Result<string>> DeleteWorkshopTaskActionDetailLegacyAsync(
        int companyId,
        int detailId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.WorkshopPreventiveTaskActionDetailLegacyRecords
            .FirstOrDefaultAsync(d => d.Id == detailId && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Detalle de acción no encontrado.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Registro Eliminado Correctamente.");
    }

    public Task<Result<ReopenWorkshopOrderResultDto>> ReopenWorkshopOrderLegacyAsync(
        ReopenWorkshopOrderLegacyDto request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Task.FromResult(Result<ReopenWorkshopOrderResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY"));

        if (request.IdOrden <= 0)
            return Task.FromResult(Result<ReopenWorkshopOrderResultDto>.Failure("Orden inválida.", "VALIDATION_ERROR"));

        if (request.HasStartedTasks)
        {
            return Task.FromResult(Result<ReopenWorkshopOrderResultDto>.Failure(
                "No pudo Ser Cancelado Revise no Tenga Tareas Iniciadas",
                "HAS_STARTED_TASKS"));
        }

        return Task.FromResult(Result<ReopenWorkshopOrderResultDto>.Success(
            new ReopenWorkshopOrderResultDto(true, request.IdOrden, "la orden fue abierta Correctamente.")));
    }
}
