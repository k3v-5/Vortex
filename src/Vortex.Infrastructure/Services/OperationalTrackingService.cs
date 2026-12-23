using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.OperationalTracking.Dtos;
using Vortex.Application.Features.OperationalTracking.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class OperationalTrackingService : IOperationalTrackingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<OperationalTrackingService> _logger;
    private readonly IValidator<CreateTripLogRequest> _createValidator;
    private readonly IValidator<AddTripCheckpointRequest> _checkpointValidator;
    private readonly IValidator<AddTripObservationRequest> _observationValidator;
    private readonly IValidator<RecordRouteDeviationRequest> _deviationValidator;
    private readonly IValidator<TruncateRouteRequest> _truncateValidator;
    private readonly IValidator<FinishRouteRequest> _finishValidator;

    public OperationalTrackingService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<OperationalTrackingService> logger,
        IValidator<CreateTripLogRequest> createValidator,
        IValidator<AddTripCheckpointRequest> checkpointValidator,
        IValidator<AddTripObservationRequest> observationValidator,
        IValidator<RecordRouteDeviationRequest> deviationValidator,
        IValidator<TruncateRouteRequest> truncateValidator,
        IValidator<FinishRouteRequest> finishValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _logger = logger;
        _createValidator = createValidator;
        _checkpointValidator = checkpointValidator;
        _observationValidator = observationValidator;
        _deviationValidator = deviationValidator;
        _truncateValidator = truncateValidator;
        _finishValidator = finishValidator;
    }

    public async Task<Result<List<TripLogDto>>> GetActiveTripLogsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var logs = await _context.TripLogs
                .AsNoTracking()
                .Where(t => t.CompanyId == companyId && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAtUtc)
                .Select(t => new TripLogDto(
                    t.Id,
                    t.CompanyId,
                    t.AssignmentOrderId,
                    t.AssignmentOrderFolio,
                    t.TractorUnitId,
                    t.TractorEconomicNumber,
                    t.TrailerUnitId,
                    t.TrailerEconomicNumber,
                    t.DriverEmployeeId,
                    t.DriverFullName,
                    t.Origin,
                    t.Destination,
                    t.RouteName,
                    t.RouteDistanceKm,
                    t.ScheduledDepartureUtc,
                    t.ActualDepartureUtc,
                    t.ScheduledArrivalUtc,
                    t.ActualArrivalUtc,
                    t.CurrentStatus.ToString(),
                    t.CurrentLocationName,
                    t.LastLatitude,
                    t.LastLongitude,
                    t.InitialOdometer,
                    t.CurrentOdometer,
                    t.FinalOdometer,
                    t.IsRefrigerated,
                    t.TargetTemperatureCelsius,
                    t.CurrentTemperatureCelsius,
                    t.ThermoFuelLevelPercent,
                    t.ThermoStatusAlarmCode,
                    t.IsLoadingCompleted,
                    t.IsUnloadingCompleted,
                    t.IsRouteFinished,
                    t.RouteFinishedAtUtc,
                    t.RouteFinishedBy,
                    t.IsTruncated,
                    t.TruncatedReason,
                    t.Checkpoints.Count,
                    t.Observations.Count,
                    t.RouteDeviations.Count,
                    t.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<List<TripLogDto>>.Success(logs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener bitácoras de viaje activas para empresa {CompanyId}", companyId);
            return Result<List<TripLogDto>>.Failure($"Error al consultar bitácoras: {ex.Message}");
        }
    }

    public async Task<Result<TripLogDetailDto>> GetTripLogDetailAsync(int tripLogId, CancellationToken cancellationToken = default)
    {
        try
        {
            var trip = await _context.TripLogs
                .AsNoTracking()
                .Include(t => t.Checkpoints)
                .Include(t => t.Observations)
                .Include(t => t.RouteDeviations)
                .Include(t => t.TemperatureReadings)
                .FirstOrDefaultAsync(t => t.Id == tripLogId && !t.IsDeleted, cancellationToken);

            if (trip == null)
            {
                return Result<TripLogDetailDto>.Failure("No se encontró la bitácora de viaje solicitada.");
            }

            var header = new TripLogDto(
                trip.Id,
                trip.CompanyId,
                trip.AssignmentOrderId,
                trip.AssignmentOrderFolio,
                trip.TractorUnitId,
                trip.TractorEconomicNumber,
                trip.TrailerUnitId,
                trip.TrailerEconomicNumber,
                trip.DriverEmployeeId,
                trip.DriverFullName,
                trip.Origin,
                trip.Destination,
                trip.RouteName,
                trip.RouteDistanceKm,
                trip.ScheduledDepartureUtc,
                trip.ActualDepartureUtc,
                trip.ScheduledArrivalUtc,
                trip.ActualArrivalUtc,
                trip.CurrentStatus.ToString(),
                trip.CurrentLocationName,
                trip.LastLatitude,
                trip.LastLongitude,
                trip.InitialOdometer,
                trip.CurrentOdometer,
                trip.FinalOdometer,
                trip.IsRefrigerated,
                trip.TargetTemperatureCelsius,
                trip.CurrentTemperatureCelsius,
                trip.ThermoFuelLevelPercent,
                trip.ThermoStatusAlarmCode,
                trip.IsLoadingCompleted,
                trip.IsUnloadingCompleted,
                trip.IsRouteFinished,
                trip.RouteFinishedAtUtc,
                trip.RouteFinishedBy,
                trip.IsTruncated,
                trip.TruncatedReason,
                trip.Checkpoints.Count,
                trip.Observations.Count,
                trip.RouteDeviations.Count,
                trip.CreatedAtUtc
            );

            var checkpoints = trip.Checkpoints
                .OrderBy(c => c.EventTimestampUtc)
                .Select(c => new TripLogCheckpointDto(
                    c.Id,
                    c.TripLogId,
                    c.EventType.ToString(),
                    c.EventDescription,
                    c.LocationName,
                    c.Latitude,
                    c.Longitude,
                    c.Odometer,
                    c.EventTimestampUtc,
                    c.TemperatureCelsius,
                    c.ThermoFuelLevelPercent,
                    c.ThermoAlarmCode,
                    c.StatusIndicator,
                    c.Notes,
                    c.ReportedBy
                ))
                .ToList();

            var observations = trip.Observations
                .OrderByDescending(o => o.RecordedAtUtc)
                .Select(o => new TripLogObservationDto(
                    o.Id,
                    o.TripLogId,
                    o.Category,
                    o.Severity.ToString(),
                    o.Title,
                    o.Comments,
                    o.RecordedAtUtc,
                    o.RecordedBy,
                    o.IsResolved,
                    o.ResolvedAtUtc,
                    o.ResolutionNotes
                ))
                .ToList();

            var deviations = trip.RouteDeviations
                .OrderByDescending(d => d.DeviatedAtUtc)
                .Select(d => new TripRouteDeviationDto(
                    d.Id,
                    d.TripLogId,
                    d.OriginalRouteName,
                    d.DeviatedRouteName,
                    d.Reason,
                    d.AdditionalDistanceKm,
                    d.AdditionalTollCost,
                    d.AuthorizedBy,
                    d.DeviatedAtUtc
                ))
                .ToList();

            var temperatures = trip.TemperatureReadings
                .OrderBy(tr => tr.RecordedAtUtc)
                .Select(tr => new TripTemperatureReadingDto(
                    tr.Id,
                    tr.TripLogId,
                    tr.SensorChannel,
                    tr.TemperatureCelsius,
                    tr.HumidityPercent,
                    tr.SetpointCelsius,
                    tr.IsWithinTolerance,
                    tr.RecordedAtUtc
                ))
                .ToList();

            var detail = new TripLogDetailDto(header, checkpoints, observations, deviations, temperatures);
            return Result<TripLogDetailDto>.Success(detail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalle de bitácora {TripLogId}", tripLogId);
            return Result<TripLogDetailDto>.Failure($"Error al obtener detalle: {ex.Message}");
        }
    }

    public async Task<Result<OperationalTrackingSummaryDto>> GetTrackingSummaryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var trips = await _context.TripLogs
                .AsNoTracking()
                .Where(t => t.CompanyId == companyId && !t.IsDeleted)
                .ToListAsync(cancellationToken);

            var activeTrips = trips.Count(t => t.CurrentStatus != OperationalTripStatus.FINALIZADO && t.CurrentStatus != OperationalTripStatus.TRUNCADO);
            var reeferInTransit = trips.Count(t => t.IsRefrigerated && t.CurrentStatus == OperationalTripStatus.EN_TRANSITO);
            var completedToday = trips.Count(t => t.IsRouteFinished && t.RouteFinishedAtUtc.HasValue && t.RouteFinishedAtUtc.Value.Date == DateTime.UtcNow.Date);

            var observations = await _context.TripLogObservations
                .AsNoTracking()
                .Where(o => o.CompanyId == companyId && !o.IsResolved)
                .CountAsync(cancellationToken);

            var totalKm = trips.Sum(t => Math.Max(0, t.CurrentOdometer - t.InitialOdometer));

            var summary = new OperationalTrackingSummaryDto(
                activeTrips,
                reeferInTransit,
                observations,
                completedToday,
                totalKm
            );

            return Result<OperationalTrackingSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de seguimiento operativo para empresa {CompanyId}", companyId);
            return Result<OperationalTrackingSummaryDto>.Failure($"Error al calcular métricas: {ex.Message}");
        }
    }

    private async Task<Result<TripLogDto>> GetTripLogDtoByIdAsync(int tripLogId, CancellationToken cancellationToken)
    {
        var trip = await _context.TripLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tripLogId, cancellationToken);

        if (trip == null)
        {
            return Result<TripLogDto>.Failure("No se encontró la bitácora creada.");
        }

        var dto = new TripLogDto(
            trip.Id,
            trip.CompanyId,
            trip.AssignmentOrderId,
            trip.AssignmentOrderFolio,
            trip.TractorUnitId,
            trip.TractorEconomicNumber,
            trip.TrailerUnitId,
            trip.TrailerEconomicNumber,
            trip.DriverEmployeeId,
            trip.DriverFullName,
            trip.Origin,
            trip.Destination,
            trip.RouteName,
            trip.RouteDistanceKm,
            trip.ScheduledDepartureUtc,
            trip.ActualDepartureUtc,
            trip.ScheduledArrivalUtc,
            trip.ActualArrivalUtc,
            trip.CurrentStatus.ToString(),
            trip.CurrentLocationName,
            trip.LastLatitude,
            trip.LastLongitude,
            trip.InitialOdometer,
            trip.CurrentOdometer,
            trip.FinalOdometer,
            trip.IsRefrigerated,
            trip.TargetTemperatureCelsius,
            trip.CurrentTemperatureCelsius,
            trip.ThermoFuelLevelPercent,
            trip.ThermoStatusAlarmCode,
            trip.IsLoadingCompleted,
            trip.IsUnloadingCompleted,
            trip.IsRouteFinished,
            trip.RouteFinishedAtUtc,
            trip.RouteFinishedBy,
            trip.IsTruncated,
            trip.TruncatedReason,
            trip.Checkpoints.Count,
            trip.Observations.Count,
            trip.RouteDeviations.Count,
            trip.CreatedAtUtc
        );

        return Result<TripLogDto>.Success(dto);
    }
}
