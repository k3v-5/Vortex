namespace Vortex.Integrations.Telemetry.Models;

public sealed class IntegrationServiceOptions
{
    public string ServiceName { get; set; } = "Vortex.Integrations.Telemetry";
    public string Mode { get; set; } = "Simulator";
    public string DefaultProvider { get; set; } = "Simulator";
    public string ServiceKeyHeader { get; set; } = "X-Vortex-Service-Key";
    public string ServiceKey { get; set; } = string.Empty;
    public string LiveProviderBaseUrl { get; set; } = string.Empty;
    public string LiveProviderApiKey { get; set; } = string.Empty;
    public string LiveProviderDatabase { get; set; } = string.Empty;
    public string LiveProviderUserName { get; set; } = string.Empty;
    public string LiveProviderPassword { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 15;
}

public sealed record TelemetrySyncRequest(
    int CompanyId,
    DateTime FromUtc,
    DateTime ToUtc,
    string? UnitCode = null,
    string? Provider = null);

public sealed record TelemetryUnitPositionDto(
    string UnitCode,
    string Provider,
    double Latitude,
    double Longitude,
    double SpeedKmh,
    double HeadingDegrees,
    double OdometerKm,
    double FuelLevelPercent,
    double? EngineRpm,
    double? CoolantTempC,
    bool IgnitionOn,
    DateTime FixTimestampUtc,
    string? AlertCode = null);

public sealed record TelemetrySyncResult(
    string Provider,
    int CompanyId,
    DateTime SyncedAtUtc,
    IReadOnlyList<TelemetryUnitPositionDto> Positions);

public sealed record TelemetryWebhookPingRequest(
    int CompanyId,
    string UnitCode,
    string Provider,
    double Latitude,
    double Longitude,
    double SpeedKmh,
    double OdometerKm,
    double FuelLevelPercent,
    DateTime FixTimestampUtc,
    string? AlertCode = null);

public sealed record TelemetryWebhookAckDto(
    bool Accepted,
    string CorrelationId,
    string UnitCode,
    DateTime ReceivedAtUtc);
