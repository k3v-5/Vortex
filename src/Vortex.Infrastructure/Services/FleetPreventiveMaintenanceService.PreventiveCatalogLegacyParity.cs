using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<PreventiveMaintenanceOperationResultDto>> SavePreventiveMaintenanceHeaderLegacyAsync(
        SavePreventiveMaintenanceHeaderLegacyDto request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PreventiveMaintenanceOperationResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<PreventiveMaintenanceOperationResultDto>.Failure("No se pudo guardar, por favor contacte a soporte", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        PreventiveMaintenanceHeaderLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.PreventiveMaintenanceHeaderLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<PreventiveMaintenanceOperationResultDto>.Failure("No se pudo guardar, por favor contacte a soporte", "NOT_FOUND");

            existing.Nombre = request.Nombre.Trim();
            existing.CadaKM = request.CadaKM;
            existing.Aviso1 = request.Aviso1;
            existing.Aviso2 = request.Aviso2;
            existing.Comentarios = request.Comentarios?.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new PreventiveMaintenanceHeaderLegacyRecord
            {
                Nombre = request.Nombre.Trim(),
                CadaKM = request.CadaKM,
                Aviso1 = request.Aviso1,
                Aviso2 = request.Aviso2,
                Comentarios = request.Comentarios?.Trim(),
                Estatus = "ACTIVO",
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.PreventiveMaintenanceHeaderLegacyRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<PreventiveMaintenanceOperationResultDto>.Success(
            new PreventiveMaintenanceOperationResultDto(true, entity.Id, "Guardado Correctamente"));
    }

    public async Task<Result<PreventiveMaintenanceHeaderLegacyDto>> GetPreventiveMaintenanceHeaderByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PreventiveMaintenanceHeaderLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _dbContext.PreventiveMaintenanceHeaderLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (header == null)
            return Result<PreventiveMaintenanceHeaderLegacyDto>.Failure("Programa preventivo no encontrado.", "NOT_FOUND");

        var details = await _dbContext.PreventiveMaintenanceDetailLegacyRecords
            .AsNoTracking()
            .Where(d => d.IdPreventivo == header.Id && d.CompanyId == companyId && !d.IsDeleted)
            .OrderBy(d => d.Id)
            .Select(d => new PreventiveMaintenanceDetailItemLegacyDto(d.Id, d.IdPreventivo, d.IdTarea, d.Observaciones))
            .ToListAsync(ct);

        return Result<PreventiveMaintenanceHeaderLegacyDto>.Success(new PreventiveMaintenanceHeaderLegacyDto(
            header.Id,
            header.Nombre,
            header.CadaKM,
            header.Aviso1,
            header.Aviso2,
            header.Comentarios,
            header.CompanyId,
            details));
    }

    public async Task<Result<string>> DeletePreventiveMaintenanceHeaderLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (id <= 0)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte", "VALIDATION_ERROR");

        var header = await _dbContext.PreventiveMaintenanceHeaderLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (header == null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        header.IsDeleted = true;
        header.Estatus = "ELIMINADO";
        header.DeletedAtUtc = now;
        header.DeletedBy = actor;

        var details = await _dbContext.PreventiveMaintenanceDetailLegacyRecords
            .Where(d => d.IdPreventivo == id && d.CompanyId == companyId && !d.IsDeleted)
            .ToListAsync(ct);

        foreach (var detail in details)
        {
            detail.IsDeleted = true;
            detail.DeletedAtUtc = now;
            detail.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<PreventiveMaintenanceOperationResultDto>> AddPreventiveMaintenanceDetailLegacyAsync(
        SavePreventiveMaintenanceDetailLegacyDto request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PreventiveMaintenanceOperationResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdPreventivo <= 0 || request.IdTarea <= 0)
            return Result<PreventiveMaintenanceOperationResultDto>.Failure("No se pudo guardar, por favor contacte a soporte", "VALIDATION_ERROR");

        var headerExists = await _dbContext.PreventiveMaintenanceHeaderLegacyRecords
            .AnyAsync(h => h.Id == request.IdPreventivo && h.CompanyId == request.CompanyId && !h.IsDeleted, ct);

        if (!headerExists)
            return Result<PreventiveMaintenanceOperationResultDto>.Failure("No se pudo guardar, por favor contacte a soporte", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var detail = new PreventiveMaintenanceDetailLegacyRecord
        {
            IdPreventivo = request.IdPreventivo,
            IdTarea = request.IdTarea,
            Observaciones = request.Observaciones?.Trim(),
            CompanyId = request.CompanyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        await _dbContext.PreventiveMaintenanceDetailLegacyRecords.AddAsync(detail, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PreventiveMaintenanceOperationResultDto>.Success(
            new PreventiveMaintenanceOperationResultDto(true, detail.Id, "Guardado Correctamente"));
    }

    public async Task<Result<string>> DeletePreventiveMaintenanceDetailLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (id <= 0)
            return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.", "VALIDATION_ERROR");

        var detail = await _dbContext.PreventiveMaintenanceDetailLegacyRecords
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (detail == null)
            return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.", "NOT_FOUND");

        detail.IsDeleted = true;
        detail.DeletedAtUtc = DateTime.UtcNow;
        detail.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("El Detalle fue Eliminado!.");
    }
}
