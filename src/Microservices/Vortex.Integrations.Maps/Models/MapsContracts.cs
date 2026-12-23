namespace Vortex.Integrations.Maps.Models;

public sealed class IntegrationServiceOptions
{
    public string ServiceName { get; set; } = "Vortex.Integrations.Maps";
    public string Mode { get; set; } = "Simulator";
    public string DefaultProvider { get; set; } = "Simulator";
    public string ServiceKeyHeader { get; set; } = "X-Vortex-Service-Key";
    public string ServiceKey { get; set; } = string.Empty;
    public string LiveProviderBaseUrl { get; set; } = string.Empty;
    public string LiveProviderApiKey { get; set; } = string.Empty;
    public string GeocodeBaseUrl { get; set; } = string.Empty;
    public string UserAgent { get; set; } = "VortexERP/1.0";
    public int TimeoutSeconds { get; set; } = 15;
}

public sealed record MapsWaypointDto(
    double Latitude,
    double Longitude,
    string? Label = null);

public sealed record MapsRouteRequest(
    int CompanyId,
    MapsWaypointDto Origin,
    MapsWaypointDto Destination,
    IReadOnlyList<MapsWaypointDto>? Waypoints = null,
    string VehicleClass = "T3S2",
    int Axles = 5,
    bool AvoidTolls = false,
    string? Provider = null);

public sealed record MapsRouteResult(
    double DistanceKm,
    double EstimatedDurationMinutes,
    decimal EstimatedTollCostMxn,
    string Polyline,
    IReadOnlyList<string> HighwayCorridors,
    string Provider);

public sealed record MapsReverseGeocodeRequest(
    int CompanyId,
    double Latitude,
    double Longitude,
    string? Provider = null);

public sealed record MapsReverseGeocodeResult(
    double Latitude,
    double Longitude,
    string FormattedAddress,
    string Municipality,
    string State,
    string PostalCode,
    string CountryCode,
    string Provider);

public sealed record MapsTollEstimateRequest(
    int CompanyId,
    MapsWaypointDto Origin,
    MapsWaypointDto Destination,
    string VehicleClass = "T3S2",
    int Axles = 5,
    string? Provider = null);

public sealed record MapsTollBoothEstimateDto(
    string TollBoothCode,
    string Name,
    decimal TariffMxn,
    string HighwayName);

public sealed record MapsTollEstimateResult(
    decimal TotalTollCostMxn,
    int BoothCount,
    IReadOnlyList<MapsTollBoothEstimateDto> Booths,
    string Provider);
