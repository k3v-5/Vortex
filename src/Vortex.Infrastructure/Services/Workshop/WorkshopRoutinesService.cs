using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Workshop;

public sealed class WorkshopRoutinesService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateMaintenanceRoutinePlanRequest> _routineValidator;
    private readonly IValidator<CreateWorkshopStandardTaskRequest> _taskValidator;
    private readonly IValidator<UpdateWorkshopStandardTaskRequest>? _updateTaskValidator;

    public WorkshopRoutinesService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateMaintenanceRoutinePlanRequest> routineValidator,
        IValidator<CreateWorkshopStandardTaskRequest> taskValidator,
        IValidator<UpdateWorkshopStandardTaskRequest>? updateTaskValidator = null)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _routineValidator = routineValidator ?? throw new ArgumentNullException(nameof(routineValidator));
        _taskValidator = taskValidator ?? throw new ArgumentNullException(nameof(taskValidator));
        _updateTaskValidator = updateTaskValidator;
    }

    private int ResolveCompanyId(int? companyId)
    {
        if (companyId.HasValue && companyId.Value > 0)
            return companyId.Value;
        return _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 0;
    }

    public async Task<Result<MaintenanceRoutinePlanDto>> CreateRoutinePlanAsync(CreateMaintenanceRoutinePlanRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _routineValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<MaintenanceRoutinePlanDto>.Failure($"Validación fallida: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);

        var plan = new MaintenanceRoutinePlan
        {
            CompanyId = targetCompanyId,
            RoutineCode = request.RoutineCode.Trim().ToUpperInvariant(),
            RoutineName = request.RoutineName.Trim(),
            VehicleTargetType = request.VehicleTargetType.Trim(),
            EveryKilometers = request.EveryKilometers,
            EveryEngineHours = request.EveryEngineHours,
            EveryDays = request.EveryDays,
            WarningNoticeKm1 = request.WarningNoticeKm1,
            WarningNoticeKm2 = request.WarningNoticeKm2,
            EstimatedStandardCost = request.EstimatedStandardCost,
            EstimatedDurationMinutes = request.EstimatedDurationMinutes,
            BlocksVehicleOnOverdue = request.BlocksVehicleOnOverdue,
            Notes = request.Notes?.Trim() ?? string.Empty,
            IsActive = true,
            CreatedBy = "SYSTEM"
        };

        _dbContext.MaintenanceRoutinePlans.Add(plan);
        await _dbContext.SaveChangesAsync(ct);

        return Result<MaintenanceRoutinePlanDto>.Success(MapToRoutineDto(plan));
    }

    public async Task<Result<IReadOnlyList<MaintenanceRoutinePlanDto>>> GetRoutinePlansAsync(int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var list = await _dbContext.MaintenanceRoutinePlans
            .AsNoTracking()
            .Include(r => r.Tasks)
                .ThenInclude(t => t.RequiredParts)
            .Where(r => r.CompanyId == targetCompanyId)
            .OrderBy(r => r.EveryKilometers)
            .ToListAsync(ct);

        return Result<IReadOnlyList<MaintenanceRoutinePlanDto>>.Success(list.Select(MapToRoutineDto).ToList());
    }

    public async Task<Result<MaintenanceRoutinePlanDto>> GetRoutinePlanByIdAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var plan = await _dbContext.MaintenanceRoutinePlans
            .AsNoTracking()
            .Include(r => r.Tasks)
                .ThenInclude(t => t.RequiredParts)
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId, ct);

        if (plan == null)
            return Result<MaintenanceRoutinePlanDto>.Failure($"La rutina de mantenimiento con ID {id} no existe.");

        return Result<MaintenanceRoutinePlanDto>.Success(MapToRoutineDto(plan));
    }

    public async Task<Result<WorkshopStandardTaskDto>> CreateStandardTaskAsync(CreateWorkshopStandardTaskRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _taskValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<WorkshopStandardTaskDto>.Failure($"Validación fallida: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);

        bool codeExists = await _dbContext.WorkshopStandardTasks
            .AnyAsync(t => t.CompanyId == targetCompanyId && t.TaskCode == request.TaskCode.Trim().ToUpperInvariant() && !t.IsDeleted, ct);
        if (codeExists)
            return Result<WorkshopStandardTaskDto>.Failure($"Ya existe una tarea con el código '{request.TaskCode}' en esta empresa.");

        var policy = _policyProvider.GetPolicy<IWorkshopManagementPolicy>(targetCompanyId);
        decimal hourlyRate = request.StandardLaborRatePerHour > 0 ? request.StandardLaborRatePerHour : policy.StandardLaborHourRate;

        var task = new WorkshopStandardTask
        {
            CompanyId = targetCompanyId,
            MaintenanceRoutinePlanId = request.MaintenanceRoutinePlanId,
            TaskCode = request.TaskCode.Trim().ToUpperInvariant(),
            TaskName = request.TaskName.Trim(),
            SpecialtyCategory = request.SpecialtyCategory.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            StandardMinutes = request.StandardMinutes,
            StandardLaborRatePerHour = hourlyRate,
            RequiresSpareParts = request.RequiresSpareParts,
            IsMandatorySecurityPoint = request.IsMandatorySecurityPoint,
            IsActive = true,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        if (request.RequiredParts != null && request.RequiredParts.Count > 0)
        {
            foreach (var part in request.RequiredParts)
            {
                task.RequiredParts.Add(new WorkshopTaskSparePartRequirement
                {
                    CompanyId = targetCompanyId,
                    ProductPartId = part.ProductPartId,
                    PartCode = part.PartCode.Trim().ToUpperInvariant(),
                    PartDescription = part.PartDescription.Trim(),
                    QuantityRequired = part.QuantityRequired,
                    UnitOfMeasure = part.UnitOfMeasure.Trim().ToUpperInvariant(),
                    EstimatedUnitCost = part.EstimatedUnitCost,
                    CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                });
            }
        }

        _dbContext.WorkshopStandardTasks.Add(task);
        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopStandardTaskDto>.Success(MapToTaskDto(task));
    }

    public async Task<Result<IReadOnlyList<WorkshopStandardTaskDto>>> GetStandardTasksAsync(int? companyId = null, int? routinePlanId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var query = _dbContext.WorkshopStandardTasks
            .AsNoTracking()
            .Include(t => t.RequiredParts)
            .Where(t => t.CompanyId == targetCompanyId);

        if (routinePlanId.HasValue)
        {
            query = query.Where(t => t.MaintenanceRoutinePlanId == routinePlanId.Value);
        }

        var list = await query.OrderBy(t => t.TaskCode).ToListAsync(ct);
        return Result<IReadOnlyList<WorkshopStandardTaskDto>>.Success(list.Select(MapToTaskDto).ToList());
    }

    public async Task<Result<WorkshopStandardTaskDto>> GetStandardTaskByIdAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var task = await _dbContext.WorkshopStandardTasks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Include(t => t.RequiredParts)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (task == null || task.IsDeleted)
            return Result<WorkshopStandardTaskDto>.Failure($"La tarea de taller con ID {id} no existe.");

        if (task.CompanyId != 0 && task.CompanyId != targetCompanyId)
            return Result<WorkshopStandardTaskDto>.Failure("No tiene permisos para consultar este registro de otra empresa.");

        return Result<WorkshopStandardTaskDto>.Success(MapToTaskDto(task));
    }

    public async Task<Result<WorkshopStandardTaskDto>> UpdateStandardTaskAsync(int id, UpdateWorkshopStandardTaskRequest request, int? companyId = null, CancellationToken ct = default)
    {
        if (_updateTaskValidator != null)
        {
            var validation = await _updateTaskValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<WorkshopStandardTaskDto>.Failure($"Validación fallida: {errors}");
            }
        }

        int targetCompanyId = ResolveCompanyId(companyId);

        var task = await _dbContext.WorkshopStandardTasks
            .IgnoreQueryFilters()
            .Include(t => t.RequiredParts)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (task == null || task.IsDeleted)
            return Result<WorkshopStandardTaskDto>.Failure($"La tarea de taller con ID {id} no existe.");

        if (task.CompanyId == 0)
            return Result<WorkshopStandardTaskDto>.Failure("No tiene permisos para editar, guardar o eliminar este registro.");

        if (task.CompanyId != targetCompanyId)
            return Result<WorkshopStandardTaskDto>.Failure("No tiene permisos para editar, guardar o eliminar este registro.");

        if (string.IsNullOrWhiteSpace(request.TaskName))
            return Result<WorkshopStandardTaskDto>.Failure("El nombre de la acción/tarea es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.TaskCode))
            return Result<WorkshopStandardTaskDto>.Failure("El código de la acción/tarea es obligatorio.");

        bool duplicateCode = await _dbContext.WorkshopStandardTasks
            .AnyAsync(t => t.CompanyId == targetCompanyId && t.TaskCode == request.TaskCode.Trim().ToUpperInvariant() && t.Id != id && !t.IsDeleted, ct);

        if (duplicateCode)
            return Result<WorkshopStandardTaskDto>.Failure($"Ya existe una tarea con el código '{request.TaskCode}' en esta empresa.");

        task.TaskCode = request.TaskCode.Trim().ToUpperInvariant();
        task.TaskName = request.TaskName.Trim();
        task.SpecialtyCategory = request.SpecialtyCategory.Trim();
        task.Description = request.Description?.Trim() ?? string.Empty;
        task.StandardMinutes = request.StandardMinutes;
        task.StandardLaborRatePerHour = request.StandardLaborRatePerHour;
        task.RequiresSpareParts = request.RequiresSpareParts;
        task.IsMandatorySecurityPoint = request.IsMandatorySecurityPoint;
        task.IsActive = request.IsActive;
        task.UpdatedAtUtc = DateTime.UtcNow;
        task.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopStandardTaskDto>.Success(MapToTaskDto(task));
    }

    public async Task<Result<bool>> DeleteStandardTaskAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var task = await _dbContext.WorkshopStandardTasks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (task == null || task.IsDeleted)
            return Result<bool>.Failure($"La tarea de taller con ID {id} no existe.");

        if (task.CompanyId == 0)
            return Result<bool>.Failure("No tiene permisos para editar, guardar o eliminar este registro.");

        if (task.CompanyId != targetCompanyId)
            return Result<bool>.Failure("No tiene permisos para editar, guardar o eliminar este registro.");

        bool isUsedInAssignments = await _dbContext.ScheduledTaskAssignments
            .AnyAsync(s => s.CompanyId == targetCompanyId && s.TaskMasterId == id && !s.IsDeleted, ct);

        if (isUsedInAssignments)
            return Result<bool>.Failure("No es posible eliminar una acción o tarea si ya fue utilizada en órdenes de mantenimiento.");

        task.IsDeleted = true;
        task.DeletedAtUtc = DateTime.UtcNow;
        task.DeletedBy = _tenantContext.CurrentUser ?? "SYSTEM";
        task.IsActive = false;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static MaintenanceRoutinePlanDto MapToRoutineDto(MaintenanceRoutinePlan plan) => new(
        plan.Id,
        plan.CompanyId,
        plan.RoutineCode,
        plan.RoutineName,
        plan.VehicleTargetType,
        plan.EveryKilometers,
        plan.EveryEngineHours,
        plan.EveryDays,
        plan.WarningNoticeKm1,
        plan.WarningNoticeKm2,
        plan.EstimatedStandardCost,
        plan.EstimatedDurationMinutes,
        plan.BlocksVehicleOnOverdue,
        plan.Notes,
        plan.IsActive,
        plan.Tasks.Select(MapToTaskDto).ToList()
    );

    private static WorkshopStandardTaskDto MapToTaskDto(WorkshopStandardTask task) => new(
        task.Id,
        task.CompanyId,
        task.MaintenanceRoutinePlanId,
        task.TaskCode,
        task.TaskName,
        task.SpecialtyCategory,
        task.Description,
        task.StandardMinutes,
        task.StandardLaborRatePerHour,
        task.RequiresSpareParts,
        task.IsMandatorySecurityPoint,
        task.IsActive,
        task.RequiredParts.Select(MapToPartDto).ToList()
    );

    private static WorkshopTaskSparePartRequirementDto MapToPartDto(WorkshopTaskSparePartRequirement part) => new(
        part.Id,
        part.WorkshopStandardTaskId,
        part.ProductPartId,
        part.PartCode,
        part.PartDescription,
        part.QuantityRequired,
        part.UnitOfMeasure,
        part.EstimatedUnitCost
    );
}
