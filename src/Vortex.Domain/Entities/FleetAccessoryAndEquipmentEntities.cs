using System;

using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum FleetAccessoryCategory
{
    Tractor = 1,
    TrailerBox = 2,
    CabinComputing = 3,
    TelephonyRadio = 4,
    SafetyInspection = 5,
    GeneralTools = 6
}

public enum FleetAccessoryStatus
{
    Active = 1,
    Maintenance = 2,
    Obsolete = 3,
    Discontinued = 4
}

public enum AccessoryAssignmentTargetType
{
    Tractor = 1,
    TrailerBox = 2,
    OperatorCustodian = 3,
    EmployeeCustodian = 4
}

public enum AccessoryPhysicalCondition
{
    Good = 1,
    Regular = 2,
    Damaged = 3,
    PendingCalibration = 4
}

public enum AccessoryAssignmentStatus
{
    Active = 1,
    InTransfer = 2,
    ReturnedToWarehouse = 3,
    Decommissioned = 4,
    ReportedLost = 5
}

public enum AccessoryTransferType
{
    InitialMounting = 1,
    InterUnitTransfer = 2,
    CustodianChange = 3,
    ReturnToWarehouse = 4,
    DamageDecommission = 5,
    LossTheftReport = 6
}

public class FleetAccessoryMaster
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public FleetAccessoryCategory Category { get; set; } = FleetAccessoryCategory.Tractor;
    public string FamilyClassification { get; set; } = string.Empty;
    public string SubClassification { get; set; } = string.Empty;
    public bool IsLightOrElectrical { get; set; }
    public string DefaultLocation { get; set; } = string.Empty;
    public int RequiredQuantityInspection { get; set; } = 1;
    public int InspectionOrder { get; set; } = 0;
    public bool IsMandatoryNom068 { get; set; }
    public bool IsMandatoryCtpat { get; set; }
    public decimal EstimatedValueMxn { get; set; }
    public string Observations { get; set; } = string.Empty;
    public FleetAccessoryStatus Status { get; set; } = FleetAccessoryStatus.Active;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleAccessoryAssignment
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public long AccessoryId { get; set; }
    public string AccessoryCode { get; set; } = string.Empty;
    public string AccessoryName { get; set; } = string.Empty;
    public AccessoryAssignmentTargetType TargetType { get; set; } = AccessoryAssignmentTargetType.Tractor;
    public long? VehicleUnitId { get; set; }
    public string VehicleEcoNumber { get; set; } = string.Empty;
    public long? OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public long? CustodianEmployeeId { get; set; }
    public string CustodianEmployeeName { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string BrandModel { get; set; } = string.Empty;
    public DateTime MountingDateUtc { get; set; } = DateTime.UtcNow;
    public decimal InstalledKilometers { get; set; }
    public AccessoryPhysicalCondition PhysicalCondition { get; set; } = AccessoryPhysicalCondition.Good;
    public decimal AssignedQuantity { get; set; } = 1;
    public decimal AcquisitionCostMxn { get; set; }
    public DateTime? WarrantyExpirationUtc { get; set; }
    public AccessoryAssignmentStatus Status { get; set; } = AccessoryAssignmentStatus.Active;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccessoryInspectionCompliance
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string InspectionFolio { get; set; } = string.Empty;
    public long VehicleUnitId { get; set; }
    public string VehicleEcoNumber { get; set; } = string.Empty;
    public string InspectionType { get; set; } = "PreTripInspection";
    public long AccessoryId { get; set; }
    public string AccessoryName { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
    public bool IsPresent { get; set; }
    public bool IsCalibratedOrCompliant { get; set; }
    public bool HasDocumentationInCab { get; set; }
    public string DiscrepancyReason { get; set; } = string.Empty;
    public long InspectorId { get; set; }
    public string InspectorName { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Compliant"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccessoryTransferLog
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public long AssignmentId { get; set; }
    public long AccessoryId { get; set; }
    public string AccessoryCode { get; set; } = string.Empty;
    public AccessoryTransferType TransferType { get; set; } = AccessoryTransferType.InterUnitTransfer;
    public AccessoryAssignmentTargetType OriginTargetType { get; set; }
    public string OriginIdentifier { get; set; } = string.Empty;
    public AccessoryAssignmentTargetType DestinationTargetType { get; set; }
    public string DestinationIdentifier { get; set; } = string.Empty;
    public string PreviousCustodianName { get; set; } = string.Empty;
    public string NewCustodianName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime TransferDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Completed";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccessoryAuditLog
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public long EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string AuditHash { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public string PerformedBy { get; set; } = "SYSTEM";
}

public class EquipmentAssignmentConfiguration
{
    public long Id { get; set; }
    public long CompanyId { get; set; }
    public long AssignmentId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public string ScheduleType { get; set; } = "DIARIO";
    public string ScheduleValue { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}


public class FleetAccessoryClassification : Entity<long>, IAuditableEntity, ISoftDeletable
{
    public long CompanyId { get; set; }
    public string ClassificationKind { get; set; } = "TIPO";
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
