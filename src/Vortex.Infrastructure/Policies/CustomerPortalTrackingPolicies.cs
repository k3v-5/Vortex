using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCustomerPortalTrackingPolicy : ICustomerPortalTrackingPolicy
{
    public int TelemetryRefreshIntervalSeconds => 300; 
    public decimal GeofenceDeviationToleranceMeters => 500m;
    public long MaxEvidenceFileSizeBytes => 10 * 1024 * 1024; 
    public int MaxAccountStatementDays => 90;
    public bool RequiresColdChainTemperatureMonitoring => false;
    public bool MaskOperatorPersonalData => false;
    public int MaxUnauthorizedStopMinutes => 30;

    public bool IsWithinGeofence(decimal currentLat, decimal currentLon, decimal targetLat, decimal targetLon, decimal radiusMeters)
    {

        var dLat = (double)(targetLat - currentLat) * 111_000.0;
        var dLon = (double)(targetLon - currentLon) * 111_000.0 * Math.Cos((double)targetLat * (Math.PI / 180.0));
        var distanceMeters = Math.Sqrt((dLat * dLat) + (dLon * dLon));
        return distanceMeters <= (double)(radiusMeters + GeofenceDeviationToleranceMeters);
    }

    public string MaskOperatorName(string fullName)
    {
        return fullName; 
    }
}

public class StrictProfileCustomerPortalTrackingPolicy : ICustomerPortalTrackingPolicy
{
    public int TelemetryRefreshIntervalSeconds => 60; 
    public decimal GeofenceDeviationToleranceMeters => 200m; 
    public long MaxEvidenceFileSizeBytes => 25 * 1024 * 1024; 
    public int MaxAccountStatementDays => 365; 
    public bool RequiresColdChainTemperatureMonitoring => true;
    public bool MaskOperatorPersonalData => true;
    public int MaxUnauthorizedStopMinutes => 15; 

    public bool IsWithinGeofence(decimal currentLat, decimal currentLon, decimal targetLat, decimal targetLon, decimal radiusMeters)
    {
        var dLat = (double)(targetLat - currentLat) * 111_000.0;
        var dLon = (double)(targetLon - currentLon) * 111_000.0 * Math.Cos((double)targetLat * (Math.PI / 180.0));
        var distanceMeters = Math.Sqrt((dLat * dLat) + (dLon * dLon));
        return distanceMeters <= (double)(radiusMeters + GeofenceDeviationToleranceMeters);
    }

    public string MaskOperatorName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return "OPERADOR NO ASIGNADO";
        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 1) return parts[0][0] + "***";
        return parts[0] + " " + parts[^1][0] + ". (CONFIDENCIAL)";
    }
}
