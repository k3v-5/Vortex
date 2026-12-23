using System;

namespace Vortex.Domain.Entities;

public class CommercialPricingParameter
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = "KM";
    public bool IsMandatory { get; set; }
    public decimal AddLoadingCost { get; set; }
    public decimal AddUnloadingCost { get; set; }
    public decimal DivideRouteKm { get; set; } = 1.0m;
    public decimal DivideRouteHours { get; set; } = 1.0m;
    public bool IsDefaultConfiguration { get; set; }
    public string CalculationRule { get; set; } = string.Empty;
    public decimal CurrentValue { get; set; }
    public DateTime? EffectiveStartDate { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialPricingRateMatrix
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TravelType { get; set; } = "FORANEO"; 
    public string CargoType { get; set; } = "SECA"; 
    public string TripModality { get; set; } = "SENCILLO"; 
    public decimal PricePerKm { get; set; }
    public decimal DriverSalaryPerKm { get; set; }
    public decimal FixedBaseRate { get; set; }
    public decimal TargetProfitMarginPercentage { get; set; }
    public decimal MinimumKmCharge { get; set; } = 50.0m;
    public string Currency { get; set; } = "MXN";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialCustomerAgreement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string AgreementCategory { get; set; } = "REGULAR"; 
    public DateTime EffectiveFrom { get; set; }
    public DateTime EffectiveTo { get; set; }
    public int PaymentCreditDays { get; set; } = 30;
    public decimal BaseTariffAmount { get; set; }
    public decimal FuelSurchargePercentage { get; set; }
    public decimal VolumeDiscountPercentage { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public string ApprovedBy { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialAgreementVehicleCategoryRate
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CustomerAgreementId { get; set; }
    public string VehicleCategory { get; set; } = "TRACTOCAMION"; 
    public int ModelYearMin { get; set; } = 2018;
    public int ModelYearMax { get; set; } = 2026;
    public decimal SurchargePerKm { get; set; }
    public decimal GuaranteedPerformanceKmL { get; set; } = 2.40m;
    public decimal EmptyReturnDiscountPercentage { get; set; }
    public bool RequiresGpsTracking { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialCustomerIncident
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string IncidentFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string TravelFolio { get; set; } = string.Empty;
    public string IncidentType { get; set; } = "DEMORA"; 
    public string Severity { get; set; } = "MEDIA"; 
    public decimal ClaimAmount { get; set; }
    public decimal IndemnificationAgreedAmount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ResolutionNotes { get; set; } = string.Empty;
    public string Status { get; set; } = "ABIERTO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialPricingAuthorization
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserRole { get; set; } = "EJECUTIVO_PRICING"; 
    public decimal MaxDiscountPercentageAllowed { get; set; } = 5.0m;
    public decimal MinProfitMarginPercentageRequired { get; set; } = 15.0m;
    public decimal MaxCreditDaysAllowed { get; set; } = 45;
    public bool RequiresDualApproval { get; set; }
    public string Observations { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialPricingLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LookupType { get; set; } = string.Empty; 
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? RateValue { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
