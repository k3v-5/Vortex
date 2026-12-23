using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class VehiclePositionFix : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty; 
    public string DeviceId { get; set; } = string.Empty; 
    public string ProviderName { get; set; } = "SAMSARA"; 

    public DateTime FixTimestampUtc { get; set; } = DateTime.UtcNow;
    public DateTime ReceivedTimestampUtc { get; set; } = DateTime.UtcNow;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double SpeedKmH { get; set; }
    public double HeadingDegrees { get; set; } 
    public double AltitudeMeters { get; set; }

    public string LocationDescription { get; set; } = string.Empty; 
    public bool IsIgnitionOn { get; set; } = true;
    public bool IsMoving { get; set; } = false;
    public bool PanicButtonPressed { get; set; } = false;
    public bool EngineCutOffActive { get; set; } = false;

    public VehicleEngineTelemetry? EngineMetrics { get; set; }

    public List<TelemetryAlertEvent> Alerts { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public VehiclePositionFix() { }

    public VehiclePositionFix(
        int id,
        int companyId,
        int unitId,
        string unitEconomicNumber,
        string deviceId,
        double latitude,
        double longitude,
        double speedKmH,
        double headingDegrees = 0,
        string providerName = "SAMSARA",
        string locationDescription = "",
        bool isIgnitionOn = true)
    {
        Id = id;
        CompanyId = companyId;
        UnitId = unitId;
        UnitEconomicNumber = unitEconomicNumber;
        DeviceId = deviceId;
        Latitude = latitude;
        Longitude = longitude;
        SpeedKmH = speedKmH;
        HeadingDegrees = headingDegrees;
        ProviderName = providerName;
        LocationDescription = locationDescription;
        IsIgnitionOn = isIgnitionOn;
        IsMoving = speedKmH > 3.0;
        FixTimestampUtc = DateTime.UtcNow;
        ReceivedTimestampUtc = DateTime.UtcNow;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class VehicleEngineTelemetry : Entity<int>, IAuditableEntity
{
    public int VehiclePositionFixId { get; set; }
    public VehiclePositionFix PositionFix { get; set; } = null!;

    public double OdometerKm { get; set; } 
    public double FuelLevelPercent { get; set; } 
    public double FuelLevelLiters { get; set; } 
    public int EngineRpm { get; set; } 
    public double CoolantTemperatureCelsius { get; set; } 
    public double BatteryVoltage { get; set; } 
    public double EngineHours { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public VehicleEngineTelemetry() { }

    public VehicleEngineTelemetry(
        int id,
        int fixId,
        double odometerKm,
        double fuelLevelPercent,
        int engineRpm = 1400,
        double coolantTemp = 88.0,
        double batteryVoltage = 12.8)
    {
        Id = id;
        VehiclePositionFixId = fixId;
        OdometerKm = odometerKm;
        FuelLevelPercent = fuelLevelPercent;
        EngineRpm = engineRpm;
        CoolantTemperatureCelsius = coolantTemp;
        BatteryVoltage = batteryVoltage;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class Geofence : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public string GeofenceCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty; 
    public string GeofenceType { get; set; } = "CIRCULAR"; 
    public double CenterLatitude { get; set; }
    public double CenterLongitude { get; set; }
    public double RadiusMeters { get; set; } = 500.0; 
    public string? PolygonCoordinatesJson { get; set; } 
    public string Category { get; set; } = "PATIO_PROPIO"; 
    public double? SpeedLimitKmH { get; set; } = 20.0; 
    public bool AlertOnEntry { get; set; } = true;
    public bool AlertOnExit { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public Geofence() { }

    public Geofence(
        int id,
        int companyId,
        string geofenceCode,
        string name,
        double centerLatitude,
        double centerLongitude,
        double radiusMeters = 500.0,
        string category = "PATIO_PROPIO",
        double? speedLimitKmH = 20.0)
    {
        Id = id;
        CompanyId = companyId;
        GeofenceCode = geofenceCode;
        Name = name;
        CenterLatitude = centerLatitude;
        CenterLongitude = centerLongitude;
        RadiusMeters = radiusMeters;
        Category = category;
        SpeedLimitKmH = speedLimitKmH;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class TelemetryAlertEvent : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int? VehiclePositionFixId { get; set; }
    public int? GeofenceId { get; set; }
    public string? GeofenceName { get; set; }

    public string AlertType { get; set; } = "EXCESO_VELOCIDAD"; 
    public string Severity { get; set; } = "ADVERTENCIA"; 
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double SpeedKmH { get; set; }
    public string Message { get; set; } = string.Empty;

    public bool IsAcknowledged { get; set; } = false;
    public string? AcknowledgedBy { get; set; }
    public DateTime? AcknowledgedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public TelemetryAlertEvent() { }

    public TelemetryAlertEvent(
        int id,
        int companyId,
        int unitId,
        string unitEconomicNumber,
        string alertType,
        string severity,
        string message,
        double latitude,
        double longitude,
        double speedKmH,
        int? fixId = null,
        int? geofenceId = null,
        string? geofenceName = null)
    {
        Id = id;
        CompanyId = companyId;
        UnitId = unitId;
        UnitEconomicNumber = unitEconomicNumber;
        AlertType = alertType;
        Severity = severity;
        Message = message;
        Latitude = latitude;
        Longitude = longitude;
        SpeedKmH = speedKmH;
        VehiclePositionFixId = fixId;
        GeofenceId = geofenceId;
        GeofenceName = geofenceName;
        TimestampUtc = DateTime.UtcNow;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
