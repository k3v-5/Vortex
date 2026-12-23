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
    public async Task<Result<CaptureWorkOrderTaskDatesWave08Response>> CaptureWorkOrderTaskDatesWave08Async(
        int companyId, CaptureWorkOrderTaskDatesWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == request.WorkOrderId && w.CompanyId == companyId && !w.IsDeleted, ct);
        if (order == null)
            return Result<CaptureWorkOrderTaskDatesWave08Response>.Failure("Orden de mantenimiento no encontrada.", "WORK_ORDER_NOT_FOUND");

        var task = await _dbContext.WorkOrderTasks
            .FirstOrDefaultAsync(t => t.Id == request.WorkOrderTaskId && t.WorkOrderId == order.Id, ct);
        if (task == null)
            return Result<CaptureWorkOrderTaskDatesWave08Response>.Failure("Tarea de mantenimiento no encontrada.", "TASK_NOT_FOUND");

        if (!request.StartDateUtc.HasValue)
        {
            return Result<CaptureWorkOrderTaskDatesWave08Response>.Failure(request.EndDateUtc.HasValue
                    ? "No es posible terminar. Primero capture la fecha de inicio."
                    : "Por favor capture la fecha de inicio.", "START_DATE_REQUIRED");
        }

        if (request.EndDateUtc.HasValue)
        {
            var hasPendingReq = await _dbContext.WorkOrderPartRequisitions
                .AnyAsync(r => r.WorkOrderId == order.Id && r.CompanyId == companyId && r.Status == "Pendiente", ct);
            if (hasPendingReq)
            {
                return Result<CaptureWorkOrderTaskDatesWave08Response>.Failure("No es posible terminar. Tiene requisiciones pendientes.", "PENDING_REQUISITIONS");
            }

            var hours = request.ActualHours > 0m
                ? request.ActualHours
                : Math.Max(0.5m, decimal.Round((decimal)(request.EndDateUtc.Value - request.StartDateUtc.Value).TotalHours, 2));
            task.Complete(hours);
            order.UpdateStatus("EN_PROCESO", user);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CaptureWorkOrderTaskDatesWave08Response>.Success(
                new CaptureWorkOrderTaskDatesWave08Response(task.Id, task.Status, task.ActualHours, "Fecha Término registrado."));
        }

        order.UpdateStatus("EN_PROCESO", user);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CaptureWorkOrderTaskDatesWave08Response>.Success(
            new CaptureWorkOrderTaskDatesWave08Response(task.Id, task.Status, task.ActualHours, "Inicio registrado."));
    }

    public async Task<Result<string>> CloseWorkOrderWave08Async(
        int companyId, CloseWorkOrderWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == request.WorkOrderId && w.CompanyId == companyId && !w.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Orden de mantenimiento no encontrada.", "WORK_ORDER_NOT_FOUND");

        var hasPendingTasks = await _dbContext.WorkOrderTasks
            .AnyAsync(t => t.WorkOrderId == order.Id && t.Status != "COMPLETADA", ct);
        if (hasPendingTasks)
            return Result<string>.Failure("No es posible cerrar la orden: existen tareas pendientes.", "PENDING_TASKS");

        var hasPendingReq = await _dbContext.WorkOrderPartRequisitions
            .AnyAsync(r => r.WorkOrderId == order.Id && r.CompanyId == companyId && r.Status == "Pendiente", ct);
        if (hasPendingReq)
            return Result<string>.Failure("No es posible terminar. Tiene requisiciones pendientes.", "PENDING_REQUISITIONS");

        order.UpdateStatus("CERRADA", user);
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Orden {order.Folio} cerrada correctamente.");
    }

    public async Task<Result<IReadOnlyList<WorkshopAppointmentSlotWave08Dto>>> GetWorkshopAppointmentsCalendarWave08Async(
        int companyId, DateTime? fromUtc = null, DateTime? toUtc = null, int? facilityId = null, CancellationToken ct = default)
    {
        var query = _dbContext.WorkshopAppointments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (fromUtc.HasValue)
            query = query.Where(a => a.ScheduledDateTimeUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(a => a.ScheduledDateTimeUtc <= toUtc.Value);
        if (facilityId.HasValue && facilityId.Value > 0)
            query = query.Where(a => a.WorkshopFacilityId == facilityId.Value);

        var items = await query
            .OrderBy(a => a.ScheduledDateTimeUtc)
            .Select(a => new WorkshopAppointmentSlotWave08Dto(
                a.Id, a.AppointmentFolio, a.UnitId, a.EconomicNumber, a.WorkshopFacilityId,
                a.ScheduledDateTimeUtc, a.BayAssigned, a.Status.ToString()))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkshopAppointmentSlotWave08Dto>>.Success(items);
    }

    public async Task<Result<WorkshopAppointmentSlotWave08Dto>> UpsertOrCancelWorkshopAppointmentWave08Async(
        int companyId, UpsertWorkshopAppointmentWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.AppointmentId.HasValue && request.AppointmentId.Value > 0)
        {
            var existing = await _dbContext.WorkshopAppointments
                .FirstOrDefaultAsync(a => a.Id == request.AppointmentId.Value && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (existing == null)
                return Result<WorkshopAppointmentSlotWave08Dto>.Failure("Cita de taller no encontrada.", "APPOINTMENT_NOT_FOUND");

            if (request.CancelAppointment)
                existing.Status = WorkshopAppointmentStatus.Cancelada;
            else
            {
                existing.ScheduledDateTimeUtc = request.ScheduledDateTimeUtc;
                existing.BayAssigned = request.BayAssigned;
                existing.ReasonForVisit = request.ReasonForVisit;
            }
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = user;
            await _dbContext.SaveChangesAsync(ct);

            return Result<WorkshopAppointmentSlotWave08Dto>.Success(new WorkshopAppointmentSlotWave08Dto(
                existing.Id, existing.AppointmentFolio, existing.UnitId, existing.EconomicNumber,
                existing.WorkshopFacilityId, existing.ScheduledDateTimeUtc, existing.BayAssigned, existing.Status.ToString()));
        }

        var unit = await _dbContext.Units.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        var entity = new WorkshopAppointment
        {
            CompanyId = companyId,
            AppointmentFolio = $"CITA-{now:yyyyMMddHHmmss}",
            UnitId = request.UnitId,
            EconomicNumber = unit?.EconomicNumber ?? $"U-{request.UnitId}",
            WorkshopFacilityId = request.WorkshopFacilityId,
            WorkshopName = $"Taller-{request.WorkshopFacilityId}",
            ScheduledDateTimeUtc = request.ScheduledDateTimeUtc,
            BayAssigned = string.IsNullOrWhiteSpace(request.BayAssigned) ? "Bahia-1" : request.BayAssigned,
            ReasonForVisit = request.ReasonForVisit,
            Status = WorkshopAppointmentStatus.Programada,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.WorkshopAppointments.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopAppointmentSlotWave08Dto>.Success(new WorkshopAppointmentSlotWave08Dto(
            entity.Id, entity.AppointmentFolio, entity.UnitId, entity.EconomicNumber,
            entity.WorkshopFacilityId, entity.ScheduledDateTimeUtc, entity.BayAssigned, entity.Status.ToString()));
    }
}
