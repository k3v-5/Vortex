namespace Vortex.Domain.Policies;

public interface ICustomerPortalTrackingPolicy
{
        int TelemetryRefreshIntervalSeconds { get; }

        decimal GeofenceDeviationToleranceMeters { get; }

        long MaxEvidenceFileSizeBytes { get; }

        int MaxAccountStatementDays { get; }

        bool RequiresColdChainTemperatureMonitoring { get; }

        bool MaskOperatorPersonalData { get; }

        int MaxUnauthorizedStopMinutes { get; }

        bool IsWithinGeofence(decimal currentLat, decimal currentLon, decimal targetLat, decimal targetLon, decimal radiusMeters);

        string MaskOperatorName(string fullName);
}
