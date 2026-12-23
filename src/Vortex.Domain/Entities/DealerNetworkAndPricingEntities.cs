using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AutomotiveDealer : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DealerCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CommercialBrand { get; set; } = string.Empty;
    public string SatLocationCode { get; set; } = string.Empty;
    public string FullAddress { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public bool HasUnloadingBay { get; set; } = true;
    public string ReceivingHours { get; set; } = "08:00 - 18:00";
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DealerClientRelationship : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DealerId { get; set; }
    public int ClientBeneficiaryId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string OriginSatLocation { get; set; } = string.Empty;
    public string DestinationSatLocation { get; set; } = string.Empty;
    public string ContractReferenceNumber { get; set; } = string.Empty;
    public bool IsPreferredDealer { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DealerTransitUnit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DealerId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string VehiclePlate { get; set; } = string.Empty;
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string DriverFullName { get; set; } = string.Empty;
    public string VinNumber { get; set; } = string.Empty;
    public string TransitStatus { get; set; } = "EN_TRANSITO"; 
    public DateTime DepartureDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EstimatedArrivalUtc { get; set; }
    public DateTime? ActualArrivalUtc { get; set; }
    public string DeliveryEvidenceSlip { get; set; } = string.Empty;
    public string DiscrepancyNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightOrderPricing : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public int BillingConceptId { get; set; }
    public string BillingConceptCode { get; set; } = string.Empty;
    public string BillingConceptName { get; set; } = string.Empty;
    public decimal SubtotalMxn { get; set; }
    public decimal VatPercentage { get; set; } = 16.00m;
    public decimal VatAmountMxn { get; set; }
    public decimal RetentionVatPercentage { get; set; } = 4.00m;
    public decimal RetentionVatAmountMxn { get; set; }
    public decimal TotalAmountMxn { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.00m;
    public string PricingStatus { get; set; } = "ACTIVO"; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public string ModificationJustification { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightOrderPricingHistory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightOrderPricingId { get; set; }
    public int OrderId { get; set; }
    public int ModificationVersion { get; set; } = 1;
    public decimal OldSubtotalMxn { get; set; }
    public decimal NewSubtotalMxn { get; set; }
    public decimal OldTotalAmountMxn { get; set; }
    public decimal NewTotalAmountMxn { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangeDateUtc { get; set; } = DateTime.UtcNow;
    public string ReasonForChange { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialAgreementPricing : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public int ClientBeneficiaryId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string RouteDescription { get; set; } = string.Empty;
    public string PricingScheme { get; set; } = "POR_VIAJE"; 
    public decimal AgreedBaseRateMxn { get; set; }
    public bool HasB1Bonus { get; set; }
    public decimal B1BonusPercentage { get; set; }
    public decimal AuthorizedOverheadExpensesMxn { get; set; }
    public DateTime ValidFromUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ValidUntilUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public string TermsSummary { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DirectPaymentAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public int ClientBeneficiaryId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string PayorEntityName { get; set; } = string.Empty;
    public string PayorRfc { get; set; } = string.Empty;
    public int PaymentTermsDays { get; set; } = 30;
    public decimal AuthorizedCreditLimitMxn { get; set; } = 500000.00m;
    public bool IsDirectSettlementEnabled { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LogisticsProject : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ClientBeneficiaryId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? TargetCompletionDateUtc { get; set; }
    public decimal AllocatedBudgetMxn { get; set; }
    public string ProjectStatus { get; set; } = "ACTIVO"; 
    public string ProjectManagerName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DistributionPlacementOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PlacementFolio { get; set; } = string.Empty;
    public int DealerId { get; set; }
    public int OrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public int VehicleId { get; set; }
    public string VehiclePlate { get; set; } = string.Empty;
    public DateTime PlacedDateUtc { get; set; } = DateTime.UtcNow;
    public string PlacementStatus { get; set; } = "COLOCADO"; 
    public string AssignedDispatcher { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
