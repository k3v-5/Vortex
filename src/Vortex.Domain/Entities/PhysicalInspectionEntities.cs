using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum InspectionComponentCategory
{
    Brakes = 1,
    Steering = 2,
    Suspension = 3,
    FifthWheelCoupling = 4,
    TiresAndWheels = 5,
    LightingAndElectrical = 6,
    FrameAndBody = 7,
    AirSystemLeaks = 8,
    SafetyEquipment = 9
}

public enum InspectionDefectSeverity
{
    None = 0,
    MinorTypeB = 1,
    CriticalTypeA = 2 
}

public enum InspectionOverallResult
{
    Passed = 1,
    PassedWithObservations = 2,
    OutOfServiceRejected = 3
}

public class PhysicalInspectionFormat : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string FormatCode { get; set; } = string.Empty;
    public string FormatName { get; set; } = string.Empty;
    public string TargetVehicleType { get; set; } = string.Empty; 
    public int TotalChecklistPoints { get; set; } = 54; 
    public bool IsSctOfficialNom068 { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class Nom068PhysicalMechanicalInspection : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int InspectionFormatId { get; set; }
    public string InspectionFolio { get; set; } = string.Empty; 
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public int? Trailer1Id { get; set; }
    public string? Trailer1Number { get; set; }
    public int? Trailer2Id { get; set; }
    public string? Trailer2Number { get; set; }
    public int? DollyId { get; set; }
    public string? DollyNumber { get; set; }
    public int? OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int InspectorUserId { get; set; }
    public string InspectorName { get; set; } = string.Empty;
    public string SctVerificationCenterNumber { get; set; } = string.Empty;
    public string CertificateNumber { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public double OdometerKm { get; set; }
    public InspectionOverallResult OverallResult { get; set; } = InspectionOverallResult.Passed;
    public int CriticalDefectsCount { get; set; }
    public int MinorDefectsCount { get; set; }
    public bool CanCirculate { get; set; } = true;
    public DateTime ExpirationDateUtc { get; set; }
    public string SctStickerNumber { get; set; } = string.Empty;
    public string InspectionSignatureSha256 { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PhysicalInspectionChecklistItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PhysicalMechanicalInspectionId { get; set; }
    public InspectionComponentCategory Category { get; set; }
    public int ItemNumber { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string StandardSpecification { get; set; } = string.Empty;
    public bool IsCompliant { get; set; } = true;
    public InspectionDefectSeverity DefectSeverity { get; set; } = InspectionDefectSeverity.None;
    public string DefectDescription { get; set; } = string.Empty;
    public string CorrectiveActionTaken { get; set; } = string.Empty;
    public int? GeneratedWorkOrderId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreTripInspectionRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PreTripFolio { get; set; } = string.Empty; 
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int? SupervisorId { get; set; }
    public string SupervisorName { get; set; } = string.Empty;
    public int? AssignmentOrderId { get; set; }
    public DateTime InspectionDateTimeUtc { get; set; } = DateTime.UtcNow;
    public double OdometerKm { get; set; }
    public string TrafficLightStatus { get; set; } = "VERDE"; 
    public bool IsApprovedForDispatch { get; set; } = true;
    public bool RequiresImmediateShopWorkOrder { get; set; }
    public string PreTripSignatureSha256 { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreTripChecklistItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PreTripInspectionRecordId { get; set; }
    public int ActivitySequence { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public bool IsOk { get; set; } = true;
    public bool IsNotGoodNg { get; set; }
    public int? AssociatedWorkOrderId { get; set; }
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InspectionDamageEvidence : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PhysicalMechanicalInspectionId { get; set; }
    public string ComponentReference { get; set; } = string.Empty; 
    public int PositionNumber { get; set; }
    public string DamageType { get; set; } = string.Empty; 
    public string PhotoEvidenceUrl { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public bool IsCriticalEvidence { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
