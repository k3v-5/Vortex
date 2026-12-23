using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum YardAccessType
{
    Entry = 1,
    Exit = 2
}

public enum YardVehicleType
{
    Tractor = 1,
    Trailer = 2,
    Dolly = 3,
    LoadedCombo = 4,
    HostlerShuntTruck = 5
}

public enum YardMovementStatus
{
    Requested = 1,
    Assigned = 2,
    InProgress = 3,
    Completed = 4,
    CancelledInFalse = 5
}

public enum YardParkingSlotStatus
{
    Available = 1,
    Occupied = 2,
    Reserved = 3,
    BlockedMaintenance = 4
}

public class YardFacility : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string YardCode { get; set; } = string.Empty;
    public string YardName { get; set; } = string.Empty;
    public int BaseLocationId { get; set; }
    public string BaseLocationName { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public int TotalSlotCapacity { get; set; }
    public int TotalDockBays { get; set; }
    public bool IsCrossDockFacility { get; set; }
    public bool IsActive { get; set; } = true;
    public string Address { get; set; } = string.Empty;
    public string SecurityContactPhone { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string YardSignatureSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardVehicleCheckIn : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardFacilityId { get; set; }
    public string GatePassFolio { get; set; } = string.Empty;
    public YardAccessType AccessType { get; set; } = YardAccessType.Entry;
    public YardVehicleType VehicleType { get; set; } = YardVehicleType.LoadedCombo;
    public string EconomicNumber { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public string Trailer1Number { get; set; } = string.Empty;
    public string Trailer2Number { get; set; } = string.Empty;
    public string DollyNumber { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string CarrierCompany { get; set; } = string.Empty;
    public DateTime EventDateTimeUtc { get; set; } = DateTime.UtcNow;
    public decimal OdometerKm { get; set; }
    public string SecuritySealNumber { get; set; } = string.Empty;
    public bool Inspection17PointsPassed { get; set; } = true;
    public bool HasCargoDiscrepancy { get; set; }
    public string GateGuardUser { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public string CheckInSignatureSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardShuntMovement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardFacilityId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public string MovementType { get; set; } = "Mover a Andén"; 
    public YardMovementStatus Status { get; set; } = YardMovementStatus.Requested;
    public string TargetEquipmentNumber { get; set; } = string.Empty;
    public string OriginNode { get; set; } = string.Empty; 
    public string DestinationNode { get; set; } = string.Empty; 
    public int HostlerDriverId { get; set; }
    public string HostlerDriverName { get; set; } = string.Empty;
    public string HostlerEconomicNumber { get; set; } = string.Empty;
    public DateTime RequestedTimeUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StartTimeUtc { get; set; }
    public DateTime? CompletedTimeUtc { get; set; }
    public int AssociatedTripId { get; set; }
    public int AssociatedCustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public bool IsFalseMove { get; set; }
    public string FalseMoveReason { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
    public string MovementSignatureSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardMovementTracking : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardShuntMovementId { get; set; }
    public int SettlementBatchId { get; set; }
    public DateTime TrackingDateUtc { get; set; } = DateTime.UtcNow;
    public string HandoverType { get; set; } = "Toma"; 
    public string UnitNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public decimal StartKm { get; set; }
    public decimal EndKm { get; set; }
    public decimal DistanceCoveredKm { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsPayableToOperator { get; set; } = true;
    public bool IsSettled { get; set; }
    public decimal SettlementRateAmount { get; set; }
    public string InternalComments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardParkingSlot : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardFacilityId { get; set; }
    public string BlockZone { get; set; } = "Bloque A";
    public int SlotNumber { get; set; }
    public string SlotName { get; set; } = string.Empty; 
    public bool IsDockBay { get; set; }
    public YardParkingSlotStatus Status { get; set; } = YardParkingSlotStatus.Available;
    public string OccupyingEquipmentNumber { get; set; } = string.Empty;
    public string OccupyingVin { get; set; } = string.Empty;
    public DateTime? OccupiedSinceUtc { get; set; }
    public string AssignedCustomerName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardDemurrageTariff : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardFacilityId { get; set; }
    public string TariffCode { get; set; } = string.Empty;
    public string ConceptDescription { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int FreeHoursAllowed { get; set; } = 4;
    public decimal RatePerHourAfterFreeTime { get; set; } = 350.00m;
    public string Currency { get; set; } = "MXN";
    public bool AutomaticBilling { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
