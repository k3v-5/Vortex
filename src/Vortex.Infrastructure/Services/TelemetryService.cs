using Vortex.Common.Results;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Features.Telemetry.DTOs;
using Vortex.Application.Features.Telemetry.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TelemetryService : ITelemetryService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITelemetryIntegrationClient? _telemetryClient;

    public TelemetryService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITelemetryIntegrationClient? telemetryClient = null)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _telemetryClient = telemetryClient;
    }

    public async Task<Result<FleetLiveSummaryDto>> GetFleetLiveSummaryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {

            var fixesQuery = _dbContext.VehiclePositionFixes
                .AsNoTracking()
                .Include(f => f.EngineMetrics)
                .Include(f => f.Alerts)
                .Where(f => f.CompanyId == companyId);

            var fixes = await fixesQuery
                .OrderByDescending(f => f.FixTimestampUtc)
                .ToListAsync(cancellationToken);

            var latestByUnit = fixes
                .GroupBy(f => f.UnitId)
                .Select(g => g.First())
                .ToList();

            var unitDtos = latestByUnit.Select(MapToDto).ToList();

            var activeAlerts = await _dbContext.TelemetryAlertEvents
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsAcknowledged)
                .ToListAsync(cancellationToken);

            var summary = new FleetLiveSummaryDto(
                TotalUnitsTracked: unitDtos.Count,
                UnitsInMotion: unitDtos.Count(u => u.IsMoving),
                UnitsStopped: unitDtos.Count(u => !u.IsMoving),
                ActivePanicAlerts: activeAlerts.Count(a => a.AlertType == "BOTON_PANICO"),
                ActiveSpeedAlerts: activeAlerts.Count(a => a.AlertType == "EXCESO_VELOCIDAD"),
                LowBatteryAlerts: activeAlerts.Count(a => a.AlertType == "BATERIA_BAJA"),
                Units: unitDtos);

            return Result<FleetLiveSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            return Result<FleetLiveSummaryDto>.Failure($"Error al consultar el monitor de flota en vivo: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<VehiclePositionFixDto>>> GetUnitHistoryAsync(int companyId, int unitId, int limit = 50, CancellationToken cancellationToken = default)
    {
        try
        {
            var fixes = await _dbContext.VehiclePositionFixes
                .AsNoTracking()
                .Include(f => f.EngineMetrics)
                .Include(f => f.Alerts)
                .Where(f => f.CompanyId == companyId && f.UnitId == unitId)
                .OrderByDescending(f => f.FixTimestampUtc)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var dtos = fixes.Select(MapToDto).ToList();
            return Result<IReadOnlyList<VehiclePositionFixDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<VehiclePositionFixDto>>.Failure($"Error al consultar historial de telemetría de la unidad {unitId}: {ex.Message}");
        }
    }

    public async Task<Result<VehiclePositionFixDto>> CreatePositionFixAsync(int companyId, RecordPositionFixRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var geofences = await _dbContext.Geofences
                .AsNoTracking()
                .Where(g => g.CompanyId == companyId && g.IsActive)
                .ToListAsync(cancellationToken);

            var policy = _policyProvider.GetPolicy<ITelemetryMonitoringPolicy>(companyId);

            var fix = new VehiclePositionFix(
                id: 0,
                companyId: companyId,
                unitId: request.UnitId,
                unitEconomicNumber: request.UnitEconomicNumber,
                deviceId: request.DeviceId,
                latitude: request.Latitude,
                longitude: request.Longitude,
                speedKmH: request.SpeedKmH,
                headingDegrees: request.HeadingDegrees,
                providerName: request.ProviderName,
                locationDescription: request.LocationDescription,
                isIgnitionOn: request.IsIgnitionOn)
            {
                PanicButtonPressed = request.PanicButtonPressed
            };

            VehicleEngineTelemetry? engine = null;
            if (request.OdometerKm.HasValue || request.FuelLevelPercent.HasValue || request.BatteryVoltage.HasValue)
            {
                engine = new VehicleEngineTelemetry(
                    id: 0,
                    fixId: 0,
                    odometerKm: request.OdometerKm ?? 0.0,
                    fuelLevelPercent: request.FuelLevelPercent ?? 0.0,
                    engineRpm: request.EngineRpm ?? 1200,
                    coolantTemp: request.CoolantTemperatureCelsius ?? 85.0,
                    batteryVoltage: request.BatteryVoltage ?? 12.6);

                fix.EngineMetrics = engine;
            }

            var generatedAlerts = policy.EvaluatePositionAlerts(fix, engine, geofences);
            foreach (var alert in generatedAlerts)
            {
                alert.CompanyId = companyId;
                alert.UnitId = request.UnitId;
                alert.UnitEconomicNumber = request.UnitEconomicNumber;
                fix.Alerts.Add(alert);
            }

            _dbContext.VehiclePositionFixes.Add(fix);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = MapToDto(fix);
            return Result<VehiclePositionFixDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<VehiclePositionFixDto>.Failure($"Error al registrar posición satelital: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<GeofenceDto>>> GetGeofencesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var geofences = await _dbContext.Geofences
                .AsNoTracking()
                .Where(g => g.CompanyId == companyId)
                .OrderBy(g => g.Name)
                .ToListAsync(cancellationToken);

            var dtos = geofences.Select(MapGeofenceToDto).ToList();
            return Result<IReadOnlyList<GeofenceDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<GeofenceDto>>.Failure($"Error al consultar geocercas: {ex.Message}");
        }
    }

    public async Task<Result<GeofenceDto>> CreateGeofenceAsync(int companyId, CreateGeofenceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var geofence = new Geofence(
                id: 0,
                companyId: companyId,
                geofenceCode: request.GeofenceCode,
                name: request.Name,
                centerLatitude: request.CenterLatitude,
                centerLongitude: request.CenterLongitude,
                radiusMeters: request.RadiusMeters,
                category: request.Category,
                speedLimitKmH: request.SpeedLimitKmH)
            {
                GeofenceType = request.GeofenceType,
                AlertOnEntry = request.AlertOnEntry,
                AlertOnExit = request.AlertOnExit
            };

            _dbContext.Geofences.Add(geofence);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<GeofenceDto>.Success(MapGeofenceToDto(geofence));
        }
        catch (Exception ex)
        {
            return Result<GeofenceDto>.Failure($"Error al crear geocerca: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TelemetryAlertEventDto>>> GetAlertsAsync(int companyId, bool unacknowledgedOnly = false, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.TelemetryAlertEvents
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId);

            if (unacknowledgedOnly)
            {
                query = query.Where(a => !a.IsAcknowledged);
            }

            var alerts = await query
                .OrderByDescending(a => a.TimestampUtc)
                .Take(100)
                .ToListAsync(cancellationToken);

            var dtos = alerts.Select(MapAlertToDto).ToList();
            return Result<IReadOnlyList<TelemetryAlertEventDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<TelemetryAlertEventDto>>.Failure($"Error al consultar alertas de telemetría: {ex.Message}");
        }
    }

    public async Task<Result<bool>> AcknowledgeAlertAsync(int companyId, AcknowledgeAlertRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var alert = await _dbContext.TelemetryAlertEvents
                .FirstOrDefaultAsync(a => a.Id == request.AlertId && a.CompanyId == companyId, cancellationToken);

            if (alert == null)
            {
                return Result<bool>.Failure($"Alerta con ID {request.AlertId} no encontrada.");
            }

            alert.IsAcknowledged = true;
            alert.AcknowledgedBy = request.AcknowledgedBy;
            alert.AcknowledgedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al confirmar alerta: {ex.Message}");
        }
    }

    public async Task<Result<VehiclePositionFixDto>> CalculatePulseAsync(int companyId, int unitId, double deltaSpeed = 0.0, bool triggerPanic = false, CancellationToken cancellationToken = default)
    {
        try
        {

            var lastFix = await _dbContext.VehiclePositionFixes
                .Include(f => f.EngineMetrics)
                .Where(f => f.CompanyId == companyId && f.UnitId == unitId)
                .OrderByDescending(f => f.FixTimestampUtc)
                .FirstOrDefaultAsync(cancellationToken);

            double baseLat = lastFix?.Latitude ?? 25.6866; 
            double baseLon = lastFix?.Longitude ?? -100.3161;
            double baseSpeed = (lastFix?.SpeedKmH ?? 70.0) + deltaSpeed;
            if (baseSpeed < 0) baseSpeed = 0;

            double newLat = baseLat + 0.003;
            double newLon = baseLon + 0.002;
            string eco = lastFix?.UnitEconomicNumber ?? $"TR-{unitId}";
            string dev = lastFix?.DeviceId ?? $"IMEI-867{unitId:D4}";

            var request = new RecordPositionFixRequest(
                UnitId: unitId,
                UnitEconomicNumber: eco,
                DeviceId: dev,
                ProviderName: lastFix?.ProviderName ?? "SAMSARA",
                Latitude: newLat,
                Longitude: newLon,
                SpeedKmH: baseSpeed,
                HeadingDegrees: 45.0,
                LocationDescription: $"Tramo simulado autopista, cercanías de Km {new Random().Next(50, 200)}",
                IsIgnitionOn: true,
                PanicButtonPressed: triggerPanic,
                OdometerKm: (lastFix?.EngineMetrics?.OdometerKm ?? 125000) + 1.5,
                FuelLevelPercent: Math.Max(10.0, (lastFix?.EngineMetrics?.FuelLevelPercent ?? 75.0) - 0.2),
                EngineRpm: baseSpeed > 5.0 ? 1450 : 650,
                CoolantTemperatureCelsius: 88.5,
                BatteryVoltage: 12.6);

            return await CreatePositionFixAsync(companyId, request, cancellationToken);
        }
        catch (Exception ex)
        {
            return Result<VehiclePositionFixDto>.Failure($"Error en simulación de pulso IoT: {ex.Message}");
        }
    }

    private static VehiclePositionFixDto MapToDto(VehiclePositionFix entity)
    {
        VehicleEngineTelemetryDto? engineDto = null;
        if (entity.EngineMetrics != null)
        {
            engineDto = new VehicleEngineTelemetryDto(
                Id: entity.EngineMetrics.Id,
                VehiclePositionFixId: entity.EngineMetrics.VehiclePositionFixId,
                OdometerKm: entity.EngineMetrics.OdometerKm,
                FuelLevelPercent: entity.EngineMetrics.FuelLevelPercent,
                FuelLevelLiters: entity.EngineMetrics.FuelLevelLiters,
                EngineRpm: entity.EngineMetrics.EngineRpm,
                CoolantTemperatureCelsius: entity.EngineMetrics.CoolantTemperatureCelsius,
                BatteryVoltage: entity.EngineMetrics.BatteryVoltage,
                EngineHours: entity.EngineMetrics.EngineHours);
        }

        return new VehiclePositionFixDto(
            Id: entity.Id,
            CompanyId: entity.CompanyId,
            UnitId: entity.UnitId,
            UnitEconomicNumber: entity.UnitEconomicNumber,
            DeviceId: entity.DeviceId,
            ProviderName: entity.ProviderName,
            FixTimestampUtc: entity.FixTimestampUtc,
            ReceivedTimestampUtc: entity.ReceivedTimestampUtc,
            Latitude: entity.Latitude,
            Longitude: entity.Longitude,
            SpeedKmH: entity.SpeedKmH,
            HeadingDegrees: entity.HeadingDegrees,
            AltitudeMeters: entity.AltitudeMeters,
            LocationDescription: entity.LocationDescription,
            IsIgnitionOn: entity.IsIgnitionOn,
            IsMoving: entity.IsMoving,
            PanicButtonPressed: entity.PanicButtonPressed,
            EngineCutOffActive: entity.EngineCutOffActive,
            EngineMetrics: engineDto,
            ActiveAlertsCount: entity.Alerts?.Count(a => !a.IsAcknowledged) ?? 0);
    }

    private static GeofenceDto MapGeofenceToDto(Geofence entity)
    {
        return new GeofenceDto(
            Id: entity.Id,
            CompanyId: entity.CompanyId,
            GeofenceCode: entity.GeofenceCode,
            Name: entity.Name,
            GeofenceType: entity.GeofenceType,
            CenterLatitude: entity.CenterLatitude,
            CenterLongitude: entity.CenterLongitude,
            RadiusMeters: entity.RadiusMeters,
            PolygonCoordinatesJson: entity.PolygonCoordinatesJson,
            Category: entity.Category,
            SpeedLimitKmH: entity.SpeedLimitKmH,
            AlertOnEntry: entity.AlertOnEntry,
            AlertOnExit: entity.AlertOnExit,
            IsActive: entity.IsActive);
    }

    private static TelemetryAlertEventDto MapAlertToDto(TelemetryAlertEvent entity)
    {
        return new TelemetryAlertEventDto(
            Id: entity.Id,
            CompanyId: entity.CompanyId,
            UnitId: entity.UnitId,
            UnitEconomicNumber: entity.UnitEconomicNumber,
            VehiclePositionFixId: entity.VehiclePositionFixId,
            GeofenceId: entity.GeofenceId,
            GeofenceName: entity.GeofenceName,
            AlertType: entity.AlertType,
            Severity: entity.Severity,
            TimestampUtc: entity.TimestampUtc,
            Latitude: entity.Latitude,
            Longitude: entity.Longitude,
            SpeedKmH: entity.SpeedKmH,
            Message: entity.Message,
            IsAcknowledged: entity.IsAcknowledged,
            AcknowledgedBy: entity.AcknowledgedBy,
            AcknowledgedAtUtc: entity.AcknowledgedAtUtc);
    }
}
