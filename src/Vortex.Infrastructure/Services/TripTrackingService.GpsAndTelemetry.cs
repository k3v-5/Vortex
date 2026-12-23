using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TripTrackingService
{
    public async Task<Result<TripTrackingGpsPositionDto>> IngestGpsPingAsync(IngestGpsPingRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _pingValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripTrackingGpsPositionDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var master = await _context.TripTrackingControlMasters
            .Include(m => m.Incidents)
            .FirstOrDefaultAsync(m => m.Id == request.MasterTrackingId, cancellationToken);

        if (master == null)
            return Result<TripTrackingGpsPositionDto>.Failure($"No se encontró la bitácora con ID {request.MasterTrackingId}.");

        var policy = _policyProvider.GetPolicy<ITripTrackingPolicy>(master.CompanyId);

        var ping = new TripTrackingGpsPosition
        {
            CompanyId = master.CompanyId,
            TripTrackingControlMasterId = master.Id,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKph = request.SpeedKph,
            HeadingDegrees = request.HeadingDegrees,
            OdometerKm = request.OdometerKm,
            FuelLevelPercentage = request.FuelLevelPercentage,
            BatteryVoltage = request.BatteryVoltage,
            InGeofence = request.InGeofence,
            GeofenceName = request.GeofenceName,
            PanicButtonPressed = request.PanicButtonPressed,
            DoorSensorOpen = request.DoorSensorOpen,
            JammerSignalDetected = request.JammerSignalDetected,
            AddressReverseGeocoded = request.AddressReverseGeocoded,
            RecordedAtUtc = request.RecordedAtUtc ?? DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "HARDWARE_SATELITAL"
        };

        var speedEval = policy.EvaluateSpeed(request.SpeedKph);
        if (speedEval.IsSpeeding)
        {
            master.Incidents.Add(new TripTrackingIncidentLog
            {
                CompanyId = master.CompanyId,
                TripTrackingControlMasterId = master.Id,
                IncidentType = TrackingIncidentType.ClimaAdversoOBloqueo,
                Severity = policy.StrictCtpatSecurityProtocols ? TrackingIncidentSeverity.Alta : TrackingIncidentSeverity.Media,
                Description = speedEval.AlertMessage ?? $"Exceso de velocidad registrado: {request.SpeedKph:F1} km/h.",
                ReportedByUsername = "SISTEMA_GPS_TELEMETRIA",
                ReportedAtUtc = DateTime.UtcNow,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                LocationName = request.AddressReverseGeocoded,
                IsResolved = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SISTEMA"
            });

            if (policy.StrictCtpatSecurityProtocols)
                master.SecurityRiskLevel = Math.Max(master.SecurityRiskLevel, 2);
        }

        if (request.PanicButtonPressed)
        {
            master.PanicAlertActive = true;
            master.Status = TripTrackingStatus.AlertaCritica;
            master.SecurityRiskLevel = 3;

            master.Incidents.Add(new TripTrackingIncidentLog
            {
                CompanyId = master.CompanyId,
                TripTrackingControlMasterId = master.Id,
                IncidentType = TrackingIncidentType.BotonPanicoActivado,
                Severity = TrackingIncidentSeverity.Critica,
                Description = "[BOTÓN DE PÁNICO ACTIVADO] Alerta recibida vía telemetría en cabina.",
                ReportedByUsername = "SENSOR_CABINA_PANICO",
                ReportedAtUtc = DateTime.UtcNow,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                LocationName = request.AddressReverseGeocoded,
                IsResolved = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SISTEMA"
            });
        }

        master.LastLatitude = request.Latitude;
        master.LastLongitude = request.Longitude;
        master.LastSpeedKph = request.SpeedKph;
        master.LastFuelLevelPercentage = request.FuelLevelPercentage;
        if (!string.IsNullOrWhiteSpace(request.AddressReverseGeocoded))
            master.LastLocationDescription = request.AddressReverseGeocoded;
        master.LastPingUtc = ping.RecordedAtUtc;

        if (master.Status == TripTrackingStatus.Programado)
            master.Status = TripTrackingStatus.EnTransito;

        master.UpdatedAtUtc = DateTime.UtcNow;

        _context.TripTrackingGpsPositions.Add(ping);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TripTrackingGpsPositionDto>.Success(MapToGpsDto(ping));
    }

    private static TripTrackingControlMasterDto MapToMasterDto(TripTrackingControlMaster m)
    {
        return new TripTrackingControlMasterDto(
            m.Id,
            m.CompanyId,
            m.Folio,
            m.AssignmentOrderId,
            m.AssignmentOrderFolio,
            m.EmployeeId,
            m.EmployeeNumber,
            m.EmployeeFullName,
            m.VehiclePlate,
            m.VehicleEconomicNumber,
            m.TrailerPlate,
            m.TrailerEconomicNumber,
            m.OriginCity,
            m.DestinationCity,
            m.TotalDistanceKm,
            m.CoveredDistanceKm,
            m.RemainingDistanceKm,
            m.PlannedDepartureUtc,
            m.ActualDepartureUtc,
            m.PlannedEtaUtc,
            m.ActualArrivalUtc,
            m.DelayMinutes,
            m.Status,
            m.LastLatitude,
            m.LastLongitude,
            m.LastSpeedKph,
            m.LastFuelLevelPercentage,
            m.LastLocationDescription,
            m.LastPingUtc,
            m.CurrentCheckpointName,
            m.SecurityRiskLevel,
            m.PanicAlertActive,
            m.RouteDeviationDetected,
            m.FirstControllerName,
            m.SecondSupervisorName,
            m.DigitalSealSha256,
            m.Observations,
            m.CreatedAtUtc,
            m.Checkpoints?.Select(MapToCheckpointDto).OrderBy(c => c.SequenceOrder).ToList() ?? new List<TripTrackingRouteCheckpointDto>(),
            m.Incidents?.Select(MapToIncidentDto).OrderByDescending(i => i.ReportedAtUtc).ToList() ?? new List<TripTrackingIncidentLogDto>(),
            m.GpsPositions?.OrderByDescending(g => g.RecordedAtUtc).Take(50).Select(MapToGpsDto).ToList() ?? new List<TripTrackingGpsPositionDto>()
        );
    }

    private static TripTrackingRouteCheckpointDto MapToCheckpointDto(TripTrackingRouteCheckpoint c)
    {
        return new TripTrackingRouteCheckpointDto(
            c.Id,
            c.CompanyId,
            c.TripTrackingControlMasterId,
            c.SequenceOrder,
            c.Name,
            c.City,
            c.State,
            c.DistanceKmFromOrigin,
            c.Latitude,
            c.Longitude,
            c.PlannedArrivalUtc,
            c.ActualArrivalUtc,
            c.PlannedDepartureUtc,
            c.ActualDepartureUtc,
            c.DwellTimeMinutes,
            c.Status,
            c.Notes
        );
    }

    private static TripTrackingIncidentLogDto MapToIncidentDto(TripTrackingIncidentLog i)
    {
        return new TripTrackingIncidentLogDto(
            i.Id,
            i.CompanyId,
            i.TripTrackingControlMasterId,
            i.IncidentType,
            i.Severity,
            i.Description,
            i.ReportedByUsername,
            i.ReportedAtUtc,
            i.Latitude,
            i.Longitude,
            i.LocationName,
            i.IsResolved,
            i.ResolutionNotes,
            i.ResolvedAtUtc,
            i.ResolvedByUsername
        );
    }

    private static TripTrackingGpsPositionDto MapToGpsDto(TripTrackingGpsPosition g)
    {
        return new TripTrackingGpsPositionDto(
            g.Id,
            g.CompanyId,
            g.TripTrackingControlMasterId,
            g.Latitude,
            g.Longitude,
            g.SpeedKph,
            g.HeadingDegrees,
            g.OdometerKm,
            g.FuelLevelPercentage,
            g.BatteryVoltage,
            g.InGeofence,
            g.GeofenceName,
            g.PanicButtonPressed,
            g.DoorSensorOpen,
            g.JammerSignalDetected,
            g.AddressReverseGeocoded,
            g.RecordedAtUtc
        );
    }
}
