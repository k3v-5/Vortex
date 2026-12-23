using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<List<MechanicalSystemDto>>> GetMechanicalSystemsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.MechanicalSystemCatalogs
            .Where(s => s.CompanyId == companyId || companyId <= 0)
            .OrderBy(s => s.DisplayOrder)
            .Select(s => new MechanicalSystemDto(s.Id, s.CompanyId, s.SystemCode, s.Name, s.Description, s.SubsystemCategory, s.IsActive, s.DisplayOrder))
            .ToListAsync(ct);

        return Result<List<MechanicalSystemDto>>.Success(list);
    }

    public async Task<Result<MechanicalSystemDto>> CreateMechanicalSystemAsync(int companyId, CreateMechanicalSystemDto dto, CancellationToken ct = default)
    {
        var entity = new MechanicalSystemCatalog
        {
            CompanyId = companyId,
            SystemCode = dto.SystemCode.ToUpperInvariant(),
            Name = dto.Name,
            Description = dto.Description,
            SubsystemCategory = dto.SubsystemCategory.ToUpperInvariant(),
            DisplayOrder = dto.DisplayOrder,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };
        await _dbContext.MechanicalSystemCatalogs.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<MechanicalSystemDto>.Success(new MechanicalSystemDto(
            entity.Id, entity.CompanyId, entity.SystemCode, entity.Name, entity.Description, entity.SubsystemCategory, entity.IsActive, entity.DisplayOrder));
    }

    public async Task<Result<List<PreventiveClassificationDto>>> GetClassificationsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.PreventiveServiceClassifications
            .Where(c => c.CompanyId == companyId || companyId <= 0)
            .Select(c => new PreventiveClassificationDto(c.Id, c.CompanyId, c.ClassificationCode, c.Name, c.Description, c.EstimatedDurationHours, c.StandardLaborCost, c.RequiresDockPit, c.IsActive))
            .ToListAsync(ct);

        return Result<List<PreventiveClassificationDto>>.Success(list);
    }

    public async Task<Result<PreventiveClassificationDto>> CreateClassificationAsync(int companyId, CreatePreventiveClassificationDto dto, CancellationToken ct = default)
    {
        var entity = new PreventiveServiceClassification
        {
            CompanyId = companyId,
            ClassificationCode = dto.ClassificationCode.ToUpperInvariant(),
            Name = dto.Name,
            Description = dto.Description,
            EstimatedDurationHours = dto.EstimatedDurationHours,
            StandardLaborCost = dto.StandardLaborCost,
            RequiresDockPit = dto.RequiresDockPit,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };
        await _dbContext.PreventiveServiceClassifications.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PreventiveClassificationDto>.Success(new PreventiveClassificationDto(
            entity.Id, entity.CompanyId, entity.ClassificationCode, entity.Name, entity.Description, entity.EstimatedDurationHours, entity.StandardLaborCost, entity.RequiresDockPit, entity.IsActive));
    }

    public async Task<Result<List<PreventivePlanDto>>> GetPreventivePlansAsync(int companyId, CancellationToken ct = default)
    {
        var plans = await _dbContext.PreventiveMaintenancePlans
            .Where(p => p.CompanyId == companyId || companyId <= 0)
            .ToListAsync(ct);

        var planIds = plans.Select(p => p.Id).ToList();
        var allTasks = await _dbContext.PreventivePlanTasks
            .Where(t => planIds.Contains(t.PlanId))
            .OrderBy(t => t.DisplaySequence)
            .ToListAsync(ct);

        var systemIds = allTasks.Select(t => t.SystemId).Distinct().ToList();
        var systems = await _dbContext.MechanicalSystemCatalogs
            .Where(s => systemIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, ct);

        var classificationIds = plans.Select(p => p.ClassificationId).Distinct().ToList();
        var classifications = await _dbContext.PreventiveServiceClassifications
            .Where(c => classificationIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, ct);

        var result = plans.Select(p =>
        {
            classifications.TryGetValue(p.ClassificationId, out var classification);
            var planTasks = allTasks
                .Where(t => t.PlanId == p.Id)
                .Select(t =>
                {
                    systems.TryGetValue(t.SystemId, out var sys);
                    return new PreventivePlanTaskDto(t.Id, t.PlanId, t.SystemId, sys?.Name ?? "Sistema General", t.TaskCode, t.TaskName, t.ActionType, t.StandardHours, t.IsCriticalSafetyItem, t.DisplaySequence);
                }).ToList();

            return new PreventivePlanDto(
                p.Id, p.CompanyId, p.ClassificationId, classification?.Name ?? "General", p.PlanCode, p.PlanTitle,
                p.TargetVehicleType, p.IntervalKilometers, p.IntervalDays, p.ToleranceKilometers, p.ToleranceDays,
                p.EstimatedTotalCost, p.IsActive, planTasks);
        }).ToList();

        return Result<List<PreventivePlanDto>>.Success(result);
    }

    public async Task<Result<PreventivePlanDto>> GetPlanByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var p = await _dbContext.PreventiveMaintenancePlans
            .FirstOrDefaultAsync(x => x.Id == id && (x.CompanyId == companyId || companyId <= 0), ct);
        if (p == null) return Result<PreventivePlanDto>.Failure($"Plan con ID {id} no encontrado.");

        var classification = await _dbContext.PreventiveServiceClassifications
            .FirstOrDefaultAsync(c => c.Id == p.ClassificationId, ct);

        var tasks = await _dbContext.PreventivePlanTasks
            .Where(t => t.PlanId == p.Id)
            .OrderBy(t => t.DisplaySequence)
            .ToListAsync(ct);

        var sysIds = tasks.Select(t => t.SystemId).Distinct().ToList();
        var systems = await _dbContext.MechanicalSystemCatalogs
            .Where(s => sysIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, ct);

        var planTasks = tasks.Select(t =>
        {
            systems.TryGetValue(t.SystemId, out var sys);
            return new PreventivePlanTaskDto(t.Id, t.PlanId, t.SystemId, sys?.Name ?? "Sistema General", t.TaskCode, t.TaskName, t.ActionType, t.StandardHours, t.IsCriticalSafetyItem, t.DisplaySequence);
        }).ToList();

        return Result<PreventivePlanDto>.Success(new PreventivePlanDto(
            p.Id, p.CompanyId, p.ClassificationId, classification?.Name ?? "General", p.PlanCode, p.PlanTitle,
            p.TargetVehicleType, p.IntervalKilometers, p.IntervalDays, p.ToleranceKilometers, p.ToleranceDays,
            p.EstimatedTotalCost, p.IsActive, planTasks));
    }

    public async Task<Result<PreventivePlanDto>> CreatePreventivePlanAsync(int companyId, CreatePreventivePlanDto dto, CancellationToken ct = default)
    {
        var plan = new PreventiveMaintenancePlan
        {
            CompanyId = companyId,
            ClassificationId = dto.ClassificationId,
            PlanCode = dto.PlanCode.ToUpperInvariant(),
            PlanTitle = dto.PlanTitle,
            TargetVehicleType = dto.TargetVehicleType.ToUpperInvariant(),
            IntervalKilometers = dto.IntervalKilometers,
            IntervalDays = dto.IntervalDays,
            ToleranceKilometers = dto.ToleranceKilometers,
            ToleranceDays = dto.ToleranceDays,
            EstimatedTotalCost = dto.EstimatedTotalCost,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };
        await _dbContext.PreventiveMaintenancePlans.AddAsync(plan, ct);
        await _dbContext.SaveChangesAsync(ct);

        var classification = await _dbContext.PreventiveServiceClassifications
            .FirstOrDefaultAsync(c => c.Id == plan.ClassificationId, ct);

        return Result<PreventivePlanDto>.Success(new PreventivePlanDto(
            plan.Id, plan.CompanyId, plan.ClassificationId, classification?.Name ?? "General", plan.PlanCode, plan.PlanTitle,
            plan.TargetVehicleType, plan.IntervalKilometers, plan.IntervalDays, plan.ToleranceKilometers, plan.ToleranceDays,
            plan.EstimatedTotalCost, plan.IsActive, new List<PreventivePlanTaskDto>()));
    }

    public async Task<Result<PreventivePlanTaskDto>> CreateTaskToPlanAsync(int companyId, CreatePlanTaskDto dto, CancellationToken ct = default)
    {
        var plan = await _dbContext.PreventiveMaintenancePlans.FirstOrDefaultAsync(p => p.Id == dto.PlanId, ct);
        if (plan == null) return Result<PreventivePlanTaskDto>.Failure("El plan preventivo especificado no existe.");

        var task = new PreventivePlanTask
        {
            CompanyId = companyId,
            PlanId = dto.PlanId,
            SystemId = dto.SystemId,
            TaskCode = dto.TaskCode.ToUpperInvariant(),
            TaskName = dto.TaskName,
            ActionType = dto.ActionType.ToUpperInvariant(),
            StandardHours = dto.StandardHours,
            IsCriticalSafetyItem = dto.IsCriticalSafetyItem,
            DisplaySequence = dto.DisplaySequence,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };
        await _dbContext.PreventivePlanTasks.AddAsync(task, ct);
        await _dbContext.SaveChangesAsync(ct);

        var sys = await _dbContext.MechanicalSystemCatalogs.FirstOrDefaultAsync(s => s.Id == dto.SystemId, ct);
        return Result<PreventivePlanTaskDto>.Success(new PreventivePlanTaskDto(
            task.Id, task.PlanId, task.SystemId, sys?.Name ?? "Sistema", task.TaskCode, task.TaskName, task.ActionType, task.StandardHours, task.IsCriticalSafetyItem, task.DisplaySequence));
    }
}
