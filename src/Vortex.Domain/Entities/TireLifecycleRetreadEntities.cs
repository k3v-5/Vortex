namespace Vortex.Domain.Entities;

public class TireMaster
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string DotCode { get; set; } = string.Empty; 
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public int SizeId { get; set; }
    public string SizeName { get; set; } = string.Empty;
    public string TireType { get; set; } = "ORIGINAL"; 
    public string TreadPatternType { get; set; } = "TRACCION"; 
    public string Status { get; set; } = "ALMACEN"; 
    public int? CurrentUnitId { get; set; }
    public string CurrentUnitEconomicNumber { get; set; } = string.Empty;
    public string CurrentPosition { get; set; } = string.Empty; 
    public decimal CurrentTreadDepthMm { get; set; } = 18.0m;
    public decimal OriginalTreadDepthMm { get; set; } = 18.0m;
    public decimal CurrentPressurePsi { get; set; } = 110.0m;
    public decimal AccumulatedKilometers { get; set; } = 0.0m;
    public decimal TotalCost { get; set; } = 0.0m;
    public decimal CostPerKilometer { get; set; } = 0.0m;
    public int RetreadCount { get; set; } = 0;
    public int WarehouseId { get; set; } = 1;
    public string WarehouseName { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<TireAssignmentMount> MountHistory { get; set; } = new();
    public List<TireLifecycleInspection> Inspections { get; set; } = new();
    public List<TireProcessRetreadOrder> RetreadOrders { get; set; } = new();
}

public class TireProcessRetreadOrder
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int TireId { get; set; }
    public string TireEconomicNumber { get; set; } = string.Empty;
    public string CascoQualityRating { get; set; } = "EXCELENTE"; 
    public int RetreadProviderId { get; set; }
    public string RetreadProviderName { get; set; } = string.Empty;
    public string RetreadTreadPattern { get; set; } = string.Empty; 
    public DateTime SentDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnDateUtc { get; set; }
    public decimal EstimatedCost { get; set; } = 0.0m;
    public decimal ActualCost { get; set; } = 0.0m;
    public string Status { get; set; } = "ENVIADA"; 
    public decimal AppliedDepthMm { get; set; } = 16.0m;
    public int WarrantyMonths { get; set; } = 12;
    public string Notes { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public TireMaster? Tire { get; set; }
}

public class TireAssignmentMount
{
    public int Id { get; set; }
    public int TireId { get; set; }
    public string TireEconomicNumber { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string PositionCode { get; set; } = string.Empty; 
    public int AxleNumber { get; set; } = 1;
    public bool IsDualPosition { get; set; } = false;
    public int? DualMateTireId { get; set; }
    public string DualMateEconomicNumber { get; set; } = string.Empty;
    public DateTime MountDateUtc { get; set; } = DateTime.UtcNow;
    public decimal MountOdometerKm { get; set; } = 0.0m;
    public decimal MountTreadDepthMm { get; set; } = 18.0m;
    public DateTime? UnmountDateUtc { get; set; }
    public decimal? UnmountOdometerKm { get; set; }
    public decimal? UnmountTreadDepthMm { get; set; }
    public string UnmountReason { get; set; } = string.Empty; 
    public bool IsCurrentlyMounted { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public TireMaster? Tire { get; set; }
}

public class TireLifecycleInspection
{
    public int Id { get; set; }
    public int TireId { get; set; }
    public string TireEconomicNumber { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string PositionCode { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public decimal PressurePsi { get; set; } = 110.0m;
    public decimal DepthInternalMm { get; set; } = 12.0m;
    public decimal DepthCenterMm { get; set; } = 12.0m;
    public decimal DepthExternalMm { get; set; } = 12.0m;
    public decimal AverageDepthMm { get; set; } = 12.0m;
    public string WearStatus { get; set; } = "VERDE_OPTIMO"; 
    public bool HasDamage { get; set; } = false;
    public int? DamageTypeId { get; set; }
    public string DamageNotes { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public TireMaster? Tire { get; set; }
}

public class TireBrand
{
    public int Id { get; set; }
    public string BrandCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CountryOfOrigin { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireSize
{
    public int Id { get; set; }
    public string SizeCode { get; set; } = string.Empty; 
    public decimal RimDiameterInches { get; set; } = 22.5m;
    public decimal WidthMm { get; set; } = 295.0m;
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireModel
{
    public int Id { get; set; }
    public string ModelCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int BrandId { get; set; }
    public string RecommendedApplication { get; set; } = "TRACCION"; 
    public decimal StandardTreadDepthMm { get; set; } = 18.0m;
    public decimal StandardLifeKilometers { get; set; } = 150000.0m;
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TirePositionScheme
{
    public int Id { get; set; }
    public string PositionCode { get; set; } = string.Empty; 
    public int AxleNumber { get; set; } = 1;
    public string Side { get; set; } = "IZQUIERDO"; 
    public string Location { get; set; } = "EXTERIOR"; 
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireDamageType
{
    public int Id { get; set; }
    public string DamageCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = "MODERADO"; 
    public bool RequiresImmediateUnmount { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireScrapDisposal
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int TireId { get; set; }
    public string TireEconomicNumber { get; set; } = string.Empty;
    public decimal FinalKilometers { get; set; } = 0.0m;
    public decimal FinalDepthMm { get; set; } = 0.0m;
    public string DisposalReason { get; set; } = string.Empty;
    public int? DamageTypeId { get; set; }
    public string DamageDescription { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime DisposalDateUtc { get; set; } = DateTime.UtcNow;
    public decimal ScrapValueRecovered { get; set; } = 0.0m;
    public string EnvironmentalCertificateFolio { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
