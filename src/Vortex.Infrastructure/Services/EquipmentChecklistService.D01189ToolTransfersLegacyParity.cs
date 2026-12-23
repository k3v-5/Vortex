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

public partial class EquipmentChecklistService
{
    public async Task<Result<IReadOnlyList<WarehouseAvailableToolLegacyDto>>> QueryWarehouseAvailableToolsLegacyAsync(
        int companyId,
        string? warehouseLocation = null,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WarehouseAvailableToolLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.WorkshopToolItems
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.Status == "AVAILABLE");

        if (!string.IsNullOrWhiteSpace(warehouseLocation))
        {
            var loc = warehouseLocation.Trim().ToUpperInvariant();
            query = query.Where(t => t.CurrentLocationOrBay.ToUpper().Contains(loc));
        }
        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToUpperInvariant();
            query = query.Where(t => t.ToolCode.ToUpper().Contains(f)
                                     || t.Name.ToUpper().Contains(f)
                                     || t.SerialNumber.ToUpper().Contains(f));
        }

        var items = await query
            .OrderBy(t => t.ToolCode)
            .Select(t => new WarehouseAvailableToolLegacyDto(
                t.Id, t.ToolCode, t.Name, t.SerialNumber, t.ToolType, t.Status, t.CurrentLocationOrBay))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WarehouseAvailableToolLegacyDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<WorkerAssignedToolLegacyDto>>> ListWorkerAssignedToolsLegacyAsync(
        int companyId,
        string workerName,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(workerName))
            return Result<IReadOnlyList<WorkerAssignedToolLegacyDto>>.Failure("CompanyId y WorkerName son obligatorios.", "VALIDATION_ERROR");

        var worker = workerName.Trim().ToUpperInvariant();
        var assignments = await _dbContext.ToolAssignmentRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == "ACTIVE"
                        && a.AssignedToTechnician.ToUpper().Contains(worker))
            .OrderByDescending(a => a.HandoverDateUtc)
            .ToListAsync(cancellationToken);

        var toolIds = assignments.Select(a => a.ToolId).Distinct().ToList();
        var toolsMap = await _dbContext.WorkshopToolItems
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && toolIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, t => (t.ToolCode, t.Name), cancellationToken);

        var rows = assignments.Select(a =>
        {
            toolsMap.TryGetValue(a.ToolId, out var info);
            return new WorkerAssignedToolLegacyDto(
                a.Id, a.ToolId, info.ToolCode ?? string.Empty, info.Name ?? string.Empty,
                a.AssignedToTechnician, a.HandoverDateUtc, a.ExpectedReturnDateUtc, a.Status, a.HandoverCondition);
        }).ToList();

        return Result<IReadOnlyList<WorkerAssignedToolLegacyDto>>.Success(rows);
    }

    public async Task<Result<BatchToolTransferResultLegacyDto>> ExecuteBatchToolTransferLegacyAsync(
        int companyId,
        BatchToolTransferLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BatchToolTransferResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.WorkerName))
            return Result<BatchToolTransferResultLegacyDto>.Failure("Debe seleccionar un trabajador.", "MISSING_WORKER");
        if (request.Items is null || request.Items.Count == 0)
            return Result<BatchToolTransferResultLegacyDto>.Failure("Debe seleccionar al menos un registro.", "EMPTY_SELECTION");

        var toolIds = request.Items.Select(i => i.ToolId).Distinct().ToList();
        var tools = await _dbContext.WorkshopToolItems
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && toolIds.Contains(t.Id))
            .ToListAsync(cancellationToken);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var worker = request.WorkerName.Trim();
        var refSuffix = request.AssignToBitacora
            ? $" | Bitácora:{request.Bitacora} OA:{request.DispatchOrderId} Unidad:{request.UnitId}"
            : string.Empty;

        var created = new List<(ToolAssignmentRecord Record, WorkshopToolItem Tool)>();
        foreach (var line in request.Items)
        {
            var tool = tools.FirstOrDefault(t => t.Id == line.ToolId);
            if (tool is null || tool.Status != "AVAILABLE")
                return Result<BatchToolTransferResultLegacyDto>.Failure(
                    $"Herramienta #{line.ToolId} no disponible para traspaso.",
                    "TOOL_UNAVAILABLE");

            var now = DateTime.UtcNow;
            var record = new ToolAssignmentRecord
            {
                CompanyId = companyId,
                ToolId = tool.Id,
                AssignedToTechnician = worker,
                HandoverDateUtc = now,
                ExpectedReturnDateUtc = now.AddDays(30),
                Status = "ACTIVE",
                HandoverCondition = $"{(string.IsNullOrWhiteSpace(line.Notes) ? "Traspaso almacén" : line.Notes.Trim())}{refSuffix}",
                SupervisedBy = actor,
                CreatedBy = actor
            };
            tool.Status = "ASSIGNED";
            tool.UpdatedAtUtc = now;
            tool.UpdatedBy = actor;
            _dbContext.ToolAssignmentRecords.Add(record);
            created.Add((record, tool));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dtos = created.Select(x => new WorkerAssignedToolLegacyDto(
            x.Record.Id, x.Tool.Id, x.Tool.ToolCode, x.Tool.Name, x.Record.AssignedToTechnician,
            x.Record.HandoverDateUtc, x.Record.ExpectedReturnDateUtc, x.Record.Status, x.Record.HandoverCondition)).ToList();

        return Result<BatchToolTransferResultLegacyDto>.Success(new BatchToolTransferResultLegacyDto(
            dtos.Count, dtos, $"Se traspasaron {dtos.Count} herramienta(s) a {worker}."));
    }
}
