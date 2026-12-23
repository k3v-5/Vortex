using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.WorkshopAndWarehouse.DTOs;
using Vortex.Application.Features.WorkshopAndWarehouse.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopAndWarehouseService : IWorkshopAndWarehouseService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateWorkshopWorkOrderPayload> _workOrderValidator;
    private readonly IValidator<CreatePartRequisitionPayload> _partRequisitionValidator;
    private readonly IValidator<CreateMechanicLaborActionPayload> _laborActionValidator;
    private readonly IValidator<CreateWarehouseStorageLocationPayload> _locationValidator;
    private readonly IValidator<CreateCatalogPartProductPayload> _partProductValidator;
    private readonly IValidator<CreateMaintenanceKitPayload> _kitValidator;

    public WorkshopAndWarehouseService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateWorkshopWorkOrderPayload> workOrderValidator,
        IValidator<CreatePartRequisitionPayload> partRequisitionValidator,
        IValidator<CreateMechanicLaborActionPayload> laborActionValidator,
        IValidator<CreateWarehouseStorageLocationPayload> locationValidator,
        IValidator<CreateCatalogPartProductPayload> partProductValidator,
        IValidator<CreateMaintenanceKitPayload> kitValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _workOrderValidator = workOrderValidator;
        _partRequisitionValidator = partRequisitionValidator;
        _laborActionValidator = laborActionValidator;
        _locationValidator = locationValidator;
        _partProductValidator = partProductValidator;
        _kitValidator = kitValidator;
    }

    public async Task<Result<WorkshopWorkOrderDto>> CreateWorkOrderAsync(CreateWorkshopWorkOrderPayload payload, int companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _workOrderValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<WorkshopWorkOrderDto>.Failure(errors);
        }

        var orderCount = await _dbContext.WorkshopWorkOrders
            .CountAsync(o => o.CompanyId == companyId, cancellationToken);
        var workOrderNumber = $"OT-{DateTime.UtcNow:yyyyMM}-{orderCount + 1:D4}";

        var workOrder = new WorkshopWorkOrder
        {
            CompanyId = companyId,
            WorkOrderNumber = workOrderNumber,
            UnitCode = payload.UnitCode.Trim().ToUpperInvariant(),
            TrailerCode = string.IsNullOrWhiteSpace(payload.TrailerCode) ? null : payload.TrailerCode.Trim().ToUpperInvariant(),
            WorkOrderType = payload.WorkOrderType,
            Priority = payload.Priority,
            Status = "Abierta",
            OdometerReading = payload.OdometerReading,
            EntryDateUtc = DateTime.UtcNow,
            EstimatedCompletionUtc = payload.EstimatedCompletionUtc,
            TotalLaborCost = 0m,
            TotalPartsCost = 0m,
            TotalCost = 0m,
            DiagnosticNotes = payload.DiagnosticNotes.Trim(),
            CreatedByMechanic = string.IsNullOrWhiteSpace(payload.CreatedByMechanic) ? "OperarioTaller" : payload.CreatedByMechanic.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = payload.CreatedByMechanic
        };

        _dbContext.WorkshopWorkOrders.Add(workOrder);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<WorkshopWorkOrderDto>.Success(MapToDto(workOrder));
    }

    public async Task<Result<WorkshopWorkOrderDto>> CompleteWorkOrderAsync(int workOrderId, string resolutionNotes, int companyId, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.WorkshopWorkOrders
            .FirstOrDefaultAsync(o => o.Id == workOrderId && o.CompanyId == companyId, cancellationToken);

        if (order == null)
            return Result<WorkshopWorkOrderDto>.Failure($"No se encontró la orden de mantenimiento con ID {workOrderId}.");

        if (order.Status == "Completada")
            return Result<WorkshopWorkOrderDto>.Failure("La orden de mantenimiento ya se encuentra completada.");

        var laborCost = await _dbContext.MechanicLaborActions
            .Where(m => m.WorkOrderId == workOrderId && m.CompanyId == companyId)
            .SumAsync(m => m.TotalLaborAmount, cancellationToken);

        var partsCost = await _dbContext.WorkOrderPartRequisitions
            .Where(p => p.WorkOrderId == workOrderId && p.CompanyId == companyId && p.Status == "Surtida")
            .SumAsync(p => p.TotalCost, cancellationToken);

        order.TotalLaborCost = laborCost;
        order.TotalPartsCost = partsCost;
        order.TotalCost = laborCost + partsCost;
        order.Status = "Completada";
        order.CompletedDateUtc = DateTime.UtcNow;
        order.ResolutionNotes = string.IsNullOrWhiteSpace(resolutionNotes) ? "Servicio completado conforme a especificaciones." : resolutionNotes.Trim();

        var rawSignature = $"{order.WorkOrderNumber}|{order.UnitCode}|{order.TotalCost}|{order.CompletedDateUtc:O}|TALLER_SUPERVISOR";
        order.SupervisorSignatureHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(rawSignature);
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<WorkshopWorkOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<IReadOnlyList<WorkshopWorkOrderDto>>> GetWorkOrdersAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var orders = await _dbContext.WorkshopWorkOrders
            .Where(o => o.CompanyId == companyId)
            .OrderByDescending(o => o.EntryDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WorkshopWorkOrderDto>>.Success(orders.Select(MapToDto).ToList());
    }

    public async Task<Result<WorkshopWorkOrderDto>> GetWorkOrderByIdAsync(int workOrderId, int companyId, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.WorkshopWorkOrders
            .FirstOrDefaultAsync(o => o.Id == workOrderId && o.CompanyId == companyId, cancellationToken);

        if (order == null)
            return Result<WorkshopWorkOrderDto>.Failure($"No se encontró la orden de mantenimiento con ID {workOrderId}.");

        return Result<WorkshopWorkOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<WorkshopAndWarehouseKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var activeOrders = await _dbContext.WorkshopWorkOrders
            .CountAsync(o => o.CompanyId == companyId && o.Status != "Completada" && o.Status != "Cancelada", cancellationToken);

        var totalCost = await _dbContext.WorkshopWorkOrders
            .Where(o => o.CompanyId == companyId && o.Status == "Completada")
            .SumAsync(o => o.TotalCost, cancellationToken);

        var lowStockCount = await _dbContext.CatalogPartProductItems
            .CountAsync(p => p.CompanyId == companyId && p.CurrentStock <= p.MinimumStock, cancellationToken);

        var totalLaborHours = await _dbContext.MechanicLaborActions
            .Where(a => a.CompanyId == companyId)
            .SumAsync(a => a.HoursSpent, cancellationToken);

        var kitsCount = await _dbContext.PreconfiguredMaintenanceKits
            .CountAsync(k => k.CompanyId == companyId && k.IsActive, cancellationToken);

        var kpi = new WorkshopAndWarehouseKpisDto(
            ActiveWorkOrdersCount: activeOrders,
            TotalMaintenanceCostMonth: totalCost,
            LowStockCriticalAlertsCount: lowStockCount,
            TotalMechanicLaborHoursMonth: totalLaborHours,
            AvailableKitsCount: kitsCount
        );

        return Result<WorkshopAndWarehouseKpisDto>.Success(kpi);
    }

    private static WorkshopWorkOrderDto MapToDto(WorkshopWorkOrder o) =>
        new(o.Id, o.CompanyId, o.WorkOrderNumber, o.UnitCode, o.TrailerCode, o.WorkOrderType, o.Priority, o.Status,
            o.OdometerReading, o.EntryDateUtc, o.EstimatedCompletionUtc, o.CompletedDateUtc, o.TotalLaborCost,
            o.TotalPartsCost, o.TotalCost, o.DiagnosticNotes, o.ResolutionNotes, o.CreatedByMechanic,
            o.SupervisorSignatureHash, o.IsDeleted, o.CreatedAtUtc);
}
