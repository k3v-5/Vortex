using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CommercialAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public string AgreementType { get; set; } = "DEDICADO";
    public string Currency { get; set; } = "MXN";
    public decimal AgreedFixExchangeRate { get; set; } = 20.00m;
    public int CreditDays { get; set; } = 30;
    public decimal CreditLimit { get; set; }
    public DateTime EffectiveStartDateUtc { get; set; }
    public DateTime EffectiveEndDateUtc { get; set; }
    public string PaymentTermCondition { get; set; } = "PPD_TRANSFERENCIA";
    public bool AppliesFuelSurcharge { get; set; }
    public decimal BaseDieselPrice { get; set; } = 24.00m;
    public int FreeGraceHoursLoading { get; set; } = 4;
    public int FreeGraceHoursUnloading { get; set; } = 4;
    public decimal LayoverHourlyRate { get; set; } = 450.00m;
    public string Status { get; set; } = "VIGENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<RouteRateItem> RouteRates { get; set; } = new List<RouteRateItem>();
    public ICollection<RateAccessorialCharge> AccessorialCharges { get; set; } = new List<RateAccessorialCharge>();
    public ICollection<FuelSurchargeMatrix> FuelSurchargeMatrices { get; set; } = new List<FuelSurchargeMatrix>();
}

public class RouteRateItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CommercialAgreementId { get; set; }
    public CommercialAgreement? CommercialAgreement { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string OriginState { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationState { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public string RouteDescription { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public string VehicleConfiguration { get; set; } = "SENCILLO_53";
    public decimal BaseFreightRate { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal TollsAmount { get; set; }
    public bool TollsIncludedInBaseRate { get; set; }
    public decimal EmptyMovementRate { get; set; }
    public decimal RatePerTonOrPallet { get; set; }
    public decimal TargetProfitMarginPercentage { get; set; }
    public decimal EstimatedCostAmount { get; set; }
    public bool RequiresManagerAuthorization { get; set; }
    public string Status { get; set; } = "ACTIVA";
    public string AuthorizationNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RateAccessorialCharge : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CommercialAgreementId { get; set; }
    public CommercialAgreement? CommercialAgreement { get; set; }
    public string ChargeCode { get; set; } = string.Empty;
    public string ChargeDescription { get; set; } = string.Empty;
    public string ChargeType { get; set; } = "POR_EVENTO";
    public decimal UnitAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public bool IsMandatory { get; set; }
    public decimal FreeUnitsIncluded { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelSurchargeMatrix : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CommercialAgreementId { get; set; }
    public CommercialAgreement? CommercialAgreement { get; set; }
    public string IndexName { get; set; } = string.Empty;
    public string UpdateFrequency { get; set; } = "MENSUAL";
    public decimal BaseDieselPrice { get; set; }
    public decimal CurrentDieselPrice { get; set; }
    public decimal PercentageStepPerWeightUnit { get; set; }
    public decimal CalculatedSurchargePercentage { get; set; }
    public DateTime EffectiveFromDateUtc { get; set; }
    public DateTime EffectiveToDateUtc { get; set; }
    public string Status { get; set; } = "VIGENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
