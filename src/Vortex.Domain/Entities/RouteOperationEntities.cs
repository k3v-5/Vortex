using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public class OperationalRoute
{
    public int Id { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public int OriginLocationId { get; set; }
    public string OriginLocationName { get; set; } = string.Empty;
    public int DestinationLocationId { get; set; }
    public string DestinationLocationName { get; set; } = string.Empty;

    public decimal DistanceKm { get; set; }
    public decimal EstimatedTransitHours { get; set; }
    public decimal StandardTollCost { get; set; }
    public decimal FullTollCost { get; set; }
    public string RouteType { get; set; } = "Highway"; 
    public string SctAuthorizedRouteCode { get; set; } = string.Empty; 

    public bool IsSecurityCorridor { get; set; }
    public bool HasDangerousMaterialsRestriction { get; set; }
    public string Status { get; set; } = "Active"; 
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }

    public string? DigitalSealSha256 { get; set; }

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<RouteSubSegment> SubSegments { get; set; } = new List<RouteSubSegment>();
    public virtual ICollection<RouteCheckpoint> Checkpoints { get; set; } = new List<RouteCheckpoint>();
    public virtual ICollection<RouteGeofence> Geofences { get; set; } = new List<RouteGeofence>();
    public virtual ICollection<RouteTransitTimeMatrix> TransitTimeMatrices { get; set; } = new List<RouteTransitTimeMatrix>();
    public virtual ICollection<RouteSafetyRestriction> SafetyRestrictions { get; set; } = new List<RouteSafetyRestriction>();
}

public class RouteSubSegment
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public virtual OperationalRoute? Route { get; set; }

    public int SequenceOrder { get; set; }
    public string SegmentCode { get; set; } = string.Empty;
    public string OriginPointName { get; set; } = string.Empty;
    public string DestinationPointName { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public string RoadType { get; set; } = "Cuota"; 
    public bool HasTollPlaza { get; set; }
    public decimal TollCost { get; set; }
    public string HighwayName { get; set; } = string.Empty; 
    public string ConcessionaireName { get; set; } = string.Empty;
    public decimal MaxAllowedSpeedKmH { get; set; } = 90.0m;

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteCheckpoint
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public virtual OperationalRoute? Route { get; set; }

    public string CheckpointCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CheckpointType { get; set; } = "TollPlaza"; 
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int SequenceOrder { get; set; }
    public bool IsMandatoryStop { get; set; }
    public int MaxAllowedStayMinutes { get; set; } = 30;

    public bool HasArmedSecurityGuard { get; set; }
    public bool HasCctvSurveillance { get; set; }
    public bool HasFuelStation { get; set; }
    public bool HasSafeParking { get; set; }
    public string TagIaveIdentifier { get; set; } = string.Empty;

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteGeofence
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public virtual OperationalRoute? Route { get; set; }

    public string GeofenceCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string GeofenceType { get; set; } = "CorridorBuffer"; 
    public double CenterLatitude { get; set; }
    public double CenterLongitude { get; set; }
    public int RadiusMeters { get; set; } = 500;
    public string PolygonCoordinatesGeoJson { get; set; } = string.Empty;
    public int MaxAllowedDeviationMeters { get; set; } = 1000;
    public string ActionOnDeviation { get; set; } = "LogWarning"; 
    public bool IsActive { get; set; } = true;

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteTransitTimeMatrix
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public virtual OperationalRoute? Route { get; set; }

    public string VehicleConfigurationType { get; set; } = "SingleTrailerTracto"; 
    public string CargoType { get; set; } = "GeneralCargo"; 
    public decimal MinTransitHours { get; set; }
    public decimal MaxTransitHours { get; set; }
    public decimal MaxSpeedHighwayKmH { get; set; } = 90.0m;
    public decimal MaxSpeedUrbanKmH { get; set; } = 50.0m;
    public decimal MaxContinuousDrivingHours { get; set; } = 5.0m; 
    public int MandatoryRestMinutes { get; set; } = 30;
    public bool NightDrivingAllowed { get; set; } = true;
    public string RestrictedHoursStart { get; set; } = "22:00";
    public string RestrictedHoursEnd { get; set; } = "05:00";
    public bool IsActive { get; set; } = true;

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteSafetyRestriction
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public virtual OperationalRoute? Route { get; set; }

    public string RestrictionCode { get; set; } = string.Empty;
    public string RestrictionType { get; set; } = "HighTheftSegment"; 
    public string SeverityLevel { get; set; } = "Warning"; 
    public string Description { get; set; } = string.Empty;
    public bool RequiresSecurityEscort { get; set; }
    public bool RequiresArmedConvoy { get; set; }
    public DateTime? ValidFromUtc { get; set; }
    public DateTime? ValidToUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
