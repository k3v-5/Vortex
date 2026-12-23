using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<IReadOnlyList<PreventiveTaskScheduleItemLegacyDto>>> QueryPreventiveTaskScheduleLegacyAsync(
        int companyId, int? planId = null, int? vehicleId = null, string? search = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PreventiveTaskScheduleItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var tasksQuery =
            from t in _dbContext.PreventivePlanTasks.AsNoTracking()
            join p in _dbContext.PreventiveMaintenancePlans.AsNoTracking() on t.PlanId equals p.Id
            where t.CompanyId == companyId && !t.IsDeleted && !p.IsDeleted && p.IsActive
            select new { Task = t, Plan = p };

        if (planId.HasValue && planId.Value > 0)
            tasksQuery = tasksQuery.Where(x => x.Task.PlanId == planId.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            tasksQuery = tasksQuery.Where(x => x.Task.TaskName.ToUpper().Contains(term)
                                               || x.Task.TaskCode.ToUpper().Contains(term)
                                               || x.Plan.PlanTitle.ToUpper().Contains(term));
        }

        var taskRows = await tasksQuery.OrderBy(x => x.Plan.PlanCode).ThenBy(x => x.Task.DisplaySequence).ToListAsync(ct);

        var forecastsQuery = _dbContext.PreventiveServiceForecasts.AsNoTracking()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted);
        if (vehicleId.HasValue && vehicleId.Value > 0)
            forecastsQuery = forecastsQuery.Where(f => f.VehicleId == vehicleId.Value);
        var forecasts = await forecastsQuery.ToListAsync(ct);

        var result = new List<PreventiveTaskScheduleItemLegacyDto>();
        foreach (var item in taskRows)
        {
            var matchedForecast = forecasts.FirstOrDefault(f => f.PlanId == item.Plan.Id);
            if (vehicleId.HasValue && vehicleId.Value > 0 && matchedForecast is null)
                continue;

            result.Add(new PreventiveTaskScheduleItemLegacyDto(
                item.Task.Id, item.Plan.Id, item.Plan.PlanCode, item.Plan.PlanTitle,
                item.Task.TaskCode, item.Task.TaskName, item.Task.ActionType,
                item.Task.StandardHours, item.Task.IsCriticalSafetyItem, item.Task.DisplaySequence,
                matchedForecast?.VehicleId, matchedForecast?.EconomicNumber ?? string.Empty,
                matchedForecast?.NextServiceTargetDateUtc, matchedForecast?.AlertStatus ?? "SIN_ASIGNACION"));
        }

        return Result<IReadOnlyList<PreventiveTaskScheduleItemLegacyDto>>.Success(result);
    }

    public async Task<Result<PreventiveCalendarMonthResultLegacyDto>> QueryPreventiveCalendarMonitorLegacyAsync(
        int companyId, int year, int month, DateTime? selectedDateUtc = null, int? vehicleId = null, CancellationToken ct = default)
    {
        if (companyId <= 0 || year < 2000 || month < 1 || month > 12)
            return Result<PreventiveCalendarMonthResultLegacyDto>.Failure("CompanyId, Year y Month válidos son obligatorios.", "VALIDATION_ERROR");

        var firstDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var nextMonth = firstDate.AddMonths(1);
        var selectedDay = (selectedDateUtc?.Date ?? DateTime.UtcNow.Date);
        var today = DateTime.UtcNow.Date;

        var query = _dbContext.PreventiveWorkshopAppointments
            .AsNoTracking()
            .Include(a => a.Plan)
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.ScheduledStartUtc >= firstDate && a.ScheduledStartUtc < nextMonth);

        if (vehicleId.HasValue && vehicleId.Value > 0)
            query = query.Where(a => a.VehicleId == vehicleId.Value);

        var appointments = await query.OrderBy(a => a.ScheduledStartUtc).ThenBy(a => a.Id).ToListAsync(ct);

        var markers = appointments.Select(a => new PreventiveCalendarAppointmentLegacyDto(
            a.Id, a.AppointmentFolio, a.VehicleId, a.EconomicNumber,
            a.Plan?.PlanTitle ?? string.Empty, a.WorkshopFacilityName, a.AssignedBaySlot,
            a.ScheduledStartUtc, a.ScheduledStartUtc.ToString("HH:mm", CultureInfo.InvariantCulture),
            a.AppointmentStatus, ResolveCalendarColorHex(a.AppointmentStatus, a.ScheduledStartUtc, today))).ToList();

        var dayItems = markers.Where(m => m.ScheduledStartUtc.Date == selectedDay).ToList();

        string? vehicleSummary = null;
        if (vehicleId.HasValue && vehicleId.Value > 0)
        {
            var fc = await _dbContext.PreventiveServiceForecasts.AsNoTracking()
                .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.VehicleId == vehicleId.Value && !f.IsDeleted, ct);
            if (fc != null)
                vehicleSummary = $"Unidad {fc.EconomicNumber}: {fc.AlertStatus} ({fc.RemainingDays} días / {fc.RemainingKilometers} kms)";
        }

        return Result<PreventiveCalendarMonthResultLegacyDto>.Success(new PreventiveCalendarMonthResultLegacyDto(
            year, month, selectedDay, vehicleSummary, markers, dayItems));
    }

    private static string ResolveCalendarColorHex(string status, DateTime scheduledStartUtc, DateTime today)
    {
        var norm = status.Trim().ToUpperInvariant();
        if (norm == "TERMINADO") return "#94e354";
        if (norm is "CANCELADO" or "CANCELLED") return "#B0B0B0";
        if (norm == "EN PROCESO") return "#FFA500";
        if (scheduledStartUtc.Date < today) return "#CD0000";
        if (scheduledStartUtc.Date == today) return "#FFF68F";
        return "#FFFFFF";
    }
}
