using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.OperationalTracking.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class OperationalTrackingService
{
    public async Task<Result<TripLogDto>> CreateTripLogAsync(CreateTripLogRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripLogDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var policy = _policyProvider.GetPolicy<IOperationalTripLogPolicy>(request.CompanyId);

            var tripLog = new TripLog
            {
                CompanyId = request.CompanyId,
                AssignmentOrderId = request.AssignmentOrderId,
                AssignmentOrderFolio = request.AssignmentOrderFolio.Trim(),
                TractorUnitId = request.TractorUnitId,
                TractorEconomicNumber = request.TractorEconomicNumber.Trim(),
                TrailerUnitId = request.TrailerUnitId,
                TrailerEconomicNumber = request.TrailerEconomicNumber?.Trim() ?? string.Empty,
                DriverEmployeeId = request.DriverEmployeeId,
                DriverFullName = request.DriverFullName.Trim(),
                Origin = request.Origin.Trim(),
                Destination = request.Destination.Trim(),
                RouteName = request.RouteName?.Trim() ?? $"{request.Origin} -> {request.Destination}",
                RouteDistanceKm = request.RouteDistanceKm,
                ScheduledDepartureUtc = request.ScheduledDepartureUtc,
                ScheduledArrivalUtc = request.ScheduledArrivalUtc,
                CurrentStatus = OperationalTripStatus.PROGRAMADO,
                CurrentLocationName = request.Origin.Trim(),
                InitialOdometer = request.InitialOdometer,
                CurrentOdometer = request.InitialOdometer,
                IsRefrigerated = request.IsRefrigerated,
                TargetTemperatureCelsius = request.TargetTemperatureCelsius,
                CurrentTemperatureCelsius = request.TargetTemperatureCelsius,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DISPATCH"
            };

            tripLog.Checkpoints.Add(new TripLogCheckpoint
            {
                CompanyId = request.CompanyId,
                EventType = CheckpointEventType.SALIDA_ORIGEN,
                EventDescription = "Inicio programado de viaje en patio de origen",
                LocationName = request.Origin.Trim(),
                Odometer = request.InitialOdometer,
                EventTimestampUtc = DateTime.UtcNow,
                TemperatureCelsius = request.TargetTemperatureCelsius,
                StatusIndicator = "OK",
                Notes = "Apertura formal de bitácora de viaje",
                ReportedBy = "SISTEMA_DESPACHO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DISPATCH"
            });

            _context.TripLogs.Add(tripLog);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetTripLogDtoByIdAsync(tripLog.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear bitácora de viaje para orden {Folio}", request.AssignmentOrderFolio);
            return Result<TripLogDto>.Failure($"Error al crear bitácora: {ex.Message}");
        }
    }

    public async Task<Result<TripLogCheckpointDto>> CreateCheckpointAsync(AddTripCheckpointRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _checkpointValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripLogCheckpointDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var tripLog = await _context.TripLogs
                .Include(t => t.Checkpoints)
                .FirstOrDefaultAsync(t => t.Id == request.TripLogId && !t.IsDeleted, cancellationToken);

            if (tripLog == null)
            {
                return Result<TripLogCheckpointDto>.Failure("No se encontró la bitácora de viaje especificada.");
            }

            var policy = _policyProvider.GetPolicy<IOperationalTripLogPolicy>(tripLog.CompanyId);

            if (policy.RequireGpsCoordinatesOnCheckpoint && (!request.Latitude.HasValue || !request.Longitude.HasValue))
            {
                return Result<TripLogCheckpointDto>.Failure("La política empresarial requiere el registro obligatorio de coordenadas GPS (Latitud/Longitud).");
            }

            var odoValidation = policy.ValidateOdometer(tripLog.CurrentOdometer, request.Odometer, tripLog.RouteDistanceKm);
            if (!odoValidation.IsValid)
            {
                return Result<TripLogCheckpointDto>.Failure(odoValidation.Message);
            }

            if (!Enum.TryParse<CheckpointEventType>(request.EventType, true, out var eventType))
            {
                eventType = CheckpointEventType.CHECKPOINT_RUTA;
            }

            var statusIndicator = "OK";
            if (tripLog.IsRefrigerated && request.TemperatureCelsius.HasValue && tripLog.TargetTemperatureCelsius.HasValue)
            {
                if (!policy.IsTemperatureSafe(tripLog.TargetTemperatureCelsius.Value, request.TemperatureCelsius.Value))
                {
                    statusIndicator = "ALERTA_TEMPERATURA";
                }
            }

            var checkpoint = new TripLogCheckpoint
            {
                CompanyId = tripLog.CompanyId,
                TripLogId = tripLog.Id,
                EventType = eventType,
                EventDescription = $"{eventType} en {request.LocationName.Trim()}",
                LocationName = request.LocationName.Trim(),
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Odometer = request.Odometer,
                EventTimestampUtc = DateTime.UtcNow,
                TemperatureCelsius = request.TemperatureCelsius,
                ThermoFuelLevelPercent = request.ThermoFuelLevelPercent,
                ThermoAlarmCode = request.ThermoAlarmCode?.Trim() ?? string.Empty,
                StatusIndicator = statusIndicator,
                Notes = request.Notes?.Trim() ?? string.Empty,
                ReportedBy = request.ReportedBy.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.ReportedBy.Trim()
            };

            tripLog.CurrentOdometer = request.Odometer;
            tripLog.CurrentLocationName = request.LocationName.Trim();
            tripLog.LastLatitude = request.Latitude;
            tripLog.LastLongitude = request.Longitude;
            if (request.TemperatureCelsius.HasValue)
            {
                tripLog.CurrentTemperatureCelsius = request.TemperatureCelsius.Value;
            }
            if (request.ThermoFuelLevelPercent.HasValue)
            {
                tripLog.ThermoFuelLevelPercent = request.ThermoFuelLevelPercent.Value;
            }
            if (!string.IsNullOrEmpty(request.ThermoAlarmCode))
            {
                tripLog.ThermoStatusAlarmCode = request.ThermoAlarmCode.Trim();
            }

            if (eventType == CheckpointEventType.SALIDA_ORIGEN && !tripLog.ActualDepartureUtc.HasValue)
            {
                tripLog.ActualDepartureUtc = DateTime.UtcNow;
                tripLog.CurrentStatus = OperationalTripStatus.EN_TRANSITO;
            }
            else if (eventType == CheckpointEventType.CARGANDO)
            {
                tripLog.CurrentStatus = OperationalTripStatus.CARGANDO;
            }
            else if (eventType == CheckpointEventType.DESCARGANDO)
            {
                tripLog.CurrentStatus = OperationalTripStatus.DESCARGANDO;
            }
            else if (eventType == CheckpointEventType.PARADA_COMBUSTIBLE || eventType == CheckpointEventType.PARADA_DESCANSO)
            {
                tripLog.CurrentStatus = OperationalTripStatus.DETENIDO;
            }
            else if (eventType == CheckpointEventType.CHECKPOINT_RUTA)
            {
                tripLog.CurrentStatus = OperationalTripStatus.EN_TRANSITO;
            }

            if (tripLog.IsRefrigerated && request.TemperatureCelsius.HasValue)
            {
                tripLog.TemperatureReadings.Add(new TripTemperatureReading
                {
                    CompanyId = tripLog.CompanyId,
                    TripLogId = tripLog.Id,
                    SensorChannel = "RETURN",
                    TemperatureCelsius = request.TemperatureCelsius.Value,
                    SetpointCelsius = tripLog.TargetTemperatureCelsius ?? 0m,
                    IsWithinTolerance = statusIndicator == "OK",
                    RecordedAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = request.ReportedBy.Trim()
                });
            }

            _context.TripLogCheckpoints.Add(checkpoint);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new TripLogCheckpointDto(
                checkpoint.Id,
                checkpoint.TripLogId,
                checkpoint.EventType.ToString(),
                checkpoint.EventDescription,
                checkpoint.LocationName,
                checkpoint.Latitude,
                checkpoint.Longitude,
                checkpoint.Odometer,
                checkpoint.EventTimestampUtc,
                checkpoint.TemperatureCelsius,
                checkpoint.ThermoFuelLevelPercent,
                checkpoint.ThermoAlarmCode,
                checkpoint.StatusIndicator,
                checkpoint.Notes,
                checkpoint.ReportedBy
            );

            return Result<TripLogCheckpointDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar checkpoint a bitácora {TripLogId}", request.TripLogId);
            return Result<TripLogCheckpointDto>.Failure($"Error al agregar evento: {ex.Message}");
        }
    }
}
