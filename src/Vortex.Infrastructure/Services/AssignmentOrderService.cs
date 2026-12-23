using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService : IAssignmentOrderService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<AssignmentOrderService> _logger;

    public AssignmentOrderService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<AssignmentOrderService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<AssignmentOrderDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<AssignmentOrderDetailsDto>.Failure("El identificador debe ser mayor a cero.", "INVALID_ID");

        var order = await _context.AssignmentOrders
            .Include(o => o.Resources)
            .Include(o => o.Schedule)
            .Include(o => o.Tracking)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return Result<AssignmentOrderDetailsDto>.Failure($"No se encontró la Orden de Asignación con ID {id}.", "NOT_FOUND");

        string? unitEconomic = null;
        if (order.Resources?.UnitId > 0)
        {
            unitEconomic = await _context.Units
                .Where(u => u.Id == order.Resources.UnitId)
                .Select(u => u.EconomicNumber)
                .FirstOrDefaultAsync(cancellationToken);
        }

        string? driverName = null;
        if (order.Resources?.PrimaryDriverId > 0)
        {
            driverName = await _context.Employees
                .Where(e => e.Id == order.Resources.PrimaryDriverId)
                .Select(e => e.FullName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var dto = new AssignmentOrderDetailsDto
        {
            Id = order.Id,
            CompanyId = order.CompanyId,
            Serie = order.Serie,
            Folio = order.Folio,
            Status = order.Status,
            TripType = order.TripType,
            Origin = order.Origin,
            Destination = order.Destination,

            UnitId = order.Resources?.UnitId,
            UnitEconomicNumber = unitEconomic,
            DriverId = order.Resources?.PrimaryDriverId,
            DriverFullName = driverName,
            Trailer1Number = order.Resources?.Trailer1Number,
            Trailer2Number = order.Resources?.Trailer2Number,

            ScheduledDepartureUtc = order.Schedule?.ScheduledDeparture,
            ScheduledArrivalUtc = order.Schedule?.ScheduledArrival,
            ActualDepartureUtc = order.Schedule?.ActualDeparture,
            ActualArrivalUtc = order.Schedule?.ActualArrival,

            CartaPorteFolio = order.Tracking?.CartaPorteFolio,
            CartaPorteStatus = order.Tracking?.CartaPorteStatus,
            EvidencesStatus = order.Tracking?.EvidencesStatus,

            CreatedAtUtc = order.CreatedAtUtc,
            CreatedBy = order.CreatedBy,
            UpdatedAtUtc = order.UpdatedAtUtc,
            UpdatedBy = order.UpdatedBy
        };

        return Result<AssignmentOrderDetailsDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<AssignmentOrderSummaryDto>>> ListAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AssignmentOrderSummaryDto>>.Failure("El identificador de empresa debe ser mayor a cero.", "INVALID_COMPANY_ID");

        var query = _context.AssignmentOrders
            .Include(o => o.Resources)
            .Include(o => o.Schedule)
            .Where(o => o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.Status == status);
        }

        var orders = await query
            .OrderByDescending(o => o.Id)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var unitIds = orders.Where(o => o.Resources != null).Select(o => o.Resources!.UnitId).Distinct().ToList();
        var driverIds = orders.Where(o => o.Resources != null).Select(o => o.Resources!.PrimaryDriverId).Distinct().ToList();

        var unitDict = await _context.Units
            .Where(u => unitIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.EconomicNumber, cancellationToken);

        var driverDict = await _context.Employees
            .Where(e => driverIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id, e => e.FullName, cancellationToken);

        var dtoList = orders.Select(o => new AssignmentOrderSummaryDto
        {
            Id = o.Id,
            CompanyId = o.CompanyId,
            Serie = o.Serie,
            Folio = o.Folio,
            Status = o.Status,
            TripType = o.TripType,
            Origin = o.Origin,
            Destination = o.Destination,
            UnitId = o.Resources?.UnitId,
            UnitEconomicNumber = o.Resources != null && unitDict.TryGetValue(o.Resources.UnitId, out var eco) ? eco : null,
            DriverId = o.Resources?.PrimaryDriverId,
            DriverFullName = o.Resources != null && driverDict.TryGetValue(o.Resources.PrimaryDriverId, out var driver) ? driver : null,
            ScheduledDepartureUtc = o.Schedule?.ScheduledDeparture,
            ScheduledArrivalUtc = o.Schedule?.ScheduledArrival
        }).ToList();

        return Result<IReadOnlyList<AssignmentOrderSummaryDto>>.Success(dtoList);
    }

    public async Task<Result<int>> CreateAsync(CreateAssignmentOrderRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var exists = await _context.AssignmentOrders
            .AnyAsync(o => o.CompanyId == request.CompanyId && o.Folio == request.Folio, cancellationToken);

        if (exists)
            return Result<int>.Failure($"Ya existe una Orden de Asignación con el Folio '{request.Folio}' para la empresa {request.CompanyId}.", "DUPLICATE_FOLIO");

        var order = new AssignmentOrder(request.CompanyId, request.Serie, request.Folio, request.TripType, request.Origin, request.Destination)
        {
            CreatedBy = string.IsNullOrWhiteSpace(currentUser) ? "SYSTEM" : currentUser
        };

        if (request.UnitId.HasValue && request.DriverId.HasValue)
        {
            order.AssignResources(request.UnitId.Value, request.DriverId.Value, request.Trailer1Number, request.Trailer2Number);
        }

        if (request.ScheduledDepartureUtc.HasValue || request.ScheduledArrivalUtc.HasValue)
        {
            var departure = request.ScheduledDepartureUtc ?? DateTime.UtcNow;
            var arrival = request.ScheduledArrivalUtc ?? departure.AddDays(1);
            order.SetSchedule(departure, arrival);
        }

        if (!string.IsNullOrWhiteSpace(request.CartaPorteFolio))
        {
            order.SetTracking(request.CartaPorteFolio, "GENERADO", "PENDIENTE");
        }

        _context.AssignmentOrders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Orden de Asignación {Folio} (ID: {Id}) creada exitosamente por {User}.", order.Folio, order.Id, currentUser);
        return Result<int>.Success(order.Id);
    }

    public async Task<Result<bool>> UpdateStatusAsync(int id, UpdateAssignmentOrderStatusRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var order = await _context.AssignmentOrders.FindAsync([id], cancellationToken);
        if (order is null)
            return Result<bool>.Failure($"No se encontró la Orden de Asignación con ID {id}.", "NOT_FOUND");

        order.UpdateStatus(request.NewStatus, string.IsNullOrWhiteSpace(currentUser) ? "SYSTEM" : currentUser);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Estatus de la Orden de Asignación {Id} actualizado a '{Status}' por {User}.", id, request.NewStatus, currentUser);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DispatchAsync(int id, string currentUser, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("El identificador debe ser mayor a cero.", "INVALID_ID");

        var order = await _context.AssignmentOrders
            .Include(o => o.Resources)
            .Include(o => o.Schedule)
            .Include(o => o.Tracking)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return Result<bool>.Failure($"No se encontró la Orden de Asignación con ID {id}.", "NOT_FOUND");

        var policy = _policyProvider.GetPolicy<ITripValidationPolicy>(order.CompanyId);
        var validationResult = policy.ValidateTripDispatch(order);

        if (!validationResult.IsSuccess)
        {
            _logger.LogWarning("Validación de despacho rechazada para orden {Id} (Empresa: {CompanyId}): {Error} [{Code}]",
                id, order.CompanyId, validationResult.Error, validationResult.ErrorCode);
            return Result<bool>.Failure(validationResult.Error, validationResult.ErrorCode);
        }

        order.UpdateStatus("EN_RUTA", string.IsNullOrWhiteSpace(currentUser) ? "SYSTEM" : currentUser);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Orden de Asignación {Id} despachada a 'EN_RUTA' por {User} bajo política de Empresa {CompanyId}.",
            id, currentUser, order.CompanyId);

        return Result<bool>.Success(true);
    }
}
