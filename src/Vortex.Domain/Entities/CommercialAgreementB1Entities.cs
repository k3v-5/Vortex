using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("CommercialAgreementB1Profiles", Schema = "Pricing")]
public class CommercialAgreementB1Profile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CommercialFreightAgreementId { get; set; }

    [MaxLength(50)]
    public string BusinessUnitCode { get; set; } = string.Empty;

    public int OriginLocationId { get; set; }

    [MaxLength(150)]
    public string OriginLocationName { get; set; } = string.Empty;

    public int DestinationLocationId { get; set; }

    [MaxLength(150)]
    public string DestinationLocationName { get; set; } = string.Empty;

    public int? PositioningLocationId { get; set; }

    [MaxLength(150)]
    public string? PositioningLocationName { get; set; }

    public decimal RouteDistanceKm { get; set; }
    public decimal BilledKm { get; set; }
    public decimal OperatingKm { get; set; }
    public bool IsFullDouble { get; set; }
    public bool IsDedicated { get; set; }
    public bool IsReturnTrip { get; set; }

    [MaxLength(50)]
    public string TripType { get; set; } = string.Empty;

    [MaxLength(50)]
    public string CargoType { get; set; } = string.Empty;

    [MaxLength(50)]
    public string TrailerType { get; set; } = string.Empty;

    public bool StampCartaPorteIngreso { get; set; }
    public bool StampCartaPorteTraslado { get; set; }
    public bool NoStampEmptyDispatch { get; set; }

    [MaxLength(10)]
    public string? ThirdPartyDepositCurrency { get; set; }

    public int? MexicoCarrierCompanyId { get; set; }
    public int? B1BeneficiaryId { get; set; }
    public decimal TotalQuotedTollsMxn { get; set; }
    public decimal EstimatedTripHours { get; set; }
    public decimal DieselCostMxn { get; set; }
    public bool HasUnbilledPendingOrders { get; set; }

    public ICollection<CommercialAgreementSaleChargeB1> SaleCharges { get; set; } = new List<CommercialAgreementSaleChargeB1>();
    public ICollection<CommercialAgreementVehicleCategoryPay> CategoryPays { get; set; } = new List<CommercialAgreementVehicleCategoryPay>();
    public ICollection<CommercialAgreementCategoryExtraPay> CategoryExtraPays { get; set; } = new List<CommercialAgreementCategoryExtraPay>();
    public ICollection<CommercialAgreementStretch> Stretches { get; set; } = new List<CommercialAgreementStretch>();
    public ICollection<CommercialAgreementPickup> Pickups { get; set; } = new List<CommercialAgreementPickup>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CommercialAgreementSaleChargesB1", Schema = "Pricing")]
public class CommercialAgreementSaleChargeB1 : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CommercialAgreementB1ProfileId { get; set; }
    public CommercialAgreementB1Profile? B1Profile { get; set; }

    [Required]
    [MaxLength(30)]
    public string Side { get; set; } = "MEX_CLIENT_INVOICE";

    public int ConceptId { get; set; }

    [Required]
    [MaxLength(200)]
    public string ConceptName { get; set; } = string.Empty;

    public int? GroupedConceptId { get; set; }

    [MaxLength(80)]
    public string? UnitCategory { get; set; }

    public decimal Subtotal { get; set; }
    public decimal VatPercent { get; set; }
    public decimal VatAmount { get; set; }
    public decimal RetentionVatPercent { get; set; }
    public decimal RetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }

    [Required]
    [MaxLength(10)]
    public string Currency { get; set; } = "MXN";

    public decimal ExchangeRate { get; set; } = 1m;
    public int SortOrder { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CommercialAgreementVehicleCategoryPays", Schema = "Pricing")]
public class CommercialAgreementVehicleCategoryPay : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CommercialAgreementB1ProfileId { get; set; }
    public CommercialAgreementB1Profile? B1Profile { get; set; }
    public int VehicleCategoryId { get; set; }

    [Required]
    [MaxLength(200)]
    public string CategoryName { get; set; } = string.Empty;

    public decimal OperatorPayAmount { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "MXN";

    public decimal ExchangeRate { get; set; } = 1m;
    public decimal Reembark1Pay { get; set; }
    public decimal Reembark2Pay { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CommercialAgreementCategoryExtraPays", Schema = "Pricing")]
public class CommercialAgreementCategoryExtraPay : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CommercialAgreementB1ProfileId { get; set; }
    public CommercialAgreementB1Profile? B1Profile { get; set; }
    public int ExpenseConceptId { get; set; }
    public int VehicleCategoryId { get; set; }

    [Required]
    [MaxLength(200)]
    public string CategoryName { get; set; } = string.Empty;

    public decimal AdditionalPayAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CommercialAgreementStretches", Schema = "Pricing")]
public class CommercialAgreementStretch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CommercialAgreementB1ProfileId { get; set; }
    public CommercialAgreementB1Profile? B1Profile { get; set; }
    public int StretchId { get; set; }

    [MaxLength(200)]
    public string StretchName { get; set; } = string.Empty;

    public int SortOrder { get; set; } = 1;
    public bool IsTariff2 { get; set; }
    public bool IsUnbilledKm { get; set; }
    public bool IsConfirmed { get; set; }
    public bool IsReturn { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CommercialAgreementPickups", Schema = "Pricing")]
public class CommercialAgreementPickup : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CommercialAgreementB1ProfileId { get; set; }
    public CommercialAgreementB1Profile? B1Profile { get; set; }
    public int PickupClientId { get; set; }

    [MaxLength(200)]
    public string PickupClientName { get; set; } = string.Empty;

    public int? DistributorId { get; set; }
    public decimal Amount { get; set; }
    public int SortOrder { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
