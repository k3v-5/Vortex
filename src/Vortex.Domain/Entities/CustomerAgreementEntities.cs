using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CustomerCommercialAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty; 
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public DateTime EffectiveStartDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string Currency { get; set; } = "MXN"; 
    public int BillingCycleDays { get; set; } = 30;
    public decimal CreditLimitMxn { get; set; }
    public string Status { get; set; } = "BORRADOR"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? ApprovalSealSha256 { get; set; }
    public bool HasHazmatCargo { get; set; } = false;
    public bool RequiresRefrigeration { get; set; } = false;
    public bool IsFullTruckload { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AgreementRouteTariff : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AgreementId { get; set; }
    public string RouteCode { get; set; } = string.Empty; 
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public int DistanceKm { get; set; }
    public decimal BaseFreightRate { get; set; }
    public decimal FuelSurchargePercentage { get; set; } 
    public decimal EmptyReturnPercentage { get; set; }
    public decimal TollIncludedAmount { get; set; }
    public decimal ManiobrasAmount { get; set; }
    public decimal DirectOperatingCostMxn { get; set; }
    public string EquipmentCategory { get; set; } = "SECO_53"; 
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "VIGENTE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerCarrierAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string PartnerCarrierFolio { get; set; } = string.Empty; 
    public int PartnerId { get; set; }
    public string PartnerName { get; set; } = string.Empty;
    public string PartnerRfc { get; set; } = string.Empty;
    public string AgreementType { get; set; } = "PERMISIONARIO_B1"; 
    public decimal CommissionPercentage { get; set; } = 12.00m;
    public decimal RetentionPercentage { get; set; } = 4.00m;
    public bool AllowsAdvancePayment { get; set; } = true;
    public decimal MaxAdvancePercentage { get; set; } = 50.00m;
    public bool RequiresGpsTracking { get; set; } = false;
    public bool RequiresCtpatCertification { get; set; } = false;
    public int PaymentTermDays { get; set; } = 15;
    public string Status { get; set; } = "ACTIVO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DifferentialRateTariff : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AgreementId { get; set; }
    public int RouteTariffId { get; set; }
    public decimal MinWeightTons { get; set; }
    public decimal MaxWeightTons { get; set; }
    public decimal DifferentialRatePerKm { get; set; }
    public decimal BaseFeeMxn { get; set; }
    public string Currency { get; set; } = "MXN";
    public DateTime ActiveFromDate { get; set; }
    public DateTime ActiveToDate { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class B1FreightSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty; 
    public int PartnerAgreementId { get; set; }
    public int PartnerId { get; set; }
    public string PartnerName { get; set; } = string.Empty;
    public string WaybillFolio { get; set; } = string.Empty; 
    public decimal SubtotalMxn { get; set; }
    public decimal IvaPercentage { get; set; } = 16.00m;
    public decimal IvaAmountMxn { get; set; }
    public decimal RetentionPercentage { get; set; } = 4.00m;
    public decimal RetentionAmountMxn { get; set; }
    public decimal DieselAdvanceMxn { get; set; }
    public decimal TollAdvanceMxn { get; set; }
    public decimal NetPayableMxn { get; set; }
    public string Currency { get; set; } = "MXN";
    public string PaymentStatus { get; set; } = "PENDIENTE"; 
    public string? CxPInvoiceUuid { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AgreementAuditEntry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AgreementId { get; set; }
    public string ActionType { get; set; } = "CREACION"; 
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "SYSTEM";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public string? DigitalSealSha256 { get; set; }
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AllyAgreementPaymentConfiguration : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AgreementId { get; set; }
    public string AgreementName { get; set; } = string.Empty;
    public int AllyId { get; set; }
    public string AllyName { get; set; } = string.Empty;
    public decimal PaymentAmount { get; set; }
    public decimal DieselLiters { get; set; }
    public decimal TollsAmount { get; set; }
    public DateTime EffectiveFromDate { get; set; }
    public decimal PickupsAmount { get; set; }
    public int PickupsCount { get; set; }
    public decimal PricePerPickup { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
