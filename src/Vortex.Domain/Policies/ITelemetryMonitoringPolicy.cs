using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record SpeedLimitEvaluationResult(
    bool IsExceeded,
    double CurrentSpeedKmH,
    double MaxAllowedSpeedKmH,
    string Severity, 
    string Message);

public record GeofenceProximityResult(
    int GeofenceId,
    string GeofenceName,
    string Category,
    bool IsInside,
    double DistanceMeters);

public interface ITelemetryMonitoringPolicy
{
    SpeedLimitEvaluationResult EvaluateSpeedLimit(
        double speedKmH,
        Geofence? activeGeofence);

    IReadOnlyList<TelemetryAlertEvent> EvaluatePositionAlerts(
        VehiclePositionFix fix,
        VehicleEngineTelemetry? engine,
        IReadOnlyList<Geofence> companyGeofences);
}
