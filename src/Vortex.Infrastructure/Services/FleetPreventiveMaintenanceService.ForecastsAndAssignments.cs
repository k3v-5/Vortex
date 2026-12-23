using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<List<VehiclePreventiveAssignmentDto>>> GetVehicleAssignmentsAsync(int companyId, CancellationToken ct = default)
    {
        var assignments = await _dbContext.VehiclePreventiveAssignments
            .Where(a => a.CompanyId == companyId || companyId <= 0)
            .ToListAsync(ct);

        var planIds = assignments.Select(a => a.PlanId).Distinct().ToList();
        var plans = await _dbContext.PreventiveMaintenancePlans
            .Where(p => planIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        var list = assignments.Select(a =>
        {
            plans.TryGetValue(a.PlanId, out var plan);
            return new VehiclePreventiveAssignmentDto(
                a.Id, a.CompanyId, a.PlanId, plan?.PlanTitle ?? "Plan General", a.VehicleId, a.EconomicNumber,
                a.VehicleModel, a.StartingOdometerKms, a.AssignedDateUtc, a.IsActive);
        }).ToList();

        return Result<List<VehiclePreventiveAssignmentDto>>.Success(list);
    }

    public async Task<Result<VehiclePreventiveAssignmentDto>> AssignPlanToVehicleAsync(int companyId, CreateVehicleAssignmentDto dto, CancellationToken ct = default)
    {
        var plan = await _dbContext.PreventiveMaintenancePlans.FirstOrDefaultAsync(p => p.Id == dto.PlanId, ct);
        if (plan == null) return Result<VehiclePreventiveAssignmentDto>.Failure("Plan preventivo no existe.");

        var assignment = new VehiclePreventiveAssignment
        {
            CompanyId = companyId,
            PlanId = dto.PlanId,
            VehicleId = dto.VehicleId,
            EconomicNumber = dto.EconomicNumber.ToUpperInvariant(),
            VehicleModel = dto.VehicleModel,
            StartingOdometerKms = dto.StartingOdometerKms,
            AssignedDateUtc = DateTime.UtcNow,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };
        await _dbContext.VehiclePreventiveAssignments.AddAsync(assignment, ct);

        var existingForecast = await _dbContext.PreventiveServiceForecasts
            .FirstOrDefaultAsync(f => f.VehicleId == dto.VehicleId && f.CompanyId == companyId, ct);

        if (existingForecast == null)
        {
            var targetKms = dto.StartingOdometerKms + plan.IntervalKilometers;
            var targetDate = DateTime.UtcNow.AddDays(plan.IntervalDays);
            var forecast = new PreventiveServiceForecast
            {
                CompanyId = companyId,
                VehicleId = dto.VehicleId,
                EconomicNumber = dto.EconomicNumber.ToUpperInvariant(),
                PlanId = dto.PlanId,
                LastServiceOdometerKms = dto.StartingOdometerKms,
                LastServiceDateUtc = DateTime.UtcNow,
                CurrentOdometerKms = dto.StartingOdometerKms,
                CurrentOdometerDateUtc = DateTime.UtcNow,
                NextServiceTargetKms = targetKms,
                NextServiceTargetDateUtc = targetDate,
                RemainingKilometers = plan.IntervalKilometers,
                RemainingDays = plan.IntervalDays,
                AlertStatus = "OK",
                UrgencyLevel = "NORMAL",
                IsServiceScheduled = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            await _dbContext.PreventiveServiceForecasts.AddAsync(forecast, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<VehiclePreventiveAssignmentDto>.Success(new VehiclePreventiveAssignmentDto(
            assignment.Id, assignment.CompanyId, assignment.PlanId, plan.PlanTitle, assignment.VehicleId,
            assignment.EconomicNumber, assignment.VehicleModel, assignment.StartingOdometerKms, assignment.AssignedDateUtc, assignment.IsActive));
    }

    public async Task<Result<List<PreventiveServiceForecastDto>>> GetServiceForecastsAsync(int companyId, string? alertStatus = null, CancellationToken ct = default)
    {
        var query = _dbContext.PreventiveServiceForecasts
            .Where(f => f.CompanyId == companyId || companyId <= 0);

        if (!string.IsNullOrWhiteSpace(alertStatus))
        {
            var normalizedAlert = alertStatus.ToUpperInvariant();
            query = query.Where(f => f.AlertStatus == normalizedAlert);
        }

        var forecasts = await query.ToListAsync(ct);
        var planIds = forecasts.Select(f => f.PlanId).Distinct().ToList();
        var plans = await _dbContext.PreventiveMaintenancePlans
            .Where(p => planIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        var list = forecasts.Select(f =>
        {
            plans.TryGetValue(f.PlanId, out var plan);
            return new PreventiveServiceForecastDto(
                f.Id, f.CompanyId, f.VehicleId, f.EconomicNumber, f.PlanId, plan?.PlanTitle ?? "Plan",
                f.LastServiceOdometerKms, f.LastServiceDateUtc, f.CurrentOdometerKms, f.CurrentOdometerDateUtc,
                f.NextServiceTargetKms, f.NextServiceTargetDateUtc, f.RemainingKilometers, f.RemainingDays,
                f.AlertStatus, f.UrgencyLevel, f.IsServiceScheduled, f.ScheduledAppointmentId);
        }).ToList();

        return Result<List<PreventiveServiceForecastDto>>.Success(list);
    }

    public async Task<Result<PreventiveServiceForecastDto>> UpdateVehicleOdometerAndForecastAsync(int companyId, int vehicleId, int newOdometerKms, CancellationToken ct = default)
    {
        var forecast = await _dbContext.PreventiveServiceForecasts
            .FirstOrDefaultAsync(f => f.VehicleId == vehicleId && (f.CompanyId == companyId || companyId <= 0), ct);
        if (forecast == null) return Result<PreventiveServiceForecastDto>.Failure($"No se encontró registro de pronóstico para la unidad {vehicleId}.");

        forecast.CurrentOdometerKms = newOdometerKms;
        forecast.CurrentOdometerDateUtc = DateTime.UtcNow;
        forecast.RemainingKilometers = forecast.NextServiceTargetKms - newOdometerKms;

        var daysElapsed = (int)(DateTime.UtcNow - forecast.LastServiceDateUtc).TotalDays;
        var plan = await _dbContext.PreventiveMaintenancePlans.FirstOrDefaultAsync(p => p.Id == forecast.PlanId, ct);
        var intervalDays = plan?.IntervalDays ?? 90;
        forecast.RemainingDays = intervalDays - daysElapsed;

        var policy = _policyProvider.GetPolicy<IFleetPreventiveMaintenancePolicy>(companyId);
        forecast.AlertStatus = policy.CalculateForecastAlert(forecast.RemainingKilometers, forecast.RemainingDays);
        forecast.UrgencyLevel = forecast.AlertStatus switch
        {
            "URGENTE" => "CRITICO",
            "VENCIDO" => "CRITICO",
            "PROXIMO" => "ATENCION",
            _ => "NORMAL"
        };
        forecast.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var planTitle = plan?.PlanTitle ?? "Plan";
        return Result<PreventiveServiceForecastDto>.Success(new PreventiveServiceForecastDto(
            forecast.Id, forecast.CompanyId, forecast.VehicleId, forecast.EconomicNumber, forecast.PlanId, planTitle,
            forecast.LastServiceOdometerKms, forecast.LastServiceDateUtc, forecast.CurrentOdometerKms, forecast.CurrentOdometerDateUtc,
            forecast.NextServiceTargetKms, forecast.NextServiceTargetDateUtc, forecast.RemainingKilometers, forecast.RemainingDays,
            forecast.AlertStatus, forecast.UrgencyLevel, forecast.IsServiceScheduled, forecast.ScheduledAppointmentId));
    }
}
