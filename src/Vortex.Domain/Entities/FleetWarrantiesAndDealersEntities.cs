using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FleetOemWarrantyPolicy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PolicyFolio { get; set; } = string.Empty;
    public string OemManufacturer { get; set; } = string.Empty; 
    public string EquipmentType { get; set; } = string.Empty; 
    public string CoverageName { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime ExpirationDateUtc { get; set; }
    public int MaxKilometers { get; set; }
    public int MaxEngineHours { get; set; }
    public decimal LaborCoveragePercent { get; set; } 
    public decimal PartsCoveragePercent { get; set; } 
    public decimal DeductibleUsd { get; set; }
    public decimal DeductibleMxn { get; set; }
    public string Status { get; set; } = "ACTIVE"; 
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetWarrantyClaim : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ClaimFolio { get; set; } = string.Empty;
    public int PolicyId { get; set; }
    public string VehicleVin { get; set; } = string.Empty; 
    public string UnitNumber { get; set; } = string.Empty;
    public int OdometerKm { get; set; }
    public int EngineHours { get; set; }
    public int? DealerAgencyId { get; set; }
    public int? ServiceOrderId { get; set; }
    public DateTime FailureDateUtc { get; set; }
    public DateTime? ClaimSubmissionDateUtc { get; set; }
    public string TechnicalDiagnosis { get; set; } = string.Empty;
    public decimal ClaimedPartsAmountMxn { get; set; }
    public decimal ClaimedLaborAmountMxn { get; set; }
    public decimal TotalClaimedMxn { get; set; }
    public decimal ApprovedAmountMxn { get; set; }
    public string Status { get; set; } = "CLAIM_PENDING"; 
    public string? ApprovalRejectionNotes { get; set; }
    public string? CoreReturnTrackingNumber { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AuthorizedDealerAgency : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DealerCode { get; set; } = string.Empty;
    public string LegalBusinessName { get; set; } = string.Empty;
    public string TradeName { get; set; } = string.Empty;
    public string BrandOem { get; set; } = string.Empty; 
    public string StateProvince { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string FullAddress { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string EmergencyPhone247 { get; set; } = string.Empty;
    public string WarrantyEmail { get; set; } = string.Empty;
    public string ServiceManagerName { get; set; } = string.Empty;
    public int CreditDays { get; set; }
    public decimal CreditLimitMxn { get; set; }
    public string AgreementStatus { get; set; } = "ACTIVE"; 

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DealerServiceAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public int DealerAgencyId { get; set; }
    public string BrandOem { get; set; } = string.Empty;
    public decimal AgreedLaborHourlyRateMxn { get; set; }
    public decimal OriginalPartsDiscountPercent { get; set; } 
    public int RoadsideAssistanceSlaHours { get; set; } 
    public decimal TowingDiscountPercent { get; set; } 
    public int CreditDays { get; set; }
    public DateTime EffectiveStartDateUtc { get; set; }
    public DateTime EffectiveEndDateUtc { get; set; }
    public string Status { get; set; } = "ACTIVE"; 
    public string? TermsConditionsNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RecoveredWorkshopPart : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RecoveryFolio { get; set; } = string.Empty;
    public int? SourceServiceOrderId { get; set; }
    public string SourceUnitNumber { get; set; } = string.Empty;
    public string PartNumber { get; set; } = string.Empty;
    public string PartDescription { get; set; } = string.Empty;
    public string BrandManufacturer { get; set; } = string.Empty;
    public string ComponentCategory { get; set; } = string.Empty; 
    public string PhysicalCondition { get; set; } = "PENDING_INSPECTION"; 
    public DateTime RecoveryDateUtc { get; set; }
    public DateTime? InspectionDateUtc { get; set; }
    public string? QualityInspectorNotes { get; set; }
    public decimal RecoveryCostMxn { get; set; }
    public decimal EstimatedRefurbishedValueMxn { get; set; }
    public string Status { get; set; } = "IN_WORKSHOP"; 
    public string? WarehouseBinLocation { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleVinWarrantyAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string VehicleVin { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string UnitType { get; set; } = string.Empty; 
    public string BrandModel { get; set; } = string.Empty;
    public DateTime DeliveryDateUtc { get; set; }
    public DateTime WarrantyStartDateUtc { get; set; }
    public DateTime WarrantyEndDateUtc { get; set; }
    public int InitialWarrantyKm { get; set; }
    public bool ExtendedWarrantyCovered { get; set; }
    public int ActiveClaimsCount { get; set; }
    public decimal TotalRecoveredAmountMxn { get; set; }
    public string Status { get; set; } = "IN_WARRANTY"; 

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
