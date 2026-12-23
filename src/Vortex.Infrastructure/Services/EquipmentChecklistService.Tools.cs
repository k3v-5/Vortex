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
    public async Task<Result<IReadOnlyList<WorkshopToolItemDto>>> GetToolsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var tools = await _dbContext.WorkshopToolItems
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderBy(t => t.ToolCode)
            .Select(t => new WorkshopToolItemDto(
                t.Id,
                t.CompanyId,
                t.ToolCode,
                t.Name,
                t.SerialNumber,
                t.Brand,
                t.Model,
                t.ToolType,
                t.AcquisitionCostMxn,
                t.RequiresCalibration,
                t.LastCalibrationUtc,
                t.NextCalibrationDueUtc,
                t.Status,
                t.CurrentLocationOrBay
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WorkshopToolItemDto>>.Success(tools);
    }

    public async Task<Result<WorkshopToolItemDto>> CreateToolAsync(int companyId, CreateWorkshopToolItemRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.WorkshopToolItems
            .AnyAsync(t => t.CompanyId == companyId && t.ToolCode == request.ToolCode && !t.IsDeleted, cancellationToken);

        if (exists)
            return Result<WorkshopToolItemDto>.Failure("DUPLICATE_CODE", $"Ya existe una herramienta con el código {request.ToolCode}.");

        var policy = _tenantPolicyProvider.GetPolicy<IEquipmentChecklistPolicy>(companyId);
        DateTime? nextDue = request.RequiresCalibration && request.LastCalibrationUtc.HasValue
            ? request.LastCalibrationUtc.Value.AddDays(policy.ToolCalibrationMaxIntervalDays)
            : null;

        var tool = new WorkshopToolItem
        {
            CompanyId = companyId,
            ToolCode = request.ToolCode,
            Name = request.Name,
            SerialNumber = request.SerialNumber,
            Brand = request.Brand,
            Model = request.Model,
            ToolType = request.ToolType,
            AcquisitionCostMxn = request.AcquisitionCostMxn,
            RequiresCalibration = request.RequiresCalibration,
            LastCalibrationUtc = request.LastCalibrationUtc,
            NextCalibrationDueUtc = nextDue,
            Status = "AVAILABLE",
            CurrentLocationOrBay = request.CurrentLocationOrBay
        };

        _dbContext.WorkshopToolItems.Add(tool);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new WorkshopToolItemDto(
            tool.Id,
            tool.CompanyId,
            tool.ToolCode,
            tool.Name,
            tool.SerialNumber,
            tool.Brand,
            tool.Model,
            tool.ToolType,
            tool.AcquisitionCostMxn,
            tool.RequiresCalibration,
            tool.LastCalibrationUtc,
            tool.NextCalibrationDueUtc,
            tool.Status,
            tool.CurrentLocationOrBay
        );

        return Result<WorkshopToolItemDto>.Success(dto);
    }

    public async Task<Result<ToolAssignmentRecordDto>> AssignToolAsync(int companyId, AssignToolRequest request, CancellationToken cancellationToken = default)
    {
        var tool = await _dbContext.WorkshopToolItems
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == request.ToolId && !t.IsDeleted, cancellationToken);

        if (tool == null)
            return Result<ToolAssignmentRecordDto>.Failure("NOT_FOUND", $"Herramienta con ID {request.ToolId} no encontrada.");

        if (tool.Status != "AVAILABLE")
            return Result<ToolAssignmentRecordDto>.Failure("NOT_AVAILABLE", $"La herramienta {tool.ToolCode} no está disponible actualmente ({tool.Status}).");

        var policy = _tenantPolicyProvider.GetPolicy<IEquipmentChecklistPolicy>(companyId);
        if (tool.RequiresCalibration)
        {
            var limit = DateTime.UtcNow.AddDays(-policy.ToolCalibrationMaxIntervalDays);
            if (!tool.LastCalibrationUtc.HasValue || tool.LastCalibrationUtc.Value < limit)
            {
                return Result<ToolAssignmentRecordDto>.Failure("TOOL_CALIBRATION_EXPIRED", $"La herramienta {tool.ToolCode} requiere calibración obligatoria antes de ser prestada.");
            }
        }

        tool.Status = "ASSIGNED";
        tool.CurrentLocationOrBay = $"Custodia: {request.AssignedToTechnician}";

        var record = new ToolAssignmentRecord
        {
            CompanyId = companyId,
            ToolId = tool.Id,
            AssignedToTechnician = request.AssignedToTechnician,
            HandoverDateUtc = DateTime.UtcNow,
            ExpectedReturnDateUtc = request.ExpectedReturnDateUtc,
            Status = "ACTIVE",
            HandoverCondition = request.HandoverCondition,
            SupervisedBy = request.SupervisedBy
        };

        _dbContext.ToolAssignmentRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new ToolAssignmentRecordDto(
            record.Id,
            record.CompanyId,
            record.ToolId,
            record.AssignedToTechnician,
            record.HandoverDateUtc,
            record.ExpectedReturnDateUtc,
            record.ActualReturnDateUtc,
            record.Status,
            record.HandoverCondition,
            record.ReturnCondition,
            record.SupervisedBy
        );

        return Result<ToolAssignmentRecordDto>.Success(dto);
    }

    public async Task<Result<ToolAssignmentRecordDto>> ReturnToolAsync(int companyId, ReturnToolRequest request, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.ToolAssignmentRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == request.AssignmentId && !r.IsDeleted, cancellationToken);

        if (record == null)
            return Result<ToolAssignmentRecordDto>.Failure("NOT_FOUND", $"Registro de préstamo {request.AssignmentId} no encontrado.");

        if (record.Status == "RETURNED")
            return Result<ToolAssignmentRecordDto>.Failure("ALREADY_RETURNED", "La herramienta ya ha sido devuelta.");

        record.Status = "RETURNED";
        record.ActualReturnDateUtc = DateTime.UtcNow;
        record.ReturnCondition = request.ReturnCondition;

        var tool = await _dbContext.WorkshopToolItems
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == record.ToolId && !t.IsDeleted, cancellationToken);

        if (tool != null)
        {
            tool.Status = "AVAILABLE";
            tool.CurrentLocationOrBay = "Taller Central - Anaquel A";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new ToolAssignmentRecordDto(
            record.Id,
            record.CompanyId,
            record.ToolId,
            record.AssignedToTechnician,
            record.HandoverDateUtc,
            record.ExpectedReturnDateUtc,
            record.ActualReturnDateUtc,
            record.Status,
            record.HandoverCondition,
            record.ReturnCondition,
            record.SupervisedBy
        );

        return Result<ToolAssignmentRecordDto>.Success(dto);
    }
}
