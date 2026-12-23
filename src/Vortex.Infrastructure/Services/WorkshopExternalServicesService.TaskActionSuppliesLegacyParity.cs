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

public partial class WorkshopExternalServicesService
{
    public async Task<Result<MaintenanceTaskActionSupplyHeaderDto>> GetMaintenanceTaskActionSupplyHeaderLegacyAsync(
        int companyId,
        int taskId,
        int? actionTaskId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || taskId <= 0)
            return Result<MaintenanceTaskActionSupplyHeaderDto>.Failure("Tarea de mantenimiento requerida.");

        var task = await _context.MaintenanceTaskStandards
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == taskId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (task == null)
            return Result<MaintenanceTaskActionSupplyHeaderDto>.Failure($"No existe la tarea estándar con ID {taskId}.");

        var suppliesRes = await ListMaintenanceTaskActionSuppliesLegacyAsync(companyId, taskId, actionTaskId, ct);
        if (!suppliesRes.IsSuccess)
            return Result<MaintenanceTaskActionSupplyHeaderDto>.Failure(suppliesRes.Error!);

        var effectiveActionId = actionTaskId is > 0
            ? actionTaskId.Value
            : suppliesRes.Value!.Select(x => x.ActionTaskId).FirstOrDefault(id => id > 0);
        var groupName = suppliesRes.Value!.Select(x => x.TaskGroupName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n))
            ?? task.TaskName;

        return Result<MaintenanceTaskActionSupplyHeaderDto>.Success(new MaintenanceTaskActionSupplyHeaderDto(
            task.Id,
            effectiveActionId,
            task.TaskCode,
            groupName,
            task.Description,
            suppliesRes.Value!));
    }

    public async Task<Result<IReadOnlyList<MaintenanceTaskActionSupplyItemDto>>> ListMaintenanceTaskActionSuppliesLegacyAsync(
        int companyId,
        int taskId,
        int? actionTaskId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || taskId <= 0)
            return Result<IReadOnlyList<MaintenanceTaskActionSupplyItemDto>>.Failure("Tarea de mantenimiento requerida.");

        var rows = await (from s in _context.MaintenanceTaskRequiredSupplies.IgnoreQueryFilters()
                          join ext in _context.MaintenanceTaskActionSupplyLegacyExtensions.IgnoreQueryFilters()
                              on s.Id equals ext.MaintenanceTaskRequiredSupplyId
                          where s.CompanyId == companyId
                             && s.TaskId == taskId
                             && !s.IsDeleted
                             && s.IsActive
                             && !ext.IsDeleted
                             && !ext.IsCanceled
                             && (!actionTaskId.HasValue || actionTaskId.Value <= 0 || ext.ActionTaskId == actionTaskId.Value)
                          orderby s.Id
                          select new { Supply = s, Ext = ext })
            .ToListAsync(ct);

        var items = rows.Select(r => new MaintenanceTaskActionSupplyItemDto(
            r.Supply.Id,
            r.Supply.TaskId,
            r.Ext.ActionTaskId,
            r.Ext.TaskGroupName,
            r.Ext.PartId,
            r.Supply.PartItemCode,
            r.Supply.PartDescription,
            r.Supply.WarehouseId,
            r.Ext.MeasurementUnitId,
            r.Supply.UnitOfMeasure,
            r.Supply.StandardQuantity,
            r.Supply.IsMandatoryReplacement,
            r.Supply.IsActive)).ToList();

        return Result<IReadOnlyList<MaintenanceTaskActionSupplyItemDto>>.Success(items);
    }

    public async Task<Result<SaveMaintenanceTaskActionSupplyLegacyResultDto>> SaveMaintenanceTaskActionSupplyLegacyAsync(
        int companyId,
        SaveMaintenanceTaskActionSupplyLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.TaskId <= 0)
            return Result<SaveMaintenanceTaskActionSupplyLegacyResultDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        if (request.Quantity <= 0m)
            return Result<SaveMaintenanceTaskActionSupplyLegacyResultDto>.Failure("La cantidad debe ser mayor a cero.");

        var task = await _context.MaintenanceTaskStandards
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == request.TaskId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (task == null)
            return Result<SaveMaintenanceTaskActionSupplyLegacyResultDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var itemCode = !string.IsNullOrWhiteSpace(request.PartItemCode)
            ? request.PartItemCode.Trim().ToUpperInvariant()
            : (request.PartId > 0 ? $"ART-{request.PartId}" : string.Empty);
        var itemDesc = !string.IsNullOrWhiteSpace(request.PartDescription)
            ? request.PartDescription.Trim()
            : itemCode;

        if (string.IsNullOrWhiteSpace(itemCode) && string.IsNullOrWhiteSpace(itemDesc))
            return Result<SaveMaintenanceTaskActionSupplyLegacyResultDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        MaintenanceTaskRequiredSupply? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.MaintenanceTaskRequiredSupplies
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => s.Id == request.Id.Value && s.CompanyId == companyId && !s.IsDeleted, ct);
        }

        if (entity == null)
        {
            entity = new MaintenanceTaskRequiredSupply
            {
                CompanyId = companyId,
                TaskId = request.TaskId,
                CreatedBy = actor
            };
            _context.MaintenanceTaskRequiredSupplies.Add(entity);
        }

        entity.PartItemCode = itemCode;
        entity.PartDescription = itemDesc;
        entity.WarehouseId = request.WarehouseId is > 0 ? request.WarehouseId.Value : 1;
        entity.StandardQuantity = request.Quantity;
        entity.UnitOfMeasure = !string.IsNullOrWhiteSpace(request.UnitOfMeasure)
            ? request.UnitOfMeasure.Trim().ToUpperInvariant()
            : "PIEZA";
        entity.IsMandatoryReplacement = request.IsMandatoryReplacement;
        entity.IsActive = true;
        entity.IsDeleted = false;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var ext = await _context.MaintenanceTaskActionSupplyLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.MaintenanceTaskRequiredSupplyId == entity.Id && x.CompanyId == companyId, ct);
        if (ext == null)
        {
            ext = new MaintenanceTaskActionSupplyLegacyExtension
            {
                CompanyId = companyId,
                MaintenanceTaskRequiredSupplyId = entity.Id,
                CreatedBy = actor
            };
            _context.MaintenanceTaskActionSupplyLegacyExtensions.Add(ext);
        }

        ext.ActionTaskId = request.ActionTaskId > 0 ? request.ActionTaskId : request.TaskId;
        ext.TaskGroupName = !string.IsNullOrWhiteSpace(request.TaskGroupName) ? request.TaskGroupName.Trim() : task.TaskName;
        ext.PartId = request.PartId;
        ext.MeasurementUnitId = request.MeasurementUnitId;
        ext.IsCanceled = false;
        ext.CanceledAtUtc = null;
        ext.CanceledBy = null;
        ext.IsDeleted = false;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var detail = new MaintenanceTaskActionSupplyItemDto(
            entity.Id,
            entity.TaskId,
            ext.ActionTaskId,
            ext.TaskGroupName,
            ext.PartId,
            entity.PartItemCode,
            entity.PartDescription,
            entity.WarehouseId,
            ext.MeasurementUnitId,
            entity.UnitOfMeasure,
            entity.StandardQuantity,
            entity.IsMandatoryReplacement,
            entity.IsActive);

        return Result<SaveMaintenanceTaskActionSupplyLegacyResultDto>.Success(
            new SaveMaintenanceTaskActionSupplyLegacyResultDto(entity.Id, $"Articulo {itemDesc} Guardado", detail));
    }

    public async Task<Result<string>> CancelMaintenanceTaskActionSupplyLegacyAsync(
        int companyId,
        int supplyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || supplyId <= 0)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var entity = await _context.MaintenanceTaskRequiredSupplies
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Id == supplyId && s.CompanyId == companyId && !s.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedBy = actor;

        var ext = await _context.MaintenanceTaskActionSupplyLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.MaintenanceTaskRequiredSupplyId == entity.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsCanceled = true;
            ext.CanceledAtUtc = now;
            ext.CanceledBy = actor;
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{supplyId}</b> fue Cancelado!.");
    }
}
