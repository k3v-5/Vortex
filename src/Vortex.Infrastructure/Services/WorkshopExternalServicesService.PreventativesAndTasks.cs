using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopExternalServicesService
{
    public async Task<Result<IEnumerable<PreventativeMaintenanceScheduleDto>>> GetPreventativeSchedulesAsync(string? status, CancellationToken ct = default)
    {
        try
        {
            var cid = CurrentCompanyId;
            var query = _context.PreventativeMaintenanceSchedules
                .Where(s => s.CompanyId == cid && !s.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status);

            var list = await query
                .OrderBy(s => s.NextMaintenanceDueDateUtc)
                .Select(s => MapScheduleToDto(s))
                .ToListAsync(ct);

            return Result<IEnumerable<PreventativeMaintenanceScheduleDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar programas preventivos");
            return Result<IEnumerable<PreventativeMaintenanceScheduleDto>>.Failure($"Error al listar preventivos: {ex.Message}");
        }
    }

    public async Task<Result<PreventativeMaintenanceScheduleDto>> CreatePreventativeScheduleAsync(CreatePreventativeScheduleDto dto, CancellationToken ct = default)
    {
        var val = await _createScheduleValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<PreventativeMaintenanceScheduleDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var cid = CurrentCompanyId;
            var nextKm = dto.LastMaintenanceOdometerKm + dto.ServiceIntervalKm;
            var nextDate = dto.LastMaintenanceDateUtc.AddDays(dto.ServiceIntervalDays);
            var remainingKm = nextKm - dto.CurrentOdometerKm;
            var health = Policy.EvaluatePreventativeHealth(dto.CurrentOdometerKm, nextKm, nextDate);

            var entity = new PreventativeMaintenanceSchedule
            {
                CompanyId = cid,
                UnitTractorId = dto.UnitTractorId,
                TractorEconomicNumber = dto.TractorEconomicNumber,
                TractorPlate = dto.TractorPlate,
                MaintenancePlanName = dto.MaintenancePlanName,
                ServiceIntervalKm = dto.ServiceIntervalKm,
                ServiceIntervalDays = dto.ServiceIntervalDays,
                LastMaintenanceOdometerKm = dto.LastMaintenanceOdometerKm,
                LastMaintenanceDateUtc = dto.LastMaintenanceDateUtc,
                NextMaintenanceOdometerKm = nextKm,
                NextMaintenanceDueDateUtc = nextDate,
                CurrentOdometerKm = dto.CurrentOdometerKm,
                RemainingKm = remainingKm,
                WarningKmThreshold = Policy.GetPreventativeWarningKmThreshold(),
                IsOverdue = health == "VENCIDO_CRITICO",
                Status = health,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "PM_MANAGER"
            };

            _context.PreventativeMaintenanceSchedules.Add(entity);
            await _context.SaveChangesAsync(ct);

            return Result<PreventativeMaintenanceScheduleDto>.Success(MapScheduleToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear programa preventivo");
            return Result<PreventativeMaintenanceScheduleDto>.Failure($"Fallo al crear preventivo: {ex.Message}");
        }
    }

    public async Task<Result<PreventativeMaintenanceScheduleDto>> UpdateOdometerPreventativeAsync(UpdateOdometerPreventativeDto dto, CancellationToken ct = default)
    {
        try
        {
            var schedule = await _context.PreventativeMaintenanceSchedules
                .FirstOrDefaultAsync(s => s.Id == dto.ScheduleId && s.CompanyId == CurrentCompanyId && !s.IsDeleted, ct);

            if (schedule == null)
                return Result<PreventativeMaintenanceScheduleDto>.Failure($"No se encontró el programa preventivo con ID {dto.ScheduleId}.");

            schedule.CurrentOdometerKm = dto.CurrentOdometerKm;
            schedule.RemainingKm = schedule.NextMaintenanceOdometerKm - dto.CurrentOdometerKm;
            var health = Policy.EvaluatePreventativeHealth(dto.CurrentOdometerKm, schedule.NextMaintenanceOdometerKm, schedule.NextMaintenanceDueDateUtc);
            schedule.IsOverdue = health == "VENCIDO_CRITICO";
            schedule.Status = health;
            schedule.UpdatedAtUtc = DateTime.UtcNow;
            schedule.UpdatedBy = "TELEMETRY_SYNC";

            await _context.SaveChangesAsync(ct);
            return Result<PreventativeMaintenanceScheduleDto>.Success(MapScheduleToDto(schedule));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar odómetro de preventivo {Id}", dto.ScheduleId);
            return Result<PreventativeMaintenanceScheduleDto>.Failure($"Error al sincronizar odómetro: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<MaintenanceTaskStandardDto>>> GetMaintenanceTasksAsync(string? systemCode, CancellationToken ct = default)
    {
        try
        {
            var cid = CurrentCompanyId;
            var query = _context.MaintenanceTaskStandards
                .Where(t => t.CompanyId == cid && !t.IsDeleted && t.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(systemCode))
                query = query.Where(t => t.VehicleSystemCode == systemCode);

            var list = await query
                .OrderBy(t => t.TaskCode)
                .Select(t => new MaintenanceTaskStandardDto(
                    t.Id,
                    t.TaskCode,
                    t.TaskName,
                    t.Description,
                    t.VehicleSystemCode,
                    t.StandardHours,
                    t.StandardMinutes,
                    t.IsPreventative,
                    t.TriggerIntervalKm,
                    t.BlocksUnitDispatch,
                    t.IsActive))
                .ToListAsync(ct);

            return Result<IEnumerable<MaintenanceTaskStandardDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar catálogo de tareas estándar");
            return Result<IEnumerable<MaintenanceTaskStandardDto>>.Failure($"Error al listar tareas: {ex.Message}");
        }
    }

    public async Task<Result<MaintenanceTaskStandardDto>> CreateMaintenanceTaskAsync(CreateMaintenanceTaskStandardDto dto, CancellationToken ct = default)
    {
        var val = await _createTaskValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<MaintenanceTaskStandardDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var cid = CurrentCompanyId;
            var exists = await _context.MaintenanceTaskStandards
                .AnyAsync(t => t.CompanyId == cid && t.TaskCode == dto.TaskCode && !t.IsDeleted, ct);

            if (exists)
                return Result<MaintenanceTaskStandardDto>.Failure($"Ya existe una tarea con el código '{dto.TaskCode}'.");

            var entity = new MaintenanceTaskStandard
            {
                CompanyId = cid,
                TaskCode = dto.TaskCode,
                TaskName = dto.TaskName,
                Description = dto.Description,
                VehicleSystemCode = dto.VehicleSystemCode,
                StandardHours = dto.StandardHours,
                StandardMinutes = dto.StandardMinutes,
                IsPreventative = dto.IsPreventative,
                TriggerIntervalKm = dto.TriggerIntervalKm,
                BlocksUnitDispatch = dto.BlocksUnitDispatch,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "TASK_ADMIN"
            };

            _context.MaintenanceTaskStandards.Add(entity);
            await _context.SaveChangesAsync(ct);

            return Result<MaintenanceTaskStandardDto>.Success(new MaintenanceTaskStandardDto(
                entity.Id,
                entity.TaskCode,
                entity.TaskName,
                entity.Description,
                entity.VehicleSystemCode,
                entity.StandardHours,
                entity.StandardMinutes,
                entity.IsPreventative,
                entity.TriggerIntervalKm,
                entity.BlocksUnitDispatch,
                entity.IsActive));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear tarea de mantenimiento");
            return Result<MaintenanceTaskStandardDto>.Failure($"Fallo al crear tarea estándar: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<MaintenanceTaskRequiredSupplyDto>>> GetTaskSuppliesAsync(int taskId, CancellationToken ct = default)
    {
        try
        {
            var cid = CurrentCompanyId;
            var list = await _context.MaintenanceTaskRequiredSupplies
                .Where(s => s.CompanyId == cid && s.TaskId == taskId && !s.IsDeleted && s.IsActive)
                .Select(s => new MaintenanceTaskRequiredSupplyDto(
                    s.Id,
                    s.TaskId,
                    s.PartItemCode,
                    s.PartDescription,
                    s.WarehouseId,
                    s.StandardQuantity,
                    s.UnitOfMeasure,
                    s.EstimatedUnitCostMxn,
                    s.IsMandatoryReplacement,
                    s.IsActive))
                .ToListAsync(ct);

            return Result<IEnumerable<MaintenanceTaskRequiredSupplyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar insumos de la tarea {TaskId}", taskId);
            return Result<IEnumerable<MaintenanceTaskRequiredSupplyDto>>.Failure($"Error al consultar insumos: {ex.Message}");
        }
    }

    public async Task<Result<MaintenanceTaskRequiredSupplyDto>> CreateTaskSupplyAsync(CreateTaskRequiredSupplyDto dto, CancellationToken ct = default)
    {
        try
        {
            var valResult = await _createSupplyValidator.ValidateAsync(dto, ct);
            if (!valResult.IsValid)
                return Result<MaintenanceTaskRequiredSupplyDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

            var cid = CurrentCompanyId;
            var taskExists = await _context.MaintenanceTaskStandards
                .AnyAsync(t => t.Id == dto.TaskId && t.CompanyId == cid && !t.IsDeleted, ct);

            if (!taskExists)
                return Result<MaintenanceTaskRequiredSupplyDto>.Failure($"No existe la tarea estándar con ID {dto.TaskId}.");

            var entity = new MaintenanceTaskRequiredSupply
            {
                CompanyId = cid,
                TaskId = dto.TaskId,
                PartItemCode = dto.PartItemCode,
                PartDescription = dto.PartDescription,
                WarehouseId = dto.WarehouseId,
                StandardQuantity = dto.StandardQuantity,
                UnitOfMeasure = dto.UnitOfMeasure,
                EstimatedUnitCostMxn = dto.EstimatedUnitCostMxn,
                IsMandatoryReplacement = dto.IsMandatoryReplacement,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "PARTS_MANAGER"
            };

            _context.MaintenanceTaskRequiredSupplies.Add(entity);
            await _context.SaveChangesAsync(ct);

            return Result<MaintenanceTaskRequiredSupplyDto>.Success(new MaintenanceTaskRequiredSupplyDto(
                entity.Id,
                entity.TaskId,
                entity.PartItemCode,
                entity.PartDescription,
                entity.WarehouseId,
                entity.StandardQuantity,
                entity.UnitOfMeasure,
                entity.EstimatedUnitCostMxn,
                entity.IsMandatoryReplacement,
                entity.IsActive));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al asociar insumo requerido a tarea {TaskId}", dto.TaskId);
            return Result<MaintenanceTaskRequiredSupplyDto>.Failure($"Fallo al registrar insumo requerido: {ex.Message}");
        }
    }

    private static ExternalRepairWorkOrderDto MapOrderToDto(ExternalRepairWorkOrder o) =>
        new(o.Id,
            o.WorkOrderFolio,
            o.UnitTractorId,
            o.TractorEconomicNumber,
            o.TractorPlate,
            o.CurrentOdometerKm,
            o.VendorId,
            o.VendorName,
            o.VendorRfc,
            o.VendorContactPhone,
            o.DriverEmployeeId,
            o.DriverFullName,
            o.ServiceCategory,
            o.FailureDescription,
            o.FailureLocationHighway,
            o.AuthorizedBudgetMxn,
            o.ActualCostMxn,
            o.InvoiceUuid,
            o.Status,
            o.AuthorizedByUsername,
            o.AuthorizedAtUtc,
            o.ReceivedAtUtc,
            o.CompletedAtUtc,
            o.SelloDigitalSha256);

    private static ShopBayAppointmentCalendarDto MapAppointmentToDto(ShopBayAppointmentCalendar a) =>
        new(a.Id,
            a.AppointmentFolio,
            a.UnitTractorId,
            a.TractorEconomicNumber,
            a.TractorPlate,
            a.WorkshopId,
            a.WorkshopName,
            a.ScheduledDateUtc,
            a.EstimatedDurationHours,
            a.ReasonCategory,
            a.OperationalComments,
            a.IsConfirmed,
            a.ConfirmedByUsername,
            a.ConfirmedAtUtc,
            a.IsReceived,
            a.ReceivedAtUtc,
            a.AssociatedWorkOrderId,
            a.Status);

    private static PreventativeMaintenanceScheduleDto MapScheduleToDto(PreventativeMaintenanceSchedule s) =>
        new(s.Id,
            s.UnitTractorId,
            s.TractorEconomicNumber,
            s.TractorPlate,
            s.MaintenancePlanName,
            s.ServiceIntervalKm,
            s.ServiceIntervalDays,
            s.LastMaintenanceOdometerKm,
            s.LastMaintenanceDateUtc,
            s.NextMaintenanceOdometerKm,
            s.NextMaintenanceDueDateUtc,
            s.CurrentOdometerKm,
            s.RemainingKm,
            s.WarningKmThreshold,
            s.IsOverdue,
            s.Status);
}
