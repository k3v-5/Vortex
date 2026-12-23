using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FixedAsset : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AssetCode { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public string AssetType { get; set; } = "TRACTOCAMION"; 

    public DateTime AcquisitionDateUtc { get; set; }
    public decimal OriginalAcquisitionCost { get; set; } 
    public decimal ResidualValue { get; set; } 
    public decimal AnnualDepreciationRate { get; set; } 
    public string DepreciationMethod { get; set; } = "LINEA_RECTA";
    public decimal AccumulatedDepreciation { get; set; }
    public decimal CurrentBookValue { get; set; } 
    public int UsefulLifeMonths { get; set; } 
    public int DepreciatedMonths { get; set; } 

    public string SerialOrVin { get; set; } = string.Empty;
    public int? AssociatedUnitId { get; set; }
    public string AssociatedUnitNumber { get; set; } = string.Empty;
    public string CostCenter { get; set; } = string.Empty;
    public string PhysicalLocation { get; set; } = string.Empty;

    public string Status { get; set; } = "ACTIVO"; 
    public string Notes { get; set; } = string.Empty;

    public virtual ICollection<FixedAssetDepreciation> Depreciations { get; set; } = new List<FixedAssetDepreciation>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FixedAssetDepreciation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FixedAssetId { get; set; }
    public virtual FixedAsset? FixedAsset { get; set; }

    public int FiscalYear { get; set; } 
    public int FiscalPeriodMonth { get; set; } 
    public DateTime CalculationDateUtc { get; set; }
    public decimal DepreciatedAmount { get; set; } 
    public decimal PriorBookValue { get; set; } 
    public decimal NewBookValue { get; set; } 
    public decimal AppliedRatePercentage { get; set; } 

    public string AccountingDebitAccount { get; set; } = string.Empty; 
    public string AccountingCreditAccount { get; set; } = string.Empty; 
    public int? AccountingJournalId { get; set; }
    public string Status { get; set; } = "CALCULADO"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireAsset : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TireCode { get; set; } = string.Empty; 
    public string SerialNumber { get; set; } = string.Empty; 
    public string Brand { get; set; } = string.Empty; 
    public string Model { get; set; } = string.Empty; 
    public string Size { get; set; } = string.Empty; 
    public string TireType { get; set; } = "NUEVA"; 

    public DateTime PurchaseDateUtc { get; set; }
    public decimal PurchaseCost { get; set; }
    public decimal OriginalTreadDepthMm { get; set; } 
    public decimal CurrentTreadDepthMm { get; set; } 
    public int RetreadCount { get; set; } 
    public int MaxAllowedRetreads { get; set; } = 2; 

    public int? CurrentUnitId { get; set; }
    public string CurrentUnitNumber { get; set; } = string.Empty;
    public string AxlePosition { get; set; } = "DESMONTADA_ALMACEN"; 
    public bool IsSteerAxle { get; set; } 

    public decimal? InstallationOdometerKm { get; set; }
    public decimal? CurrentOdometerKm { get; set; }
    public decimal TotalAccumulatedKm { get; set; }
    public decimal CostPerKilometer { get; set; } 

    public string ConditionStatus { get; set; } = "BUENA"; 
    public DateTime? LastInspectionDateUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public virtual ICollection<TireInspection> Inspections { get; set; } = new List<TireInspection>();
    public virtual ICollection<TireRetreadLog> RetreadLogs { get; set; } = new List<TireRetreadLog>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireInspection : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TireAssetId { get; set; }
    public virtual TireAsset? TireAsset { get; set; }

    public DateTime InspectionDateUtc { get; set; }
    public string InspectorName { get; set; } = string.Empty;
    public decimal MeasuredTreadDepthMm { get; set; } 
    public decimal MeasuredPressurePsi { get; set; } 
    public string WearPattern { get; set; } = "UNIFORME"; 
    public bool HasDamage { get; set; }
    public string DamageDescription { get; set; } = string.Empty;
    public string ActionRecommended { get; set; } = "CONTINUAR_OPERACION"; 
    public string TechnicalDiagnosis { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireRetreadLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TireAssetId { get; set; }
    public virtual TireAsset? TireAsset { get; set; }

    public DateTime RetreadDateUtc { get; set; }
    public int RetreadCycleNumber { get; set; } 
    public int? RetreadProviderId { get; set; }
    public string RetreadProviderName { get; set; } = string.Empty; 
    public string TreadBandModel { get; set; } = string.Empty; 
    public decimal InitialTreadDepthMm { get; set; } 
    public decimal RetreadCost { get; set; }
    public bool CascoInspectionPassed { get; set; } 
    public int WarrantyMonths { get; set; } = 12;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleInsurancePolicy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string InsuranceCompanyName { get; set; } = string.Empty; 
    public string PolicyNumber { get; set; } = string.Empty;
    public string EndorsementNumber { get; set; } = "000"; 
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public string CoverageType { get; set; } = "AMPLIA"; 

    public DateTime EffectiveStartDateUtc { get; set; }
    public DateTime EffectiveEndDateUtc { get; set; }

    public decimal InsuredAmount { get; set; } 
    public decimal NetPremium { get; set; } 
    public decimal MaterialDamageDeductiblePercentage { get; set; } = 5.0m; 
    public decimal TotalTheftDeductiblePercentage { get; set; } = 10.0m; 
    public bool IncludesTowingAndRoadsideAssistance { get; set; } = true;

    public string PolicyStatus { get; set; } = "VIGENTE"; 
    public string BrokerContact { get; set; } = string.Empty;
    public string EmergencyPhone { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
