using System;

namespace Vortex.Domain.Entities;

public class FleetTeamCrew
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TeamCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int TractorUnitId { get; set; }
    public string TractorUnitEconomicNumber { get; set; } = string.Empty;
    public int PrimaryOperatorId { get; set; }
    public string PrimaryOperatorName { get; set; } = string.Empty;
    public int? SecondaryOperatorId { get; set; }
    public string SecondaryOperatorName { get; set; } = string.Empty;
    public int? Trailer1Id { get; set; }
    public string Trailer1EconomicNumber { get; set; } = string.Empty;
    public int? Trailer2Id { get; set; }
    public string Trailer2EconomicNumber { get; set; } = string.Empty;
    public int? DollyId { get; set; }
    public string DollyEconomicNumber { get; set; } = string.Empty;
    public int? OperatingBaseId { get; set; }
    public string OperatingBaseName { get; set; } = string.Empty;
    public int? ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public bool IsMultipleTripsAllowed { get; set; } = true;
    public bool IsSpecializedHazmat { get; set; }
    public bool IsRefrigeratedCertified { get; set; }
    public string Status { get; set; } = "Activo"; 
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetUnitOperationalStatus
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#10B981";
    public bool RequiresReason { get; set; }
    public bool AllowsDispatch { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetUnitStatusTransition
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetUnitGroup
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OperatingBase { get; set; } = string.Empty;
    public string DedicatedClient { get; set; } = string.Empty;
    public int TotalUnits { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetUnitCategory
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AxleConfiguration { get; set; } = "6x4"; 
    public decimal MaxGrossWeightTon { get; set; }
    public bool AppliesToFleet { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetUnitCodeMapping
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InternalCode { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string SatVehicleCode { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "Vigente";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetForeignUnitTransfer
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public string UsDotNumber { get; set; } = string.Empty;
    public string McNumber { get; set; } = string.Empty;
    public string ForeignPlateState { get; set; } = "TX";
    public string ForeignPlateNumber { get; set; } = string.Empty;
    public string SctCrossBorderPermit { get; set; } = string.Empty;
    public string CarrierOwner { get; set; } = string.Empty;
    public string CrossBorderStatus { get; set; } = "Vigente"; 
    public DateTime? PermitExpirationDateUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetTeamShiftLog
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TeamId { get; set; }
    public int? TripId { get; set; }
    public int ActiveOperatorId { get; set; }
    public string ActiveOperatorName { get; set; } = string.Empty;
    public DateTime ShiftStartUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ShiftEndUtc { get; set; }
    public decimal DrivingHours { get; set; }
    public decimal OdometerStart { get; set; }
    public decimal OdometerEnd { get; set; }
    public string StartLocation { get; set; } = string.Empty;
    public string EndLocation { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetTeamLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Category { get; set; } = string.Empty; 
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExtraData { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
