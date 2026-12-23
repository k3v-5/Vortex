using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TerminalSpotType
{
    GeneralParking = 1,
    TractorOnly = 2,
    TrailerOnly = 3,
    ContainerChassis = 4,
    Bobtail = 5,
    StagingDock = 6,
    MaintenanceBay = 7,
    WashBay = 8
}

public enum TerminalSpotOccupancyStatus
{
    Available = 1,
    Occupied = 2,
    Reserved = 3,
    BlockedMaintenance = 4
}

public enum TerminalGateEventType
{
    GateIn = 1,
    GateOut = 2
}

public enum TerminalGateInspectionStatus
{
    Pending = 1,
    Passed = 2,
    PassedWithMinorDefects = 3,
    RejectedSafetyHazard = 4
}

public enum TerminalMovementStatus
{
    Requested = 1,
    Assigned = 2,
    InProgress = 3,
    Completed = 4,
    Cancelled = 5
}

public enum TerminalMovementType
{
    Repositioning = 1,
    CrossDockStaging = 2,
    WashBayTransfer = 3,
    ShopMaintenanceTransfer = 4,
    OutboundStaging = 5
}

public class TerminalYardFacility : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LocationAddress { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int TotalSpotsCapacity { get; set; }
    public bool IsGroupingYard { get; set; }
    public bool ShowInDriverApp { get; set; }
    public bool IsActive { get; set; } = true;
    public string OperatingHours { get; set; } = "24/7";
    public string ManagerContact { get; set; } = string.Empty;

    public virtual ICollection<TerminalYardParkingSpot> ParkingSpots { get; set; } = new List<TerminalYardParkingSpot>();
    public virtual ICollection<TerminalYardGateEvent> GateAccessEvents { get; set; } = new List<TerminalYardGateEvent>();
    public virtual ICollection<TerminalYardSpottingMovement> SpottingMovements { get; set; } = new List<TerminalYardSpottingMovement>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TerminalYardParkingSpot : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardFacilityId { get; set; }
    public virtual TerminalYardFacility? YardFacility { get; set; }

    public int SpotNumber { get; set; }
    public string SpotName { get; set; } = string.Empty;
    public string BlockZone { get; set; } = "A";
    public TerminalSpotType SpotType { get; set; } = TerminalSpotType.GeneralParking;
    public TerminalSpotOccupancyStatus OccupancyStatus { get; set; } = TerminalSpotOccupancyStatus.Available;

    public string? OccupyingUnitNumber { get; set; }
    public string? OccupyingVinOrSerial { get; set; }
    public string? OccupyingTrailerNumber { get; set; }
    public DateTime? OccupiedSinceUtc { get; set; }
    public string? LastMovementFolio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TerminalYardGateEvent : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardFacilityId { get; set; }
    public virtual TerminalYardFacility? YardFacility { get; set; }

    public string Folio { get; set; } = string.Empty; 
    public TerminalGateEventType EventType { get; set; } = TerminalGateEventType.GateIn;
    public DateTime AccessTimestampUtc { get; set; } = DateTime.UtcNow;

    public string TractorUnitNumber { get; set; } = string.Empty;
    public string TractorPlates { get; set; } = string.Empty;
    public string? TrailerNumber { get; set; }
    public string? ContainerNumber { get; set; }
    public string? SealNumber { get; set; }
    public string? SecondarySealNumber { get; set; }

    public string DriverName { get; set; } = string.Empty;
    public string DriverLicense { get; set; } = string.Empty;
    public string CarrierName { get; set; } = string.Empty;

    public string? DispatchOrderFolio { get; set; }
    public string? CustomerName { get; set; }
    public string? OriginOrDestination { get; set; }

    public TerminalGateInspectionStatus InspectionStatus { get; set; } = TerminalGateInspectionStatus.Passed;
    public string? RejectionReason { get; set; }
    public string SecurityGuardUsername { get; set; } = string.Empty;
    public int? AssignedParkingSpotId { get; set; }
    public virtual TerminalYardParkingSpot? AssignedParkingSpot { get; set; }

    public string? DigitalSignatureHash { get; set; }
    public string? Observations { get; set; }

    public virtual ICollection<TerminalYardInspectionChecklist> InspectionChecklistItems { get; set; } = new List<TerminalYardInspectionChecklist>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TerminalYardSpottingMovement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardFacilityId { get; set; }
    public virtual TerminalYardFacility? YardFacility { get; set; }

    public string Folio { get; set; } = string.Empty; 
    public TerminalMovementType MovementType { get; set; } = TerminalMovementType.Repositioning;
    public TerminalMovementStatus Status { get; set; } = TerminalMovementStatus.Requested;

    public string UnitOrTrailerIdentifier { get; set; } = string.Empty;
    public int? SourceSpotId { get; set; }
    public virtual TerminalYardParkingSpot? SourceSpot { get; set; }
    public int? TargetSpotId { get; set; }
    public virtual TerminalYardParkingSpot? TargetSpot { get; set; }

    public int? HostlerOperatorId { get; set; }
    public string HostlerOperatorName { get; set; } = string.Empty;
    public string? SpotterTruckUnitNumber { get; set; }

    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    public decimal? InitialOdometer { get; set; }
    public decimal? FinalOdometer { get; set; }
    public decimal SpottingFeeAmount { get; set; }
    public bool IsBilled { get; set; }
    public string? BillingInvoiceFolio { get; set; }
    public string? DispatchOrderFolio { get; set; }
    public string? Observations { get; set; }

    public virtual ICollection<TerminalYardOperationExpense> OperationExpenses { get; set; } = new List<TerminalYardOperationExpense>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TerminalYardOperationExpense : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardSpottingMovementId { get; set; }
    public virtual TerminalYardSpottingMovement? YardSpottingMovement { get; set; }

    public string ExpenseType { get; set; } = "ManiobraExtra";
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string? AuthorizedBy { get; set; }
    public string? ReceiptOrTicketNumber { get; set; }
    public string? ExpenseDescription { get; set; }
    public bool IsReimbursed { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TerminalYardInspectionChecklist : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardGateAccessEventId { get; set; }
    public virtual TerminalYardGateEvent? YardGateAccessEvent { get; set; }

    public string SectionName { get; set; } = "Documentacion";
    public string ItemName { get; set; } = string.Empty;
    public bool IsCompliant { get; set; } = true;
    public string SeverityLevel { get; set; } = "Minor";
    public string? InspectorNotes { get; set; }
    public string? EvidencePhotoUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public record TerminalYardLookupItem(
    int Id,
    string Code,
    string Description,
    string Status,
    string ExtraInfo
);
