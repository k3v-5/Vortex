using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EquipmentChecklistService
{
    public async Task<Result<IReadOnlyList<EquipmentChecklistTemplateDto>>> GetTemplatesAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var templates = await _dbContext.EquipmentChecklistTemplates
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderBy(t => t.Code)
            .Select(t => new EquipmentChecklistTemplateDto(
                t.Id,
                t.CompanyId,
                t.Code,
                t.Title,
                t.EquipmentType,
                t.Category,
                t.VersionNumber,
                t.Description,
                t.SectionsJson,
                t.IsActive,
                t.RequiresSupervisorSign,
                t.EstimatedDurationMinutes,
                t.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EquipmentChecklistTemplateDto>>.Success(templates);
    }

    public async Task<Result<EquipmentChecklistTemplateDto>> CreateTemplateAsync(int companyId, CreateEquipmentChecklistTemplateRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.EquipmentChecklistTemplates
            .AnyAsync(t => t.CompanyId == companyId && t.Code == request.Code && !t.IsDeleted, cancellationToken);

        if (exists)
            return Result<EquipmentChecklistTemplateDto>.Failure("DUPLICATE_CODE", $"Ya existe una plantilla con el código {request.Code}.");

        var template = new EquipmentChecklistTemplate
        {
            CompanyId = companyId,
            Code = request.Code,
            Title = request.Title,
            EquipmentType = request.EquipmentType,
            Category = request.Category,
            VersionNumber = 1,
            Description = request.Description,
            SectionsJson = string.IsNullOrWhiteSpace(request.SectionsJson) ? "[]" : request.SectionsJson,
            IsActive = true,
            RequiresSupervisorSign = request.RequiresSupervisorSign,
            EstimatedDurationMinutes = request.EstimatedDurationMinutes
        };

        _dbContext.EquipmentChecklistTemplates.Add(template);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new EquipmentChecklistTemplateDto(
            template.Id,
            template.CompanyId,
            template.Code,
            template.Title,
            template.EquipmentType,
            template.Category,
            template.VersionNumber,
            template.Description,
            template.SectionsJson,
            template.IsActive,
            template.RequiresSupervisorSign,
            template.EstimatedDurationMinutes,
            template.CreatedAtUtc
        );

        return Result<EquipmentChecklistTemplateDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EquipmentChecklistExecutionDto>>> GetExecutionsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var executions = await _dbContext.EquipmentChecklistExecutions
            .Where(e => e.CompanyId == companyId && !e.IsDeleted)
            .OrderByDescending(e => e.ExecutionDateUtc)
            .Select(e => new EquipmentChecklistExecutionDto(
                e.Id,
                e.CompanyId,
                e.Folio,
                e.TemplateId,
                e.EquipmentEconomicNumber,
                e.EquipmentType,
                e.InspectorName,
                e.ExecutionDateUtc,
                e.Status,
                e.ScorePercentage,
                e.TotalItemsChecked,
                e.TotalDefectsFound,
                e.LocationYardOrBase,
                e.AnswersJson,
                e.InspectorDigitalSignature,
                e.SupervisorDigitalSignature,
                e.ApprovedAtUtc,
                e.ApprovedBy,
                e.GeneralNotes
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EquipmentChecklistExecutionDto>>.Success(executions);
    }

    public async Task<Result<EquipmentChecklistExecutionDto>> CreateExecutionAsync(int companyId, CreateEquipmentChecklistExecutionRequest request, CancellationToken cancellationToken = default)
    {
        var count = await _dbContext.EquipmentChecklistExecutions.CountAsync(e => e.CompanyId == companyId, cancellationToken);
        var folio = $"ECL-2026-{(count + 1):D4}";

        var status = request.TotalDefectsFound > 0 ? "DEFECTS_FOUND" : "COMPLETED";

        var execution = new EquipmentChecklistExecution
        {
            CompanyId = companyId,
            Folio = folio,
            TemplateId = request.TemplateId,
            EquipmentEconomicNumber = request.EquipmentEconomicNumber,
            EquipmentType = request.EquipmentType,
            InspectorName = request.InspectorName,
            ExecutionDateUtc = DateTime.UtcNow,
            Status = status,
            ScorePercentage = request.ScorePercentage,
            TotalItemsChecked = request.TotalItemsChecked,
            TotalDefectsFound = request.TotalDefectsFound,
            LocationYardOrBase = request.LocationYardOrBase,
            AnswersJson = request.AnswersJson,
            InspectorDigitalSignature = request.InspectorDigitalSignature,
            SupervisorDigitalSignature = string.Empty,
            GeneralNotes = request.GeneralNotes
        };

        _dbContext.EquipmentChecklistExecutions.Add(execution);

        var policy = _tenantPolicyProvider.GetPolicy<IEquipmentChecklistPolicy>(companyId);
        if (request.TotalDefectsFound > 0 && policy.RequireMandatoryActionPlanOnDefects)
        {
            var planCount = await _dbContext.EquipmentActionPlans.CountAsync(p => p.CompanyId == companyId, cancellationToken);
            var actionPlan = new EquipmentActionPlan
            {
                CompanyId = companyId,
                Folio = $"ACT-2026-{(planCount + 1):D4}",
                ExecutionId = execution.Id,
                EquipmentEconomicNumber = request.EquipmentEconomicNumber,
                Severity = request.TotalDefectsFound >= 3 ? "CRITICAL" : "HIGH",
                RootCause = $"Defectos detectados durante checklist {folio}",
                CorrectiveAction = "Revisión e intervención correctiva por equipo de taller",
                AssignedToTechnician = "Mecánico en Turno",
                TargetCompletionDateUtc = DateTime.UtcNow.AddDays(1),
                Status = "OPEN"
            };
            _dbContext.EquipmentActionPlans.Add(actionPlan);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new EquipmentChecklistExecutionDto(
            execution.Id,
            execution.CompanyId,
            execution.Folio,
            execution.TemplateId,
            execution.EquipmentEconomicNumber,
            execution.EquipmentType,
            execution.InspectorName,
            execution.ExecutionDateUtc,
            execution.Status,
            execution.ScorePercentage,
            execution.TotalItemsChecked,
            execution.TotalDefectsFound,
            execution.LocationYardOrBase,
            execution.AnswersJson,
            execution.InspectorDigitalSignature,
            execution.SupervisorDigitalSignature,
            execution.ApprovedAtUtc,
            execution.ApprovedBy,
            execution.GeneralNotes
        );

        return Result<EquipmentChecklistExecutionDto>.Success(dto);
    }

    public async Task<Result<EquipmentChecklistExecutionDto>> ApproveExecutionAsync(int companyId, ApproveEquipmentChecklistRequest request, CancellationToken cancellationToken = default)
    {
        var execution = await _dbContext.EquipmentChecklistExecutions
            .FirstOrDefaultAsync(e => e.Id == request.Id && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);

        if (execution == null)
            return Result<EquipmentChecklistExecutionDto>.Failure("NOT_FOUND", "No se encontró el checklist especificado.");

        var policy = _tenantPolicyProvider.GetPolicy<IEquipmentChecklistPolicy>(companyId);
        var hasSupervisorSign = !string.IsNullOrWhiteSpace(request.SupervisorDigitalSignature);

        if (!policy.ValidateChecklistCompletion(execution.TotalDefectsFound, hasSupervisorSign, out var failureReason))
        {
            return Result<EquipmentChecklistExecutionDto>.Failure(failureReason!, "No cumple con la política de aprobación del checklist.");
        }

        execution.SupervisorDigitalSignature = request.SupervisorDigitalSignature;
        execution.ApprovedBy = request.ApprovedBy;
        execution.ApprovedAtUtc = DateTime.UtcNow;
        execution.Status = "COMPLETED";
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            execution.GeneralNotes = $"{execution.GeneralNotes} | Visto Bueno: {request.Notes}".Trim();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new EquipmentChecklistExecutionDto(
            execution.Id,
            execution.CompanyId,
            execution.Folio,
            execution.TemplateId,
            execution.EquipmentEconomicNumber,
            execution.EquipmentType,
            execution.InspectorName,
            execution.ExecutionDateUtc,
            execution.Status,
            execution.ScorePercentage,
            execution.TotalItemsChecked,
            execution.TotalDefectsFound,
            execution.LocationYardOrBase,
            execution.AnswersJson,
            execution.InspectorDigitalSignature,
            execution.SupervisorDigitalSignature,
            execution.ApprovedAtUtc,
            execution.ApprovedBy,
            execution.GeneralNotes
        );

        return Result<EquipmentChecklistExecutionDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EquipmentActionPlanDto>>> GetActionPlansAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var plans = await _dbContext.EquipmentActionPlans
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => new EquipmentActionPlanDto(
                p.Id,
                p.CompanyId,
                p.Folio,
                p.ExecutionId,
                p.EquipmentEconomicNumber,
                p.Severity,
                p.RootCause,
                p.CorrectiveAction,
                p.AssignedToTechnician,
                p.TargetCompletionDateUtc,
                p.ActualCompletionDateUtc,
                p.Status,
                p.ResolutionNotes,
                p.LinkedWorkOrderId
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EquipmentActionPlanDto>>.Success(plans);
    }

    public async Task<Result<EquipmentActionPlanDto>> CreateActionPlanAsync(int companyId, CreateEquipmentActionPlanRequest request, CancellationToken cancellationToken = default)
    {
        var count = await _dbContext.EquipmentActionPlans.CountAsync(p => p.CompanyId == companyId, cancellationToken);
        var folio = $"ACT-2026-{(count + 1):D4}";

        var plan = new EquipmentActionPlan
        {
            CompanyId = companyId,
            Folio = folio,
            ExecutionId = request.ExecutionId,
            EquipmentEconomicNumber = request.EquipmentEconomicNumber,
            Severity = request.Severity,
            RootCause = request.RootCause,
            CorrectiveAction = request.CorrectiveAction,
            AssignedToTechnician = request.AssignedToTechnician,
            TargetCompletionDateUtc = request.TargetCompletionDateUtc,
            Status = "OPEN",
            LinkedWorkOrderId = request.LinkedWorkOrderId
        };

        _dbContext.EquipmentActionPlans.Add(plan);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new EquipmentActionPlanDto(
            plan.Id,
            plan.CompanyId,
            plan.Folio,
            plan.ExecutionId,
            plan.EquipmentEconomicNumber,
            plan.Severity,
            plan.RootCause,
            plan.CorrectiveAction,
            plan.AssignedToTechnician,
            plan.TargetCompletionDateUtc,
            plan.ActualCompletionDateUtc,
            plan.Status,
            plan.ResolutionNotes,
            plan.LinkedWorkOrderId
        );

        return Result<EquipmentActionPlanDto>.Success(dto);
    }

    public async Task<Result<EquipmentActionPlanDto>> ResolveActionPlanAsync(int companyId, ResolveEquipmentActionPlanRequest request, CancellationToken cancellationToken = default)
    {
        var plan = await _dbContext.EquipmentActionPlans
            .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);

        if (plan == null)
            return Result<EquipmentActionPlanDto>.Failure("NOT_FOUND", "Plan de acción no encontrado.");

        plan.Status = "RESOLVED";
        plan.ActualCompletionDateUtc = DateTime.UtcNow;
        plan.ResolutionNotes = $"Resuelto por {request.TechnicianName}: {request.ResolutionNotes}";

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new EquipmentActionPlanDto(
            plan.Id,
            plan.CompanyId,
            plan.Folio,
            plan.ExecutionId,
            plan.EquipmentEconomicNumber,
            plan.Severity,
            plan.RootCause,
            plan.CorrectiveAction,
            plan.AssignedToTechnician,
            plan.TargetCompletionDateUtc,
            plan.ActualCompletionDateUtc,
            plan.Status,
            plan.ResolutionNotes,
            plan.LinkedWorkOrderId
        );

        return Result<EquipmentActionPlanDto>.Success(dto);
    }
}
