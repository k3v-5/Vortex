using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EquipmentChecklistService
{
    public async Task<Result<IReadOnlyList<WorkshopTaskMasterDto>>> GetTaskMastersAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var tasks = await _dbContext.WorkshopTaskMasters
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderBy(t => t.TaskCode)
            .Select(t => new WorkshopTaskMasterDto(
                t.Id,
                t.CompanyId,
                t.TaskCode,
                t.Name,
                t.TargetEquipmentType,
                t.TaskClassificationId,
                t.PreventativeClassificationId,
                t.StandardHours,
                t.EstimatedLaborCostMxn,
                t.RequiresCertification,
                t.BlocksVehicleDispatch,
                t.IsActive,
                t.StandardOperatingProcedure
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WorkshopTaskMasterDto>>.Success(tasks);
    }

    public async Task<Result<WorkshopTaskMasterDto>> CreateTaskMasterAsync(int companyId, CreateWorkshopTaskMasterRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.WorkshopTaskMasters
            .AnyAsync(t => t.CompanyId == companyId && t.TaskCode == request.TaskCode && !t.IsDeleted, cancellationToken);

        if (exists)
            return Result<WorkshopTaskMasterDto>.Failure("DUPLICATE_CODE", $"Ya existe una tarea con el código {request.TaskCode}.");

        var task = new WorkshopTaskMaster
        {
            CompanyId = companyId,
            TaskCode = request.TaskCode,
            Name = request.Name,
            TargetEquipmentType = request.TargetEquipmentType,
            TaskClassificationId = request.TaskClassificationId,
            PreventativeClassificationId = request.PreventativeClassificationId,
            StandardHours = request.StandardHours,
            EstimatedLaborCostMxn = request.EstimatedLaborCostMxn,
            RequiresCertification = request.RequiresCertification,
            BlocksVehicleDispatch = request.BlocksVehicleDispatch,
            IsActive = true,
            StandardOperatingProcedure = request.StandardOperatingProcedure
        };

        _dbContext.WorkshopTaskMasters.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new WorkshopTaskMasterDto(
            task.Id,
            task.CompanyId,
            task.TaskCode,
            task.Name,
            task.TargetEquipmentType,
            task.TaskClassificationId,
            task.PreventativeClassificationId,
            task.StandardHours,
            task.EstimatedLaborCostMxn,
            task.RequiresCertification,
            task.BlocksVehicleDispatch,
            task.IsActive,
            task.StandardOperatingProcedure
        );

        return Result<WorkshopTaskMasterDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TaskClassificationDto>>> GetTaskClassificationsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var list = await _dbContext.TaskClassifications
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.Code)
            .Select(c => new TaskClassificationDto(
                c.Id,
                c.CompanyId,
                c.Code,
                c.Name,
                c.VehicleSystem,
                c.Description,
                c.IsActive
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TaskClassificationDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<PreventativeClassificationDto>>> GetPreventativeClassificationsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var list = await _dbContext.PreventativeClassifications
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderBy(p => p.Code)
            .Select(p => new PreventativeClassificationDto(
                p.Id,
                p.CompanyId,
                p.Code,
                p.Name,
                p.IntervalKilometers,
                p.IntervalDays,
                p.SeverityLevel,
                p.ScopeDescription,
                p.IsActive
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PreventativeClassificationDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<ScheduledTaskAssignmentDto>>> GetScheduledTasksAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var tasks = await _dbContext.ScheduledTaskAssignments
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderByDescending(s => s.ScheduledDateUtc)
            .Select(s => new ScheduledTaskAssignmentDto(
                s.Id,
                s.CompanyId,
                s.AssignmentFolio,
                s.TaskMasterId,
                s.EquipmentEconomicNumber,
                s.WorkOrderId,
                s.AssignedTechnician,
                s.ScheduledDateUtc,
                s.StartedAtUtc,
                s.CompletedAtUtc,
                s.Status,
                s.ActualLaborHours,
                s.TechnicianNotes
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ScheduledTaskAssignmentDto>>.Success(tasks);
    }

    public async Task<Result<ScheduledTaskAssignmentDto>> CreateScheduledTaskAsync(int companyId, CreateScheduledTaskAssignmentRequest request, CancellationToken cancellationToken = default)
    {
        var count = await _dbContext.ScheduledTaskAssignments.CountAsync(s => s.CompanyId == companyId, cancellationToken);
        var folio = $"SCH-2026-{(count + 1):D4}";

        var assignment = new ScheduledTaskAssignment
        {
            CompanyId = companyId,
            AssignmentFolio = folio,
            TaskMasterId = request.TaskMasterId,
            EquipmentEconomicNumber = request.EquipmentEconomicNumber,
            WorkOrderId = request.WorkOrderId,
            AssignedTechnician = request.AssignedTechnician,
            ScheduledDateUtc = request.ScheduledDateUtc,
            Status = "SCHEDULED",
            ActualLaborHours = 0m,
            TechnicianNotes = request.TechnicianNotes
        };

        _dbContext.ScheduledTaskAssignments.Add(assignment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new ScheduledTaskAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.AssignmentFolio,
            assignment.TaskMasterId,
            assignment.EquipmentEconomicNumber,
            assignment.WorkOrderId,
            assignment.AssignedTechnician,
            assignment.ScheduledDateUtc,
            assignment.StartedAtUtc,
            assignment.CompletedAtUtc,
            assignment.Status,
            assignment.ActualLaborHours,
            assignment.TechnicianNotes
        );

        return Result<ScheduledTaskAssignmentDto>.Success(dto);
    }
}
