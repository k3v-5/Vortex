using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TripInTransitModification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TripAssignmentId { get; set; } 
    public string WaybillNumber { get; set; } = string.Empty; 
    public int? OrderId { get; set; } 

    public int? PreviousTractorId { get; set; }
    public string PreviousTractorCode { get; set; } = string.Empty;
    public int? PreviousTrailerId { get; set; }
    public string PreviousTrailerCode { get; set; } = string.Empty;
    public int? PreviousSecondaryTrailerId { get; set; }
    public string? PreviousSecondaryTrailerCode { get; set; }
    public int? PreviousOperatorId { get; set; }
    public string PreviousOperatorName { get; set; } = string.Empty;
    public int? PreviousRouteId { get; set; }
    public string PreviousRouteName { get; set; } = string.Empty;

    public int? NewTractorId { get; set; }
    public string NewTractorCode { get; set; } = string.Empty;
    public int? NewTrailerId { get; set; }
    public string NewTrailerCode { get; set; } = string.Empty;
    public int? NewSecondaryTrailerId { get; set; }
    public string? NewSecondaryTrailerCode { get; set; }
    public int? NewOperatorId { get; set; }
    public string NewOperatorName { get; set; } = string.Empty;
    public int? NewRouteId { get; set; }
    public string NewRouteName { get; set; } = string.Empty;

    public string ModificationType { get; set; } = "TRACTOR_SWAP"; 
    public string Reason { get; set; } = string.Empty;
    public string OperationalStatus { get; set; } = "EN_TRANSITO"; 
    public bool RequiresSupervisorAuthorization { get; set; } = true;
    public bool IsAuthorized { get; set; } = false;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizationTimestampUtc { get; set; }
    public string? RejectionReason { get; set; }

    public string AuditDigestSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripScheduleAdjustment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TripAssignmentId { get; set; }
    public int? TripLogId { get; set; } 
    public int? SegmentId { get; set; } 
    public string WaybillNumber { get; set; } = string.Empty;

    public string ScheduleEventType { get; set; } = "REAL_DEPARTURE"; 

    public DateTime? OriginalDateTimeUtc { get; set; }
    public DateTime AdjustedDateTimeUtc { get; set; }
    public decimal DeviationHours { get; set; }

    public string AdjustmentLocationType { get; set; } = "IN_TRANSIT"; 
    public string Justification { get; set; } = string.Empty;
    public string DelayReasonCode { get; set; } = "TRAFFIC"; 
    public bool ClientNotified { get; set; } = false;
    public string? ClientNotificationMethod { get; set; } 

    public bool IsCancelledArrival { get; set; } = false;
    public string? CancellationReason { get; set; }
    public string AuditDigestSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripRequiredSupply : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? ProductId { get; set; } 
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal DefaultRequiredQuantity { get; set; } = 1.0m;
    public string UnitOfMeasure { get; set; } = "PZA"; 
    public string ItemCategory { get; set; } = "SECURITY_SEAL"; 
    public bool RequiresSerialNumberAudit { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripSupplyDispersion : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TripAssignmentId { get; set; }
    public string WaybillNumber { get; set; } = string.Empty;
    public int RequiredSupplyId { get; set; }
    public string SupplyName { get; set; } = string.Empty;
    public decimal DispersedQuantity { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public string? SerialNumbersOrTags { get; set; } 

    public int? DispersedToOperatorId { get; set; }
    public string? DispersedToOperatorName { get; set; }
    public int? DispersedToSubcontractorVendorId { get; set; }
    public string? SubcontractorVendorName { get; set; }

    public string DispersionStatus { get; set; } = "DISPERSED"; 
    public DateTime DispersionDateUtc { get; set; } = DateTime.UtcNow;
    public string DispersedBy { get; set; } = string.Empty;
    public string? AuditNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripMovementType : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string MovementCode { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public decimal OperatorRateAmount { get; set; } = 0.0m;
    public bool IsLoaded { get; set; } = true;
    public bool RequiresCustomerOrder { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripEmptyConcept : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsPayableToDriver { get; set; } = true;
    public bool IsBillableToCustomer { get; set; } = false;
    public decimal DefaultRate { get; set; } = 0.0m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripInTransitAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TripAssignmentId { get; set; }
    public string WaybillNumber { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string? PreviousValue { get; set; }
    public string? NewValue { get; set; }
    public string ActionType { get; set; } = "MODIFICATION"; 
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public string Comments { get; set; } = string.Empty;
    public string IntegrityHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
