using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TripTrackingService : ITripTrackingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateTripTrackingMasterRequest> _createValidator;
    private readonly IValidator<RecordCheckpointArrivalRequest> _checkpointValidator;
    private readonly IValidator<ReportTrackingIncidentRequest> _incidentValidator;
    private readonly IValidator<ResolveTrackingIncidentRequest> _resolveIncidentValidator;
    private readonly IValidator<IngestGpsPingRequest> _pingValidator;
    private readonly IValidator<CloseTripTrackingRequest> _closeValidator;

    public TripTrackingService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateTripTrackingMasterRequest> createValidator,
        IValidator<RecordCheckpointArrivalRequest> checkpointValidator,
        IValidator<ReportTrackingIncidentRequest> incidentValidator,
        IValidator<ResolveTrackingIncidentRequest> resolveIncidentValidator,
        IValidator<IngestGpsPingRequest> pingValidator,
        IValidator<CloseTripTrackingRequest> closeValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _createValidator = createValidator;
        _checkpointValidator = checkpointValidator;
        _incidentValidator = incidentValidator;
        _resolveIncidentValidator = resolveIncidentValidator;
        _pingValidator = pingValidator;
        _closeValidator = closeValidator;
    }

    private int GetCurrentCompanyId() => _context.CurrentCompanyId == 0 ? 1 : _context.CurrentCompanyId;

    public async Task<Result<TripTrackingControlMasterDto>> CreateTrackingAsync(CreateTripTrackingMasterRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripTrackingControlMasterDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        int companyId = request.CompanyId > 0 ? request.CompanyId : GetCurrentCompanyId();

        string monthPrefix = $"TRK-{DateTime.UtcNow:yyyyMM}-";
        int count = await _context.TripTrackingControlMasters
            .IgnoreQueryFilters()
            .CountAsync(t => t.CompanyId == companyId && t.Folio.StartsWith(monthPrefix), cancellationToken);
        string folio = $"{monthPrefix}{(count + 1):D5}";

        var master = new TripTrackingControlMaster
        {
            CompanyId = companyId,
            Folio = folio,
            AssignmentOrderId = request.AssignmentOrderId,
            AssignmentOrderFolio = request.AssignmentOrderFolio,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            VehiclePlate = request.VehiclePlate,
            VehicleEconomicNumber = request.VehicleEconomicNumber,
            TrailerPlate = request.TrailerPlate,
            TrailerEconomicNumber = request.TrailerEconomicNumber,
            OriginCity = request.OriginCity,
            DestinationCity = request.DestinationCity,
            TotalDistanceKm = request.TotalDistanceKm,
            CoveredDistanceKm = 0m,
            RemainingDistanceKm = request.TotalDistanceKm,
            PlannedDepartureUtc = request.PlannedDepartureUtc,
            PlannedEtaUtc = request.PlannedEtaUtc,
            Status = TripTrackingStatus.Programado,
            FirstControllerName = request.FirstControllerName,
            Observations = request.Observations,
            SecurityRiskLevel = 1,
            LastFuelLevelPercentage = 100m,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = !string.IsNullOrWhiteSpace(request.FirstControllerName) ? request.FirstControllerName : "SYSTEM"
        };

        if (request.Checkpoints != null && request.Checkpoints.Any())
        {
            foreach (var cp in request.Checkpoints.OrderBy(c => c.SequenceOrder))
            {
                master.Checkpoints.Add(new TripTrackingRouteCheckpoint
                {
                    CompanyId = companyId,
                    SequenceOrder = cp.SequenceOrder,
                    Name = cp.Name,
                    City = cp.City,
                    State = cp.State,
                    DistanceKmFromOrigin = cp.DistanceKmFromOrigin,
                    Latitude = cp.Latitude,
                    Longitude = cp.Longitude,
                    PlannedArrivalUtc = cp.PlannedArrivalUtc,
                    PlannedDepartureUtc = cp.PlannedDepartureUtc,
                    Status = CheckpointStatus.Pendiente,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = master.CreatedBy
                });
            }
            master.CurrentCheckpointName = master.Checkpoints.First().Name;
        }

        _context.TripTrackingControlMasters.Add(master);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TripTrackingControlMasterDto>.Success(MapToMasterDto(master));
    }

    public async Task<Result<TripTrackingControlMasterDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var master = await _context.TripTrackingControlMasters
            .Include(m => m.Checkpoints)
            .Include(m => m.Incidents)
            .Include(m => m.GpsPositions)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (master == null)
            return Result<TripTrackingControlMasterDto>.Failure($"No se encontró la bitácora con ID {id}.");

        return Result<TripTrackingControlMasterDto>.Success(MapToMasterDto(master));
    }

    public async Task<Result<TripTrackingControlMasterDto>> GetByFolioAsync(string folio, CancellationToken cancellationToken = default)
    {
        var master = await _context.TripTrackingControlMasters
            .Include(m => m.Checkpoints)
            .Include(m => m.Incidents)
            .Include(m => m.GpsPositions)
            .FirstOrDefaultAsync(m => m.Folio == folio, cancellationToken);

        if (master == null)
            return Result<TripTrackingControlMasterDto>.Failure($"No se encontró la bitácora con folio {folio}.");

        return Result<TripTrackingControlMasterDto>.Success(MapToMasterDto(master));
    }

    public async Task<Result<TripTrackingControlMasterDto>> GetByAssignmentOrderFolioAsync(string assignmentOrderFolio, CancellationToken cancellationToken = default)
    {
        var master = await _context.TripTrackingControlMasters
            .Include(m => m.Checkpoints)
            .Include(m => m.Incidents)
            .Include(m => m.GpsPositions)
            .FirstOrDefaultAsync(m => m.AssignmentOrderFolio == assignmentOrderFolio, cancellationToken);

        if (master == null)
            return Result<TripTrackingControlMasterDto>.Failure($"No se encontró la bitácora para la orden {assignmentOrderFolio}.");

        return Result<TripTrackingControlMasterDto>.Success(MapToMasterDto(master));
    }

    public Task<PagedResult<TripTrackingControlMasterDto>> GetActiveTripsAsync(int pageNumber = 1, int pageSize = 20, TripTrackingStatus? status = null, CancellationToken cancellationToken = default) =>
        GetActiveTripsAsync(pageNumber, pageSize, new TripTrackingQueryFilter(Status: status), cancellationToken);

    public async Task<PagedResult<TripTrackingControlMasterDto>> GetActiveTripsAsync(int pageNumber, int pageSize, TripTrackingQueryFilter filter, CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 500);

        var query = _context.TripTrackingControlMasters
            .Include(m => m.Checkpoints)
            .Include(m => m.Incidents)
            .AsNoTracking();

        if (filter.Status.HasValue)
            query = query.Where(m => m.Status == filter.Status.Value);
        else
            query = query.Where(m => m.Status != TripTrackingStatus.Concluido && m.Status != TripTrackingStatus.Cancelado);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(m =>
                m.Folio.ToLower().Contains(term) ||
                m.AssignmentOrderFolio.ToLower().Contains(term) ||
                m.EmployeeFullName.ToLower().Contains(term) ||
                m.VehicleEconomicNumber.ToLower().Contains(term) ||
                m.OriginCity.ToLower().Contains(term) ||
                m.DestinationCity.ToLower().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(filter.AssignmentOrderFolio))
        {
            var folio = filter.AssignmentOrderFolio.Trim().ToLower();
            query = query.Where(m => m.AssignmentOrderFolio.ToLower().Contains(folio));
        }
        if (!string.IsNullOrWhiteSpace(filter.UnitEconomicNumber))
        {
            var unit = filter.UnitEconomicNumber.Trim().ToLower();
            query = query.Where(m => m.VehicleEconomicNumber.ToLower().Contains(unit));
        }
        if (!string.IsNullOrWhiteSpace(filter.DriverName))
        {
            var driver = filter.DriverName.Trim().ToLower();
            query = query.Where(m => m.EmployeeFullName.ToLower().Contains(driver));
        }
        if (!string.IsNullOrWhiteSpace(filter.OriginCity))
        {
            var origin = filter.OriginCity.Trim().ToLower();
            query = query.Where(m => m.OriginCity.ToLower().Contains(origin));
        }
        if (!string.IsNullOrWhiteSpace(filter.DestinationCity))
        {
            var dest = filter.DestinationCity.Trim().ToLower();
            query = query.Where(m => m.DestinationCity.ToLower().Contains(dest));
        }
        if (filter.DateFromUtc.HasValue)
            query = query.Where(m => m.PlannedDepartureUtc >= filter.DateFromUtc.Value);
        if (filter.DateToUtc.HasValue)
            query = query.Where(m => m.PlannedDepartureUtc <= filter.DateToUtc.Value);
        if (filter.HasPanicOrCritical)
            query = query.Where(m => m.PanicAlertActive || m.SecurityRiskLevel >= 3 || m.Status == TripTrackingStatus.AlertaCritica);
        if (filter.RouteDeviationOnly)
            query = query.Where(m => m.RouteDeviationDetected);

        int totalRecords = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(m => m.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(MapToMasterDto).ToList();
        return PagedResult<TripTrackingControlMasterDto>.Create(dtos, totalRecords, pageNumber, pageSize);
    }

    public async Task<Result<TripTrackingControlMasterDto>> CloseTripTrackingAsync(CloseTripTrackingRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _closeValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripTrackingControlMasterDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var master = await _context.TripTrackingControlMasters
            .Include(m => m.Checkpoints)
            .Include(m => m.Incidents)
            .Include(m => m.GpsPositions)
            .FirstOrDefaultAsync(m => m.Id == request.MasterTrackingId, cancellationToken);

        if (master == null)
            return Result<TripTrackingControlMasterDto>.Failure($"No se encontró la bitácora con ID {request.MasterTrackingId}.");

        var policy = _policyProvider.GetPolicy<ITripTrackingPolicy>(master.CompanyId);

        bool hasUnresolvedCritical = master.Incidents.Any(i => !i.IsResolved && (i.Severity == TrackingIncidentSeverity.Critica || i.Severity == TrackingIncidentSeverity.Alta));
        bool isDualAuthorized = !string.IsNullOrWhiteSpace(request.FirstControllerSignature) && !string.IsNullOrWhiteSpace(request.SecondSupervisorSignature);

        var closureCheck = policy.ValidateTripClosure(master.PanicAlertActive, hasUnresolvedCritical, isDualAuthorized);
        if (!closureCheck.IsAllowed)
        {
            return Result<TripTrackingControlMasterDto>.Failure(closureCheck.ErrorMessage ?? "No cumple con los requisitos normativos de cierre de viaje.");
        }

        master.Status = TripTrackingStatus.Concluido;
        master.ActualArrivalUtc = request.ActualArrivalUtc;
        master.FirstControllerName = request.FirstControllerSignature;
        master.SecondSupervisorName = request.SecondSupervisorSignature ?? string.Empty;
        master.RemainingDistanceKm = 0m;
        master.CoveredDistanceKm = master.TotalDistanceKm;

        if (!string.IsNullOrWhiteSpace(request.ClosureNotes))
        {
            master.Observations = string.IsNullOrWhiteSpace(master.Observations)
                ? $"Cierre: {request.ClosureNotes}"
                : $"{master.Observations} | Cierre: {request.ClosureNotes}";
        }

        string rawSignatureData = $"{master.Folio}|{master.AssignmentOrderFolio}|{master.ActualArrivalUtc:O}|{master.FirstControllerName}|{master.SecondSupervisorName}|{master.CompanyId}";
        master.DigitalSealSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(rawSignatureData);

        master.UpdatedAtUtc = DateTime.UtcNow;
        master.UpdatedBy = request.FirstControllerSignature;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<TripTrackingControlMasterDto>.Success(MapToMasterDto(master));
    }

    public async Task<Result<TripTrackingDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var masters = await _context.TripTrackingControlMasters
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        int totalActive = masters.Count(m => m.Status == TripTrackingStatus.EnTransito || m.Status == TripTrackingStatus.EnPausaPernocta || m.Status == TripTrackingStatus.AlertaCritica);
        int inTransit = masters.Count(m => m.Status == TripTrackingStatus.EnTransito);
        int delayed = masters.Count(m => m.DelayMinutes > 0 && m.Status != TripTrackingStatus.Concluido && m.Status != TripTrackingStatus.Cancelado);
        int highRiskOrPanic = masters.Count(m => m.PanicAlertActive || m.SecurityRiskLevel >= 3 || m.Status == TripTrackingStatus.AlertaCritica);
        int routeDeviation = masters.Count(m => m.RouteDeviationDetected);
        int completedToday = masters.Count(m => m.Status == TripTrackingStatus.Concluido && m.ActualArrivalUtc.HasValue && m.ActualArrivalUtc.Value.Date == DateTime.UtcNow.Date);

        decimal avgSpeed = masters.Any(m => m.LastSpeedKph > 0)
            ? masters.Where(m => m.LastSpeedKph > 0).Average(m => m.LastSpeedKph)
            : 0m;

        int totalEvaluated = masters.Count(m => m.Status == TripTrackingStatus.Concluido || m.Status == TripTrackingStatus.EnTransito);
        int onTime = masters.Count(m => m.DelayMinutes <= 0 && (m.Status == TripTrackingStatus.Concluido || m.Status == TripTrackingStatus.EnTransito));
        decimal onTimePercentage = totalEvaluated > 0 ? Math.Round((decimal)onTime / totalEvaluated * 100m, 2) : 100m;

        var summary = new TripTrackingDashboardSummaryDto(
            totalActive,
            inTransit,
            delayed,
            highRiskOrPanic,
            routeDeviation,
            completedToday,
            Math.Round(avgSpeed, 1),
            onTimePercentage
        );

        return Result<TripTrackingDashboardSummaryDto>.Success(summary);
    }
}
