using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TireRfidTagPairing : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TireAssetId { get; set; }
    public string TireCode { get; set; } = string.Empty; 
    public string RfidTagEpcHex { get; set; } = string.Empty; 
    public string RfidFrequencyBand { get; set; } = "UHF_915_MHZ"; 
    public string ProtocolStandard { get; set; } = "ISO_18000_6C_GEN2";
    public DateTime PairingDateUtc { get; set; } = DateTime.UtcNow;
    public string PairedByTechnician { get; set; } = "SYSTEM";
    public bool IsActiveTag { get; set; } = true;

    public DateTime? LastScannedDateUtc { get; set; }
    public string? LastScannedLocation { get; set; } 
    public decimal? LastScannedRssiSignalDbm { get; set; } 
    public string? LastScannedVehicleEconomicNumber { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireDismountAndScrapRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string DismountFolio { get; set; } = string.Empty; 
    public int TireAssetId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string PositionCode { get; set; } = string.Empty; 
    public int AxleNumber { get; set; }

    public DateTime DismountDateUtc { get; set; } = DateTime.UtcNow;
    public int DismountOdometerKm { get; set; }
    public decimal DismountTreadDepthMm { get; set; }
    public string DismountReason { get; set; } = "DESGASTE_LIMITE"; 
    public string DismountedByTechnician { get; set; } = string.Empty;

    public string DispositionDestination { get; set; } = "ENVIO_A_RENOVADO"; 
    public string? ScrapAuthorizationSupervisor { get; set; }
    public string? ScrapDisposalCertificateFolio { get; set; } 
    public decimal? ScrapSalvageCreditAmount { get; set; }
    public string? DiagnosticNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireAxleWearAnalysis : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AnalysisFolio { get; set; } = string.Empty; 
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int AxleNumber { get; set; } 
    public string AxleType { get; set; } = "DIRECCIONAL"; 
    public int UnitOdometerKm { get; set; }
    public DateTime AnalysisDateUtc { get; set; } = DateTime.UtcNow;
    public string EvaluatedBySpecialist { get; set; } = string.Empty;

    public string LeftTireCode { get; set; } = string.Empty;
    public decimal LeftOuterMm { get; set; }
    public decimal LeftCenterMm { get; set; }
    public decimal LeftInnerMm { get; set; }

    public string RightTireCode { get; set; } = string.Empty;
    public decimal RightOuterMm { get; set; }
    public decimal RightCenterMm { get; set; }
    public decimal RightInnerMm { get; set; }

    public decimal LeftWearDeltaMm { get; set; } 
    public decimal RightWearDeltaMm { get; set; } 
    public decimal CrossAxleDeltaMm { get; set; } 

    public string MechanicalDiagnostic { get; set; } = "DESGASTE_UNIFORME"; 
    public string RecommendedAction { get; set; } = "NINGUNA_CONTINUAR"; 
    public int? CorrectiveWorkOrderId { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireCasingRetreadEvaluation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string EvaluationFolio { get; set; } = string.Empty; 
    public int TireAssetId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string DotSerialNumber { get; set; } = string.Empty;
    public int AccumulatedRetreadCycles { get; set; } 

    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string PlantInspectorName { get; set; } = string.Empty;
    public string RetreadPlantName { get; set; } = "Bandag / Bridgestone Retread Plant";

    public bool IsCrownAreaIntact { get; set; } = true;
    public bool IsSidewallCleanNoCuts { get; set; } = true;
    public bool IsBeadAreaFreeOfDamage { get; set; } = true;
    public bool IsInnerLinerHermetic { get; set; } = true;
    public bool ShearographySteelCordApproved { get; set; } = true; 

    public string EvaluationVerdict { get; set; } = "APROBADO_PARA_RENOVADO"; 
    public string? AppliedTreadModelTarget { get; set; } 
    public decimal EstimatedCasingSalvageValue { get; set; } = 800.00m;
    public string? TechnicalComments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireConditionCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ConditionCode { get; set; } = string.Empty; 
    public string ConditionName { get; set; } = string.Empty; 
    public bool IsUsableInOperation { get; set; } = true;
    public bool RequiresRetreadProcessing { get; set; } = false;
    public bool IsScrapFinalState { get; set; } = false;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireSizeSpecificationCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string SizeCode { get; set; } = string.Empty; 
    public int NominalWidthMm { get; set; } = 295;
    public int AspectRatioPercentage { get; set; } = 75;
    public decimal RimDiameterInches { get; set; } = 22.5m;
    public string ConstructionType { get; set; } = "RADIAL"; 
    public int LoadIndexSingleKg { get; set; } = 3000; 
    public int LoadIndexDualKg { get; set; } = 2725; 
    public string SpeedRating { get; set; } = "L (120 km/h)";
    public string RecommendedRimType { get; set; } = "22.5 x 8.25 Acero o Aluminio";
    public bool IsSmartWayStandardSize { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireDamageTypeCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string DamageCode { get; set; } = string.Empty; 
    public string DamageName { get; set; } = string.Empty;
    public string TireZoneAffected { get; set; } = "BANDA_RODAMIENTO"; 
    public string SeverityGrade { get; set; } = "CRITICA"; 
    public bool RequiresImmediateDismount { get; set; } = true;
    public bool InvalidatesCasingForRetread { get; set; } = true;
    public string StandardReferenceTmc { get; set; } = "TMC RP 216 Section 4.2";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireBrandModelCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string BrandName { get; set; } = string.Empty; 
    public string ModelName { get; set; } = string.Empty; 
    public string TargetAxleApplication { get; set; } = "TRACCION"; 
    public decimal OriginalTreadDepthMm { get; set; } = 22.0m;
    public int EstimatedLifespanOriginalKm { get; set; } = 180000;
    public bool IsEpaSmartWayVerified { get; set; } = true;
    public string CountryOfOrigin { get; set; } = "USA / México";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
