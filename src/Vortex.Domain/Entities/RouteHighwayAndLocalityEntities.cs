using System;

namespace Vortex.Domain.Entities;

public enum HighwaySegmentStatus
{
    ACTIVO = 1,
    SUSPENDIDO = 2,
    EN_MANTENIMIENTO = 3,
    BLOQUEADO_RIESGO = 4,
    INACTIVO = 5
}

public enum HighwayMovementType
{
    CARGADO = 1,
    VACIO = 2,
    POSICIONAMIENTO = 3,
    RETORNO = 4,
    TRANSITO_ADUANAL = 5
}

public enum GeographicHubType
{
    TERMINAL = 1,
    PATIO = 2,
    CEDIS_CLIENTE = 3,
    GARITA_ADUANAL = 4,
    CASETA_PEAJE = 5,
    PARADOR_SEGURO = 6,
    BODEGA = 7
}

public class HighwaySegment
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SegmentCode { get; set; } = string.Empty;
    public string SegmentName { get; set; } = string.Empty;

    public int OriginLocalityId { get; set; }
    public string OriginLocalityName { get; set; } = string.Empty;
    public int DestinationLocalityId { get; set; }
    public string DestinationLocalityName { get; set; } = string.Empty;

    public decimal DistanceKm { get; set; }
    public decimal DistanceMiles { get; set; }
    public decimal StandardTransitHours { get; set; }
    public decimal FullTransitHours { get; set; }

    public decimal FuelEfficiencySingle { get; set; }
    public decimal FuelEfficiencyFull { get; set; }

    public bool IsCriticalRoute { get; set; }
    public bool IsEmptyReturn { get; set; }
    public bool AvoidTollBooths { get; set; }
    public string SctHighwayConfiguration { get; set; } = "T3S2R4";
    public bool IsHazmatCertified { get; set; }

    public string EncodedPolyline { get; set; } = string.Empty;
    public string HighwayGroup { get; set; } = "CORREDOR_CENTRO";
    public string TollBoothSummary { get; set; } = string.Empty;
    public decimal EstimatedTollCostMxn { get; set; }

    public HighwaySegmentStatus Status { get; set; } = HighwaySegmentStatus.ACTIVO;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteTrajectoryGeometry
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SegmentId { get; set; }
    public string TrajectoryName { get; set; } = string.Empty;
    public string RouteType { get; set; } = "P"; 

    public double OriginLat { get; set; }
    public double OriginLon { get; set; }
    public string OriginName { get; set; } = string.Empty;

    public double DestLat { get; set; }
    public double DestLon { get; set; }
    public string DestName { get; set; } = string.Empty;

    public decimal DistanceKm { get; set; }
    public string DurationFormatted { get; set; } = "00:00";
    public string EncodedWaypointsJson { get; set; } = "[]";

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

public class GeographicLocality
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LocalityCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public GeographicHubType HubType { get; set; } = GeographicHubType.TERMINAL;

    public string ContactPhone { get; set; } = string.Empty;
    public int? CountryId { get; set; }
    public string Observations { get; set; } = string.Empty;
    public bool HasOperatingGeofence { get; set; }
    public int GeofenceRadiusMeters { get; set; } = 500;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SegmentMovementClassification
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ClassificationCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public HighwayMovementType MovementType { get; set; } = HighwayMovementType.CARGADO;
    public decimal DriverPayRateMultiplier { get; set; } = 1.0m;
    public decimal FuelAllowanceFactor { get; set; } = 1.0m;

    public bool RequiresAuthorizedSecurityEscort { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

public class RouteMapCheckpoint
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SegmentId { get; set; }
    public string CheckpointName { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int RadiusMeters { get; set; } = 300;
    public string GeofenceCategory { get; set; } = "CHECKPOINT_PARADA_SEGURA";
    public bool IsMandatoryReport { get; set; } = true;
    public int MaxDwellTimeMinutes { get; set; } = 30;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

public class RoutePlanningLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AdditionalData { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
