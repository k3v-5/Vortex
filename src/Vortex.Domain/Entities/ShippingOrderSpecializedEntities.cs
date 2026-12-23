using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ShippingOrderPricingItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public int ChargeConceptId { get; set; }
    public string ChargeConceptCode { get; set; } = string.Empty; 
    public string ChargeConceptDescription { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal TaxIva { get; set; }
    public decimal TaxIvaPercentage { get; set; } = 16.0m;
    public decimal TaxRetIva { get; set; }
    public decimal TaxRetIvaPercentage { get; set; } = 4.0m;
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN"; 
    public decimal ExchangeRate { get; set; } = 1.0m;
    public string PricingStatus { get; set; } = "ACTIVE"; 
    public string ModificationReason { get; set; } = string.Empty;
    public bool IsSpecialB1Tariff { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ShippingOrderPricingHistory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public int PricingItemId { get; set; }
    public decimal PreviousSubtotal { get; set; }
    public decimal NewSubtotal { get; set; }
    public decimal PreviousTotal { get; set; }
    public decimal NewTotal { get; set; }
    public decimal DeltaAmount { get; set; }
    public string ChangeReason { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime AuthorizationDateUtc { get; set; } = DateTime.UtcNow;
    public string AuthorizationStatus { get; set; } = "APPROVED"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ShippingOrderSpecializedProduct : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SatProductCode { get; set; } = string.Empty; 
    public string TariffFraction { get; set; } = string.Empty; 
    public decimal Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = "H87"; 
    public decimal GrossWeightKg { get; set; }
    public decimal NetWeightKg { get; set; }
    public string PackagingType { get; set; } = "PALLET"; 
    public bool IsHazardousMaterial { get; set; }
    public string HazardousMaterialCode { get; set; } = string.Empty; 
    public string CargoSector { get; set; } = "GENERAL"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CofeprisSanitarySectorDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public int ProductId { get; set; }
    public string SanitaryRegistrationNumber { get; set; } = string.Empty; 
    public string BatchNumber { get; set; } = string.Empty; 
    public DateTime ExpirationDate { get; set; } 
    public decimal RequiredTemperatureMinC { get; set; } 
    public decimal RequiredTemperatureMaxC { get; set; } 
    public string PharmaceuticalForm { get; set; } = string.Empty; 
    public string IssuingLaboratory { get; set; } = string.Empty; 
    public bool RequiresArmedEscort { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InternationalBondedCargoDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public int ProductId { get; set; }
    public string CustomsDeclarationNumber { get; set; } = string.Empty; 
    public string CustomsOfficeCode { get; set; } = "240"; 
    public string CustomsBrokerPatent { get; set; } = string.Empty; 
    public string CustomsRegimeCode { get; set; } = "A1"; 
    public string CountryOfOrigin { get; set; } = "USA";
    public decimal DeclaredCustomsValueUsd { get; set; }
    public string UsCustomsManifestUuid { get; set; } = string.Empty; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SpecializedTankerCargoDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public int ProductId { get; set; }
    public string TankerType { get; set; } = "ISOTANK"; 
    public int CompartmentCount { get; set; } = 1;
    public decimal VaporPressurePsi { get; set; }
    public string WashCertificateFolio { get; set; } = string.Empty; 
    public DateTime WashCertificateDateUtc { get; set; }
    public string WashingStationName { get; set; } = string.Empty;
    public string DomeSecuritySeal1 { get; set; } = string.Empty; 
    public string DischargeValveSecuritySeal { get; set; } = string.Empty; 
    public bool IsFoodGradeCertified { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OrderPickupStop : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public int SequenceNumber { get; set; }
    public string FacilityName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public DateTime ScheduledPickupDateUtc { get; set; }
    public DateTime? ActualPickupDateUtc { get; set; }
    public string ContactPerson { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string StopStatus { get; set; } = "PENDING"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OrderPickupProductItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int PickupStopId { get; set; }
    public int ProductId { get; set; }
    public decimal PickedUpQuantity { get; set; }
    public decimal PickedUpWeightKg { get; set; }
    public string SealNumber { get; set; } = string.Empty;
    public string ReceptionEvidenceFolio { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
