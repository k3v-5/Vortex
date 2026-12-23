using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileTelemetryMonitoringPolicy : ITelemetryMonitoringPolicy
{
    public const double StrictHighwaySpeedLimit = 85.0; 
    public const double StrictCriticalSpeedLimit = 95.0; 
    public const double StrictPatioSpeedLimit = 15.0; 
    public const double StrictMinBatteryVoltage = 12.0; 

    public SpeedLimitEvaluationResult EvaluateSpeedLimit(
        double speedKmH,
        Geofence? activeGeofence)
    {
        double maxAllowed = activeGeofence?.SpeedLimitKmH ?? StrictHighwaySpeedLimit;

        if (speedKmH <= maxAllowed)
        {
            return new SpeedLimitEvaluationResult(
                IsExceeded: false,
                CurrentSpeedKmH: speedKmH,
                MaxAllowedSpeedKmH: maxAllowed,
                Severity: "INFO",
                Message: "Velocidad conforme a la política Green Fleet Vortex Logistics.");
        }

        string severity = speedKmH >= (maxAllowed + 10.0) ? "CRITICA" : "ADVERTENCIA";
        string location = activeGeofence != null ? $"en zona '{activeGeofence.Name}'" : "en autopista";
        string message = $"Infracción a Política Vortex {location}: {speedKmH:F1} km/h (Máximo autorizado: {maxAllowed:F1} km/h).";

        return new SpeedLimitEvaluationResult(
            IsExceeded: true,
            CurrentSpeedKmH: speedKmH,
            MaxAllowedSpeedKmH: maxAllowed,
            Severity: severity,
            Message: message);
    }

    public IReadOnlyList<TelemetryAlertEvent> EvaluatePositionAlerts(
        VehiclePositionFix fix,
        VehicleEngineTelemetry? engine,
        IReadOnlyList<Geofence> companyGeofences)
    {
        var alerts = new List<TelemetryAlertEvent>();

        if (fix.PanicButtonPressed)
        {
            alerts.Add(new TelemetryAlertEvent(
                id: 0,
                companyId: fix.CompanyId,
                unitId: fix.UnitId,
                unitEconomicNumber: fix.UnitEconomicNumber,
                alertType: "BOTON_PANICO",
                severity: "CRITICA",
                message: $"¡ALERTA CRÍTICA VORTEX! Botón de pánico activado en unidad {fix.UnitEconomicNumber}. Activando protocolo de custodia armada.",
                latitude: fix.Latitude,
                longitude: fix.Longitude,
                speedKmH: fix.SpeedKmH,
                fixId: fix.Id));
        }

        Geofence? matchedGeofence = null;
        foreach (var geo in companyGeofences.Where(g => g.IsActive))
        {
            double dist = CalculateDistanceMeters(fix.Latitude, fix.Longitude, geo.CenterLatitude, geo.CenterLongitude);
            if (dist <= geo.RadiusMeters)
            {
                matchedGeofence = geo;

                if (geo.Category == "ZONA_RIESGO")
                {
                    alerts.Add(new TelemetryAlertEvent(
                        id: 0,
                        companyId: fix.CompanyId,
                        unitId: fix.UnitId,
                        unitEconomicNumber: fix.UnitEconomicNumber,
                        alertType: "ZONA_RIESGO_DETECTADA",
                        severity: "CRITICA",
                        message: $"¡ALERTA PREVENTIVA! Unidad {fix.UnitEconomicNumber} ingresó a zona de riesgo delictivo '{geo.Name}'.",
                        latitude: fix.Latitude,
                        longitude: fix.Longitude,
                        speedKmH: fix.SpeedKmH,
                        fixId: fix.Id,
                        geofenceId: geo.Id,
                        geofenceName: geo.Name));
                }
                else if (geo.AlertOnEntry)
                {
                    alerts.Add(new TelemetryAlertEvent(
                        id: 0,
                        companyId: fix.CompanyId,
                        unitId: fix.UnitId,
                        unitEconomicNumber: fix.UnitEconomicNumber,
                        alertType: "ENTRADA_GEOCERCA",
                        severity: "INFO",
                        message: $"Unidad {fix.UnitEconomicNumber} arribó a '{geo.Name}' ({geo.Category}).",
                        latitude: fix.Latitude,
                        longitude: fix.Longitude,
                        speedKmH: fix.SpeedKmH,
                        fixId: fix.Id,
                        geofenceId: geo.Id,
                        geofenceName: geo.Name));
                }
                break;
            }
        }

        var speedCheck = EvaluateSpeedLimit(fix.SpeedKmH, matchedGeofence);
        if (speedCheck.IsExceeded)
        {
            alerts.Add(new TelemetryAlertEvent(
                id: 0,
                companyId: fix.CompanyId,
                unitId: fix.UnitId,
                unitEconomicNumber: fix.UnitEconomicNumber,
                alertType: "EXCESO_VELOCIDAD",
                severity: speedCheck.Severity,
                message: speedCheck.Message,
                latitude: fix.Latitude,
                longitude: fix.Longitude,
                speedKmH: fix.SpeedKmH,
                fixId: fix.Id,
                geofenceId: matchedGeofence?.Id,
                geofenceName: matchedGeofence?.Name));
        }

        if (engine != null && engine.BatteryVoltage > 0 && engine.BatteryVoltage < StrictMinBatteryVoltage)
        {
            alerts.Add(new TelemetryAlertEvent(
                id: 0,
                companyId: fix.CompanyId,
                unitId: fix.UnitId,
                unitEconomicNumber: fix.UnitEconomicNumber,
                alertType: "BATERIA_BAJA",
                severity: "ADVERTENCIA",
                message: $"Inspección requerida: Voltaje en unidad {fix.UnitEconomicNumber} es {engine.BatteryVoltage:F1}V (Tolerancia Vortex >= {StrictMinBatteryVoltage}V).",
                latitude: fix.Latitude,
                longitude: fix.Longitude,
                speedKmH: fix.SpeedKmH,
                fixId: fix.Id));
        }

        return alerts;
    }

    private static double CalculateDistanceMeters(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371e3; 
        double phi1 = lat1 * Math.PI / 180.0;
        double phi2 = lat2 * Math.PI / 180.0;
        double deltaPhi = (lat2 - lat1) * Math.PI / 180.0;
        double deltaLambda = (lon2 - lon1) * Math.PI / 180.0;

        double a = Math.Sin(deltaPhi / 2.0) * Math.Sin(deltaPhi / 2.0) +
                   Math.Cos(phi1) * Math.Cos(phi2) *
                   Math.Sin(deltaLambda / 2.0) * Math.Sin(deltaLambda / 2.0);
        double c = 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a));

        return R * c;
    }
}
