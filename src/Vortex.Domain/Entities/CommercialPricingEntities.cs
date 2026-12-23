using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum PricingQuotationStatus
{
    Draft = 1,
    Calculated = 2,
    PendingMarginApproval = 3,
    Approved = 4,
    SentToCustomer = 5,
    AcceptedByCustomer = 6,
    RejectedByCustomer = 7,
    Expired = 8,
    ConvertedToAgreement = 9,
    Cancelled = 10
}

public enum PricingVehicleConfig
{
    TractorSingleTrailer = 1,
    TractorDoubleTrailerFull = 2,
    StraightTruckTorton = 3,
    Rabon = 4,
    ReeferRefrigerated = 5,
    HazmatIsoTank = 6,
    PlatformFlatbed = 7
}

public enum CommercialServiceType
{
    FreightTransportation = 1,
    LoadingManeuver = 2,
    UnloadingManeuver = 3,
    DemurragePerHour = 4,
    StorageAndYard = 5,
    ArmedEscortCustody = 6,
    FerryCross = 7
}

public class CommercialPricingQuotation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string QuotationFolio { get; set; } = string.Empty;
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerContactEmail { get; set; }
    public string? CustomerContactPhone { get; set; }
    public string OriginLocationName { get; set; } = string.Empty;
    public string OriginState { get; set; } = string.Empty;
    public string DestinationLocationName { get; set; } = string.Empty;
    public string DestinationState { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public PricingVehicleConfig VehicleConfigurationType { get; set; }
    public string CargoType { get; set; } = "GENERAL";
    public decimal WeightTons { get; set; }
    public decimal BaseFreightPrice { get; set; }
    public decimal FuelSurchargeAmount { get; set; }
    public decimal TollEstimateAmount { get; set; }
    public decimal ManeuversAmount { get; set; }
    public decimal AdditionalServicesAmount { get; set; }
    public decimal TotalFreightOffered { get; set; }
    public decimal EstimatedTotalCost { get; set; }
    public decimal TargetMarginPercent { get; set; }
    public decimal QuotedMarginPercent { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public int ValidityDays { get; set; } = 30;
    public DateTime QuotationDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpirationDateUtc { get; set; }
    public PricingQuotationStatus Status { get; set; } = PricingQuotationStatus.Draft;
    public string? AuthorizedByUser { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? SecondAuthorizedByUser { get; set; }
    public DateTime? SecondAuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public string? ConvertedToAgreementCode { get; set; }
    public DateTime? ConvertedAtUtc { get; set; }
    public string? DigitalSecurityHashSha256 { get; set; }
    public string? TermsAndConditionsNotes { get; set; }
    public string? SalesRepresentativeUser { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<QuotationRouteStretchItem> RouteStretches { get; set; } = new List<QuotationRouteStretchItem>();
}

public class QuotationRouteStretchItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CommercialPricingQuotationId { get; set; }
    public CommercialPricingQuotation? Quotation { get; set; }
    public int StretchOrder { get; set; }
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public decimal StretchDistanceKm { get; set; }
    public decimal TollEstimatedCost { get; set; }
    public decimal FuelEstimatedCost { get; set; }
    public decimal DriverEstimatedCost { get; set; }
    public decimal StretchPrice { get; set; }
    public bool IsEmptyReturnStretch { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PricingRatePerKilometerConfig : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RateMatrixCode { get; set; } = string.Empty;
    public PricingVehicleConfig VehicleConfiguration { get; set; }
    public decimal MinDistanceKm { get; set; }
    public decimal MaxDistanceKm { get; set; }
    public decimal BaseRatePerKm { get; set; }
    public decimal LoadedRatePerKm { get; set; }
    public decimal EmptyRatePerKm { get; set; }
    public decimal MinChargeFlatRate { get; set; }
    public decimal FuelIndexBasePrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime EffectiveStartDateUtc { get; set; }
    public DateTime? EffectiveEndDateUtc { get; set; }
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialManeuverRate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public CommercialServiceType ServiceType { get; set; }
    public decimal DefaultChargeAmount { get; set; }
    public string UnitOfMeasurement { get; set; } = "SERVICIO";
    public bool RequiresCustomerAuthorization { get; set; }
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

public class CommercialQuotationTemplateClause : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ClauseCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ClauseBody { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsMandatory { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
