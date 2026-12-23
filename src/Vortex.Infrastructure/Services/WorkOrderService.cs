using Vortex.Application.Features.Workshop.DTOs;
using Vortex.Application.Features.Workshop.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class WorkOrderService : IWorkOrderService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<WorkOrderService> _logger;

    public WorkOrderService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<WorkOrderService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<WorkOrderDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<WorkOrderDetailsDto>.Failure("El identificador debe ser mayor a cero.", "INVALID_ID");

        var order = await _context.WorkOrders
            .Include(o => o.Costs)
            .Include(o => o.Schedule)
            .Include(o => o.Tasks)
            .Include(o => o.Parts)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return Result<WorkOrderDetailsDto>.Failure($"No se encontró la Orden de Taller con ID {id}.", "NOT_FOUND");

        var dto = new WorkOrderDetailsDto
        {
            Id = order.Id,
            CompanyId = order.CompanyId,
            Folio = order.Folio,
            OrderType = order.OrderType,
            Status = order.Status,
            UnitId = order.UnitId,
            UnitEconomicNumber = order.UnitEconomicNumber,
            WorkshopId = order.WorkshopId,
            WorkshopName = order.WorkshopName,
            Mileage = order.Mileage,
            FailureReported = order.FailureReported,
            Comments = order.Comments,
            LaborCost = order.Costs.LaborCost,
            PartsCost = order.Costs.PartsCost,
            EstimatedCost = order.Costs.EstimatedCost,
            TotalCost = order.Costs.TotalCost,
            RequiresApproval = order.Costs.RequiresApproval,
            IsApproved = order.Costs.IsApproved,
            ApprovedBy = order.Costs.ApprovedBy,
            ApprovedAtUtc = order.Costs.ApprovedAtUtc,
            ScheduledDate = order.Schedule.ScheduledDate,
            PromisedDate = order.Schedule.PromisedDate,
            ClosedDate = order.Schedule.ClosedDate,
            Tasks = order.Tasks.Select(t => new WorkOrderTaskDto
            {
                Id = t.Id,
                TaskId = t.TaskId,
                TaskName = t.TaskName,
                MechanicId = t.MechanicId,
                MechanicName = t.MechanicName,
                EstimatedHours = t.EstimatedHours,
                ActualHours = t.ActualHours,
                Status = t.Status
            }).ToList(),
            Parts = order.Parts.Select(p => new WorkOrderPartDto
            {
                Id = p.Id,
                PartCode = p.PartCode,
                Description = p.Description,
                Quantity = p.Quantity,
                UnitPrice = p.UnitPrice,
                TotalCost = p.TotalCost
            }).ToList(),
            CreatedAtUtc = order.CreatedAtUtc,
            CreatedBy = order.CreatedBy,
            UpdatedAtUtc = order.UpdatedAtUtc,
            UpdatedBy = order.UpdatedBy
        };

        return Result<WorkOrderDetailsDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<WorkOrderSummaryDto>>> ListAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkOrderSummaryDto>>.Failure("El identificador de empresa debe ser mayor a cero.", "INVALID_COMPANY_ID");

        var query = _context.WorkOrders
            .Include(o => o.Costs)
            .Include(o => o.Schedule)
            .Where(o => o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(o => o.Status == status);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var dtoList = orders.Select(o => new WorkOrderSummaryDto
        {
            Id = o.Id,
            CompanyId = o.CompanyId,
            Folio = o.Folio,
            OrderType = o.OrderType,
            Status = o.Status,
            UnitId = o.UnitId,
            UnitEconomicNumber = o.UnitEconomicNumber,
            WorkshopId = o.WorkshopId,
            WorkshopName = o.WorkshopName,
            Mileage = o.Mileage,
            TotalCost = o.Costs.TotalCost,
            RequiresApproval = o.Costs.RequiresApproval,
            IsApproved = o.Costs.IsApproved,
            ScheduledDate = o.Schedule.ScheduledDate,
            PromisedDate = o.Schedule.PromisedDate
        }).ToList();

        return Result<IReadOnlyList<WorkOrderSummaryDto>>.Success(dtoList);
    }

    public async Task<Result<int>> CreateAsync(CreateWorkOrderRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var exists = await _context.WorkOrders
            .AnyAsync(o => o.CompanyId == request.CompanyId && o.Folio == request.Folio, cancellationToken);

        if (exists)
            return Result<int>.Failure($"Ya existe una Orden de Servicio con el folio '{request.Folio}' para la empresa {request.CompanyId}.", "DUPLICATE_FOLIO");

        if (request.UnitId > 0)
        {
            var lastWorkOrderMileage = await _context.WorkOrders
                .AsNoTracking()
                .Where(o => o.CompanyId == request.CompanyId && o.UnitId == request.UnitId && !o.IsDeleted)
                .Select(o => (int?)o.Mileage)
                .MaxAsync(cancellationToken) ?? 0;

            var lastTelemetryOdometer = await _context.UnitTelemetries
                .AsNoTracking()
                .Where(t => t.UnitId == request.UnitId)
                .Select(t => (decimal?)t.CurrentOdometerKm)
                .MaxAsync(cancellationToken) ?? 0m;

            var maxRecordedMileage = Math.Max(lastWorkOrderMileage, (int)Math.Floor(lastTelemetryOdometer));
            if (maxRecordedMileage > 0 && request.Mileage < maxRecordedMileage)
            {
                return Result<int>.Failure(
                    $"El odómetro ingresado ({request.Mileage:N0} km) es menor al último kilometraje registrado ({maxRecordedMileage:N0} km).",
                    "WO_ODOMETER_CHECK");
            }
        }

        var order = new WorkOrder(
            request.CompanyId,
            request.Folio,
            request.OrderType,
            request.UnitId,
            request.UnitEconomicNumber,
            request.WorkshopId,
            request.WorkshopName,
            request.Mileage,
            request.FailureReported,
            request.Comments,
            currentUser);

        if (request.ScheduledDate.HasValue)
        {
            order.SetSchedule(request.ScheduledDate.Value, request.PromisedDate);
        }

        _context.WorkOrders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Orden de Taller creada exitosamente con Folio {Folio} (ID: {Id}) para Empresa {CompanyId} por {User}.",
            order.Folio, order.Id, order.CompanyId, currentUser);

        return Result<int>.Success(order.Id);
    }

    public async Task<Result<bool>> UpdateStatusAsync(int id, UpdateWorkOrderStatusRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("El identificador debe ser mayor a cero.", "INVALID_ID");

        var order = await _context.WorkOrders.FindAsync([id], cancellationToken);
        if (order is null)
            return Result<bool>.Failure($"No se encontró la Orden de Taller con ID {id}.", "NOT_FOUND");

        order.UpdateStatus(request.NewStatus, string.IsNullOrWhiteSpace(currentUser) ? "SYSTEM" : currentUser);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Estatus de la Orden de Taller {Id} actualizado a '{Status}' por {User}.", id, request.NewStatus, currentUser);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> CreateTaskAsync(int id, AddWorkOrderTaskRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("El identificador debe ser mayor a cero.", "INVALID_ID");

        var order = await _context.WorkOrders
            .Include(o => o.Costs)
            .Include(o => o.Tasks)
            .Include(o => o.Parts)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return Result<bool>.Failure($"No se encontró la Orden de Taller con ID {id}.", "NOT_FOUND");

        order.AddTask(request.TaskId, request.TaskName, request.MechanicId, request.MechanicName, request.EstimatedHours);

        var policy = _policyProvider.GetPolicy<IWorkshopApprovalPolicy>(order.CompanyId);
        order.Costs.SetRequiresApproval(policy.RequiresSpecialApproval(order));

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> CreatePartAsync(int id, AddWorkOrderPartRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("El identificador debe ser mayor a cero.", "INVALID_ID");

        var order = await _context.WorkOrders
            .Include(o => o.Costs)
            .Include(o => o.Tasks)
            .Include(o => o.Parts)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return Result<bool>.Failure($"No se encontró la Orden de Taller con ID {id}.", "NOT_FOUND");

        order.AddPart(request.PartCode, request.Description, request.Quantity, request.UnitPrice);

        var policy = _policyProvider.GetPolicy<IWorkshopApprovalPolicy>(order.CompanyId);
        order.Costs.SetRequiresApproval(policy.RequiresSpecialApproval(order));

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> AuthorizeAsync(int id, string approverUser, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("El identificador debe ser mayor a cero.", "INVALID_ID");

        var order = await _context.WorkOrders
            .Include(o => o.Costs)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return Result<bool>.Failure($"No se encontró la Orden de Taller con ID {id}.", "NOT_FOUND");

        order.Authorize(approverUser);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Orden de Taller {Id} autorizada exitosamente por {Approver}.", id, approverUser);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> StartExecutionAsync(int id, string currentUser, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("El identificador debe ser mayor a cero.", "INVALID_ID");

        var order = await _context.WorkOrders
            .Include(o => o.Costs)
            .Include(o => o.Schedule)
            .Include(o => o.Tasks)
            .Include(o => o.Parts)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return Result<bool>.Failure($"No se encontró la Orden de Taller con ID {id}.", "NOT_FOUND");

        var policy = _policyProvider.GetPolicy<IWorkshopApprovalPolicy>(order.CompanyId);
        var validation = policy.ValidateWorkOrderExecution(order);

        if (!validation.IsSuccess)
        {
            _logger.LogWarning("Validación de inicio de taller rechazada para Orden {Id} (Empresa: {CompanyId}): {Error} [{Code}]",
                id, order.CompanyId, validation.Error, validation.ErrorCode);
            return Result<bool>.Failure(validation.Error, validation.ErrorCode);
        }

        order.UpdateStatus("EN_PROCESO", string.IsNullOrWhiteSpace(currentUser) ? "SYSTEM" : currentUser);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
