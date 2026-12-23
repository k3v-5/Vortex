namespace Vortex.Domain.Entities;

public class SpecializedDispatchOrder
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int ServiceOrderId { get; set; }
    public string TripReference { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public string DispatchType { get; set; } = "ESTANDAR"; 
    public string Status { get; set; } = "PROGRAMADO"; 
    public int VehicleCount { get; set; } = 1;
    public int? CotizacionId { get; set; }
    public int? UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int? OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public DateTime DepartureDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ArrivalDateUtc { get; set; }
    public bool IsReverseLogistics { get; set; }
    public string AgreementCode { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ReturnTripOrder
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int OriginalServiceOrderId { get; set; }
    public string OriginalTripReference { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ReturnType { get; set; } = "MERCANCIA"; 
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public int InvertedSegmentsCount { get; set; } = 1;
    public decimal TotalDistanceKm { get; set; }
    public int? AgreementId { get; set; }
    public string AgreementNumber { get; set; } = string.Empty;
    public string ReturnStatus { get; set; } = "BORRADOR"; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public string AuthorizationCode { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SpecialRoute
{
    public int Id { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public int BaseOriginId { get; set; }
    public string BaseOriginName { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public decimal TotalKilometers { get; set; }
    public decimal EstimatedTollCost { get; set; }
    public decimal DefaultFuelEfficiencyBenchmark { get; set; } = 2.8m;
    public decimal ExtraDieselApprovedLiters { get; set; }
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<SpecialRouteSegment> Segments { get; set; } = new();
    public List<SpecialRouteFuelBenchmark> FuelBenchmarks { get; set; } = new();
}

public class SpecialRouteSegment
{
    public int Id { get; set; }
    public int SpecialRouteId { get; set; }
    public int SegmentOrder { get; set; } = 1;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public int TollBoothCount { get; set; }
    public decimal TollCost { get; set; }
    public decimal EstimatedHours { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public SpecialRoute? Route { get; set; }
}

public class SpecialRouteFuelBenchmark
{
    public int Id { get; set; }
    public int SpecialRouteId { get; set; }
    public string VehicleFamily { get; set; } = string.Empty; 
    public decimal StandardKmPerLiter { get; set; } = 2.5m;
    public decimal ExtraDieselApprovedLiters { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public SpecialRoute? Route { get; set; }
}

public class MyScaniaTelemetrySnapshot
{
    public int Id { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public decimal OdometerKm { get; set; }
    public decimal FuelLevelPercentage { get; set; }
    public decimal EngineHours { get; set; }
    public decimal TotalFuelConsumedLiters { get; set; }
    public int ActiveDtcFaultsCount { get; set; }
    public string LastKnownCoordinates { get; set; } = string.Empty; 
    public string SyncStatus { get; set; } = "SINCRONIZADO"; 
    public DateTime LastSignalUtc { get; set; } = DateTime.UtcNow;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitBaseReallocation
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int PreviousBaseId { get; set; }
    public string PreviousBaseName { get; set; } = string.Empty;
    public int TargetBaseId { get; set; }
    public string TargetBaseName { get; set; } = string.Empty;
    public DateTime ReallocationDateUtc { get; set; } = DateTime.UtcNow;
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "CONFIRMADO"; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitClientRetentionHold
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string DestinationFacility { get; set; } = string.Empty;
    public DateTime ArrivalAtFacilityUtc { get; set; } = DateTime.UtcNow;
    public decimal HoursOnSite { get; set; }
    public decimal MaxAllowedFreeHours { get; set; } = 12.0m;
    public bool HasDemurrageCharge { get; set; }
    public decimal DemurrageAmountEstimated { get; set; }
    public string ReleaseStatus { get; set; } = "RETENIDA"; 
    public bool SupervisorNotified { get; set; }
    public DateTime? ReleasedAtUtc { get; set; }
    public string ReleaseNotes { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitEquipmentRelation
{
    public int Id { get; set; }
    public int PrimaryUnitId { get; set; }
    public string PrimaryEconomicNumber { get; set; } = string.Empty;
    public int SecondaryUnitId { get; set; }
    public string SecondaryEconomicNumber { get; set; } = string.Empty;
    public string SecondaryType { get; set; } = "REMOLQUE"; 
    public string RelationshipType { get; set; } = "MANTENIMIENTO_PREVENTIVO"; 
    public bool IsActive { get; set; } = true;
    public DateTime CoupledDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DecoupledDateUtc { get; set; }
    public string DecoupledReason { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CarrierInstruction
{
    public int Id { get; set; }
    public int CarrierId { get; set; }
    public string CarrierName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string OperatingZones { get; set; } = string.Empty;
    public string InsurancePolicyNumber { get; set; } = string.Empty;
    public DateTime? InsuranceExpiryDate { get; set; }
    public bool HasGpsTrackingAgreement { get; set; } = true;
    public string SpecialInstructions { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
