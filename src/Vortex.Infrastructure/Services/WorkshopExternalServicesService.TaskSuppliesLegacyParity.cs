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
    public async Task<Result<MaintenanceTaskSupplyHeaderLegacyDto>> GetMaintenanceTaskSupplyHeaderLegacyAsync(
        int companyId,
        int taskId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || taskId <= 0)
            return Result<MaintenanceTaskSupplyHeaderLegacyDto>.Failure("Tarea de mantenimiento requerida.");

        var task = await _context.MaintenanceTaskStandards
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == taskId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (task == null)
            return Result<MaintenanceTaskSupplyHeaderLegacyDto>.Failure($"No existe la tarea estándar con ID {taskId}.");

        var suppliesResult = await ListMaintenanceTaskSuppliesLegacyAsync(companyId, taskId, ct);
        if (!suppliesResult.IsSuccess)
            return Result<MaintenanceTaskSupplyHeaderLegacyDto>.Failure(suppliesResult.Error!);

        return Result<MaintenanceTaskSupplyHeaderLegacyDto>.Success(new MaintenanceTaskSupplyHeaderLegacyDto(
            task.Id,
            task.TaskCode,
            task.TaskName,
            task.Description,
            suppliesResult.Value!));
    }

    public async Task<Result<IReadOnlyList<MaintenanceTaskSupplyLegacyItemDto>>> ListMaintenanceTaskSuppliesLegacyAsync(
        int companyId,
        int taskId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || taskId <= 0)
            return Result<IReadOnlyList<MaintenanceTaskSupplyLegacyItemDto>>.Failure("Tarea de mantenimiento requerida.");

        var rows = await (from s in _context.MaintenanceTaskRequiredSupplies.IgnoreQueryFilters()
                          join ext in _context.MaintenanceTaskSupplyLegacyExtensions.IgnoreQueryFilters()
                              on s.Id equals ext.MaintenanceTaskRequiredSupplyId into extGroup
                          from ext in extGroup.DefaultIfEmpty()
                          where s.CompanyId == companyId
                             && s.TaskId == taskId
                             && !s.IsDeleted
                             && s.IsActive
                             && (ext == null || (!ext.IsDeleted && !ext.IsCanceled))
                          orderby s.Id
                          select new { Supply = s, Ext = ext })
            .ToListAsync(ct);

        var result = rows.Select(r => new MaintenanceTaskSupplyLegacyItemDto(
            r.Supply.Id,
            r.Supply.TaskId,
            r.Ext?.PartId ?? 0,
            r.Supply.PartItemCode,
            r.Supply.PartDescription,
            r.Supply.WarehouseId,
            r.Ext?.MeasurementUnitId ?? 0,
            r.Supply.UnitOfMeasure,
            r.Supply.StandardQuantity,
            r.Supply.IsMandatoryReplacement,
            r.Supply.IsActive)).ToList();

        return Result<IReadOnlyList<MaintenanceTaskSupplyLegacyItemDto>>.Success(result);
    }

    public async Task<Result<SaveMaintenanceTaskSupplyLegacyResultDto>> SaveMaintenanceTaskSupplyLegacyAsync(
        int companyId,
        SaveMaintenanceTaskSupplyLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.TaskId <= 0)
            return Result<SaveMaintenanceTaskSupplyLegacyResultDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        if (request.Quantity <= 0m)
            return Result<SaveMaintenanceTaskSupplyLegacyResultDto>.Failure("La cantidad debe ser mayor a cero.");

        bool taskExists = await _context.MaintenanceTaskStandards
            .IgnoreQueryFilters()
            .AnyAsync(t => t.Id == request.TaskId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (!taskExists)
            return Result<SaveMaintenanceTaskSupplyLegacyResultDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var itemCode = !string.IsNullOrWhiteSpace(request.PartItemCode)
            ? request.PartItemCode.Trim().ToUpperInvariant()
            : (request.PartId > 0 ? $"ART-{request.PartId}" : string.Empty);
        var itemDesc = !string.IsNullOrWhiteSpace(request.PartDescription)
            ? request.PartDescription.Trim()
            : itemCode;

        if (string.IsNullOrWhiteSpace(itemCode) && string.IsNullOrWhiteSpace(itemDesc))
            return Result<SaveMaintenanceTaskSupplyLegacyResultDto>.Failure(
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

        var ext = await _context.MaintenanceTaskSupplyLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.MaintenanceTaskRequiredSupplyId == entity.Id && x.CompanyId == companyId, ct);
        if (ext == null)
        {
            ext = new MaintenanceTaskSupplyLegacyExtension
            {
                CompanyId = companyId,
                MaintenanceTaskRequiredSupplyId = entity.Id,
                CreatedBy = actor
            };
            _context.MaintenanceTaskSupplyLegacyExtensions.Add(ext);
        }

        ext.PartId = request.PartId;
        ext.MeasurementUnitId = request.MeasurementUnitId;
        ext.IsCanceled = false;
        ext.CanceledAtUtc = null;
        ext.CanceledBy = null;
        ext.IsDeleted = false;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var detail = new MaintenanceTaskSupplyLegacyItemDto(
            entity.Id,
            entity.TaskId,
            ext.PartId,
            entity.PartItemCode,
            entity.PartDescription,
            entity.WarehouseId,
            ext.MeasurementUnitId,
            entity.UnitOfMeasure,
            entity.StandardQuantity,
            entity.IsMandatoryReplacement,
            entity.IsActive);

        return Result<SaveMaintenanceTaskSupplyLegacyResultDto>.Success(
            new SaveMaintenanceTaskSupplyLegacyResultDto(entity.Id, $"Articulo {itemDesc} Guardado", detail));
    }

    public async Task<Result<string>> CancelMaintenanceTaskSupplyLegacyAsync(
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

        var ext = await _context.MaintenanceTaskSupplyLegacyExtensions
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
