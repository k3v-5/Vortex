using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum RouteCategory
{
    Highway = 1,
    UrbanShuttle = 2,
    IndustrialStaff = 3,
    DedicatedClient = 4
}

public enum RouteBillingType
{
    PerKilometer = 1,
    PerTrip = 2,
    PerPassenger = 3,
    FlatRateCircuits = 4
}

public enum RouteExecutionStatus
{
    InTransit = 1,
    CompletedNormal = 2,
    CompletedWithDeviation = 3,
    TruncatedEmergency = 4
}

public class MasterRoute : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public int OriginLocationId { get; set; }
    public string OriginLocationName { get; set; } = string.Empty;
    public int DestinationLocationId { get; set; }
    public string DestinationLocationName { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public int TollBoothsCount { get; set; }
    public decimal EstimatedTollCostSingle { get; set; }
    public decimal EstimatedTollCostFull { get; set; }
    public RouteCategory RouteType { get; set; } = RouteCategory.Highway;
    public bool IsCriticalRoute { get; set; }
    public bool IsActive { get; set; } = true;
    public string ApprovedByUser { get; set; } = string.Empty;
    public DateTime? ApprovalDateUtc { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string AuditSignatureSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteLeg : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LegCode { get; set; } = string.Empty;
    public string LegName { get; set; } = string.Empty;
    public int OriginLocationId { get; set; }
    public string OriginLocationName { get; set; } = string.Empty;
    public int DestinationLocationId { get; set; }
    public string DestinationLocationName { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public int StandardTimeMinutes { get; set; }
    public int FullTimeMinutes { get; set; }
    public decimal SingleFuelEfficiencyKmpl { get; set; }
    public decimal FullFuelEfficiencyKmpl { get; set; }
    public bool IsCriticalLeg { get; set; }
    public bool IsAuthorized { get; set; } = true;
    public string RoadType { get; set; } = "Cuota"; 
    public int MaxSpeedLimitKmH { get; set; } = 95;
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteLegSequence : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MasterRouteId { get; set; }
    public int RouteLegId { get; set; }
    public int SequenceOrder { get; set; }
    public decimal CumulativeDistanceKm { get; set; }
    public int EstimatedLegDurationMinutes { get; set; }
    public bool IsMandatoryLeg { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ClientCommercialRoute : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MasterRouteId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string AgreementFolio { get; set; } = string.Empty;
    public RouteBillingType BillingType { get; set; } = RouteBillingType.PerKilometer;
    public decimal RatePerKm { get; set; }
    public decimal RatePerTrip { get; set; }
    public decimal RatePerPassenger { get; set; }
    public decimal AdditionalChargeAmount { get; set; }
    public DateTime EffectiveStartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime EffectiveEndDateUtc { get; set; } = DateTime.UtcNow.AddYears(1);
    public bool IsActive { get; set; } = true;
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteOperationalParameter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MasterRouteId { get; set; }
    public string ParameterType { get; set; } = "Seguridad"; 
    public string VehicleAssetType { get; set; } = "Tractocamión"; 
    public bool IsHazardousMaterialAllowed { get; set; }
    public int MaxAllowedStops { get; set; } = 5;
    public int GpsGeofenceRadiusMeters { get; set; } = 300;
    public bool AllowNightDriving { get; set; } = true;
    public int MandatoryCheckpointsCount { get; set; } = 2;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteLegExecutionLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripAssignmentId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public int RouteLegId { get; set; }
    public DateTime ActualStartTimeUtc { get; set; }
    public DateTime? ActualEndTimeUtc { get; set; }
    public decimal RecordedDistanceKm { get; set; }
    public decimal FuelConsumedLiters { get; set; }
    public decimal CalculatedEfficiencyKmpl { get; set; }
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public RouteExecutionStatus ExecutionStatus { get; set; } = RouteExecutionStatus.InTransit;
    public string DeviationReason { get; set; } = string.Empty;
    public string LogSignatureSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
