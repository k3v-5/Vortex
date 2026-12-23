namespace Vortex.Application.Features.Telemetry.DTOs;

public record VehicleEngineTelemetryDto(
    int Id,
    int VehiclePositionFixId,
    double OdometerKm,
    double FuelLevelPercent,
    double FuelLevelLiters,
    int EngineRpm,
    double CoolantTemperatureCelsius,
    double BatteryVoltage,
    double EngineHours);

public record VehiclePositionFixDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    string DeviceId,
    string ProviderName,
    DateTime FixTimestampUtc,
    DateTime ReceivedTimestampUtc,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    double HeadingDegrees,
    double AltitudeMeters,
    string LocationDescription,
    bool IsIgnitionOn,
    bool IsMoving,
    bool PanicButtonPressed,
    bool EngineCutOffActive,
    VehicleEngineTelemetryDto? EngineMetrics,
    int ActiveAlertsCount);

public record GeofenceDto(
    int Id,
    int CompanyId,
    string GeofenceCode,
    string Name,
    string GeofenceType,
    double CenterLatitude,
    double CenterLongitude,
    double RadiusMeters,
    string? PolygonCoordinatesJson,
    string Category,
    double? SpeedLimitKmH,
    bool AlertOnEntry,
    bool AlertOnExit,
    bool IsActive);

public record TelemetryAlertEventDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    int? VehiclePositionFixId,
    int? GeofenceId,
    string? GeofenceName,
    string AlertType,
    string Severity,
    DateTime TimestampUtc,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    string Message,
    bool IsAcknowledged,
    string? AcknowledgedBy,
    DateTime? AcknowledgedAtUtc);

public record RecordPositionFixRequest(
    int UnitId,
    string UnitEconomicNumber,
    string DeviceId,
    string ProviderName,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    double HeadingDegrees,
    string LocationDescription,
    bool IsIgnitionOn,
    bool PanicButtonPressed,
    double? OdometerKm,
    double? FuelLevelPercent,
    int? EngineRpm,
    double? CoolantTemperatureCelsius,
    double? BatteryVoltage);

public record CreateGeofenceRequest(
    string GeofenceCode,
    string Name,
    string GeofenceType,
    double CenterLatitude,
    double CenterLongitude,
    double RadiusMeters,
    string Category,
    double? SpeedLimitKmH,
    bool AlertOnEntry,
    bool AlertOnExit);

public record AcknowledgeAlertRequest(
    int AlertId,
    string AcknowledgedBy);

public record FleetLiveSummaryDto(
    int TotalUnitsTracked,
    int UnitsInMotion,
    int UnitsStopped,
    int ActivePanicAlerts,
    int ActiveSpeedAlerts,
    int LowBatteryAlerts,
    IReadOnlyList<VehiclePositionFixDto> Units);
