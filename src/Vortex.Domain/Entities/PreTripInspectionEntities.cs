using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PreTripVehicleInspection : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string InspectionFolio { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int? Trailer1Id { get; set; }
    public string? Trailer1EconomicNumber { get; set; }
    public int? DollyId { get; set; }
    public string? DollyEconomicNumber { get; set; }
    public int? Trailer2Id { get; set; }
    public string? Trailer2EconomicNumber { get; set; }
    public int DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public int InspectorId { get; set; }
    public string InspectorFullName { get; set; } = string.Empty;
    public string InspectionYardCode { get; set; } = "PATIO-CENTRAL";
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public decimal OdometerKm { get; set; }
    public string OverallStatusLamp { get; set; } = "VERDE_LIBERADO"; 
    public bool DispatchReleaseApproved { get; set; } = true;
    public string? DispatchBlockedReason { get; set; }
    public bool RequiresWorkOrder { get; set; }
    public string? GeneratedWorkOrderFolio { get; set; }
    public DateTime ExpirationDateUtc { get; set; } = DateTime.UtcNow.AddHours(24);
    public string? InspectorDigitalSignature { get; set; }
    public string? DriverDigitalSignature { get; set; }
    public string? Notes { get; set; }

    public ICollection<PreTripInspectionItem> Items { get; set; } = new List<PreTripInspectionItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreTripInspectionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PreTripInspectionId { get; set; }
    public PreTripVehicleInspection? PreTripInspection { get; set; }
    public string SystemCategory { get; set; } = string.Empty; 
    public string ItemCode { get; set; } = string.Empty;
    public string ItemDescription { get; set; } = string.Empty;
    public bool IsApproved { get; set; } = true; 
    public string Severity { get; set; } = "NINGUNA"; 
    public string? DefectDescription { get; set; }
    public string? CorrectiveActionRequired { get; set; }
    public int? WorkOrderId { get; set; }
    public int OrderIndex { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class Security17PointInspection : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string SecurityInspectionFolio { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string InspectorName { get; set; } = string.Empty;
    public string SecuritySealNumber { get; set; } = string.Empty;
    public bool SecuritySealIntact { get; set; } = true;
    public bool FrontBumperOk { get; set; } = true;
    public bool EngineCompartmentOk { get; set; } = true;
    public bool TiresRimsOk { get; set; } = true;
    public bool FloorUnderbodyOk { get; set; } = true;
    public bool FuelTanksOk { get; set; } = true;
    public bool CabInteriorOk { get; set; } = true;
    public bool DoorsLocksMechanismsOk { get; set; } = true;
    public bool FifthWheelOk { get; set; } = true;
    public bool FrontWallOk { get; set; } = true;
    public bool LeftSideOk { get; set; } = true;
    public bool RightSideOk { get; set; } = true;
    public bool RoofOk { get; set; } = true;
    public bool InsideFloorOk { get; set; } = true;
    public bool InsideCeilingOk { get; set; } = true;
    public bool InsideWallsOk { get; set; } = true;
    public bool KingPinOk { get; set; } = true;
    public bool HiddenCompartmentsDetected { get; set; } = false;
    public bool All17PointsPassed { get; set; } = true;
    public string? SealPhotoEvidenceUrl { get; set; }
    public string InspectionVerdict { get; set; } = "LIBERADA_EXPORTACION"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SafetyChecklistTemplate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TemplateCode { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
    public string VehicleType { get; set; } = "TRACTOCAMION"; 
    public string Version { get; set; } = "v1.0";
    public bool IsActive { get; set; } = true;
    public int TotalCheckpoints { get; set; }
    public int MandatoryCheckpoints { get; set; }
    public string TemplateSchemaJson { get; set; } = "[]";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalSafetyChecklist : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ChecklistFolio { get; set; } = string.Empty;
    public int TemplateId { get; set; }
    public SafetyChecklistTemplate? Template { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public DateTime ExecutionDateUtc { get; set; } = DateTime.UtcNow;
    public int PassedCheckpoints { get; set; }
    public int FailedCheckpoints { get; set; }
    public decimal ComplianceScore { get; set; }
    public string ResultStatus { get; set; } = "APROBADO"; 
    public string? InspectorSignature { get; set; }
    public string? DriverSignature { get; set; }
    public string ResponsesJson { get; set; } = "[]";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleSafetyEquipmentCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EquipmentCode { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; 
    public bool IsMandatoryForDispatch { get; set; } = true;
    public int StandardQuantityRequired { get; set; } = 1;
    public bool RequiresExpirationDate { get; set; }
    public string NormativeReference { get; set; } = "Físico-Mecánica-SCT";
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
