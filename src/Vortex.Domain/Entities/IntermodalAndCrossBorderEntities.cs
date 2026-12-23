using System;

namespace Vortex.Domain.Entities;

public enum ContainerSizeType
{
    DRY_20FT,
    DRY_40FT,
    DRY_40HC,
    DRY_53FT,
    REEFER_40FT,
    REEFER_53FT,
    TANK_ISO_20FT,
    OPEN_TOP_40FT
}

public enum ForeignBoxMovementType
{
    COLOCACION,
    RECOLECCION,
    CRUCE,
    INTERCAMBIO_BODEGA,
    DEVOLUCION_VACIO,
    TRANSITO_FRONTERIZO
}

public enum TeamDriverSplitType
{
    EQUAL_50_50,
    LEAD_60_40,
    LEAD_70_30,
    MILEAGE_BASED,
    FIXED_PER_DIEM
}

public class IntermodalContainer
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ContainerNumber { get; set; } = string.Empty; 
    public ContainerSizeType SizeType { get; set; } = ContainerSizeType.DRY_40HC;
    public string ShippingLine { get; set; } = string.Empty; 
    public string OwnerOrLessor { get; set; } = string.Empty;
    public decimal TareWeightKg { get; set; }
    public decimal MaxPayloadKg { get; set; }
    public string? SealNumber { get; set; }
    public string? CustomsDeclarationNumber { get; set; } 
    public string CurrentLocationOrHub { get; set; } = string.Empty;
    public string Status { get; set; } = "IN_YARD"; 
    public bool IsDamaged { get; set; }
    public string? DamageNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ForeignUnitInterchange
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string ForeignCarrierLine { get; set; } = string.Empty; 
    public string ForeignPlateNumber { get; set; } = string.Empty;
    public string PlateState { get; set; } = "TX";
    public string UnitType { get; set; } = "DRY_VAN_53"; 
    public string VinNumber { get; set; } = string.Empty;
    public string InterchangeStatus { get; set; } = "AUTHORIZED"; 
    public DateTime? DotInspectionDateUtc { get; set; }
    public DateTime? SctAuthorizationDateUtc { get; set; }
    public bool HasGpsTracking { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ForeignBoxMovement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty; 
    public int ForeignUnitId { get; set; }
    public string BoxEconomicNumber { get; set; } = string.Empty;
    public string ForeignCarrierLine { get; set; } = string.Empty;
    public ForeignBoxMovementType MovementType { get; set; } = ForeignBoxMovementType.COLOCACION;
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public int? TripAssignmentId { get; set; }
    public string? TripFolio { get; set; }
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string SubCustomer { get; set; } = string.Empty;
    public string DestinationWarehouse { get; set; } = string.Empty;
    public string? TransferCarrierName { get; set; } 
    public DateTime? BorderCrossingDateUtc { get; set; }
    public bool PendingCustomsClearance { get; set; }
    public bool PendingDataSubmission { get; set; }
    public decimal MovementCostMxn { get; set; }
    public decimal MovementCostUsd { get; set; }
    public string Status { get; set; } = "COMPLETED"; 
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TeamDriverCrew
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TeamCode { get; set; } = string.Empty; 
    public string TeamName { get; set; } = string.Empty;
    public int PrimaryDriverEmployeeId { get; set; }
    public string PrimaryDriverName { get; set; } = string.Empty;
    public int SecondaryDriverEmployeeId { get; set; }
    public string SecondaryDriverName { get; set; } = string.Empty;
    public string AssignedTractorEconomicNumber { get; set; } = string.Empty;
    public TeamDriverSplitType SplitType { get; set; } = TeamDriverSplitType.EQUAL_50_50;
    public decimal PrimaryDriverSplitPercentage { get; set; } = 50.0m;
    public decimal SecondaryDriverSplitPercentage { get; set; } = 50.0m;
    public decimal BonusPerMileRate { get; set; }
    public bool IsCertifiedHazmat { get; set; }
    public bool IsCertifiedFastC_TPAT { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EffectiveStartDateUtc { get; set; }
    public DateTime? EffectiveEndDateUtc { get; set; }
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DollyTrailerLink
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ConfigurationCode { get; set; } = string.Empty; 
    public string DollyEconomicNumber { get; set; } = string.Empty;
    public string LeadTrailerEconomicNumber { get; set; } = string.Empty; 
    public string RearTrailerEconomicNumber { get; set; } = string.Empty; 
    public string SctFullPermitFolio { get; set; } = string.Empty;
    public DateTime SctPermitValidityDateUtc { get; set; }
    public decimal TotalCombinationWeightTons { get; set; }
    public decimal TotalCombinationLengthMeters { get; set; }
    public bool HasAutomaticBrakingAbs { get; set; } = true;
    public bool HasElectronicStabilityControl { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IntermodalLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LookupType { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string MetadataJson { get; set; } = "{}";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
