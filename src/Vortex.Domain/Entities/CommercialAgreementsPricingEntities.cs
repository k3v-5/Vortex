using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CommercialFreightAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public string AgreementName { get; set; } = string.Empty;
    public string AgreementType { get; set; } = "VENTA_DIRECTA"; 
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public string Status { get; set; } = "BORRADOR"; 
    public string Currency { get; set; } = "MXN"; 
    public decimal FuelSurchargeBasePercentage { get; set; } = 0m;
    public bool TollsIncluded { get; set; } = false;
    public bool ManueversIncluded { get; set; } = false;
    public decimal MinimumMonthlyBillingAmount { get; set; } = 0m;
    public string PaymentCreditTermsDays { get; set; } = "30_DIAS";
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? SuspensionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AgreementRouteTariffItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CommercialFreightAgreementId { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string OriginState { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public string DestinationState { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; } = 0m;
    public string VehicleType { get; set; } = "TRACTO_SENCILLO"; 
    public decimal AgreedBaseRate { get; set; } = 0m;
    public decimal RatePerKm { get; set; } = 0m;
    public decimal EmptyKmRate { get; set; } = 0m;
    public int LoadingHoursFree { get; set; } = 4;
    public int UnloadingHoursFree { get; set; } = 4;
    public decimal DemurrageRatePerHour { get; set; } = 500m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightPricingQuote : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string QuoteFolio { get; set; } = string.Empty;
    public DateTime QuoteDateUtc { get; set; } = DateTime.UtcNow;
    public int ValidityDays { get; set; } = 15;
    public DateTime ExpirationDateUtc { get; set; }
    public string OriginAddress { get; set; } = string.Empty;
    public string DestinationAddress { get; set; } = string.Empty;
    public decimal EstimatedDistanceKm { get; set; } = 0m;
    public string VehicleType { get; set; } = "TRACTO_SENCILLO";
    public string CargoDescription { get; set; } = string.Empty;
    public decimal CargoWeightTons { get; set; } = 0m;
    public decimal BaseRateAmount { get; set; } = 0m;
    public decimal FuelSurchargeAmount { get; set; } = 0m;
    public decimal TollsAmount { get; set; } = 0m;
    public decimal ManueversAmount { get; set; } = 0m;
    public decimal InsuranceFeeAmount { get; set; } = 0m;
    public decimal SubtotalAmount { get; set; } = 0m;
    public decimal VatAmount { get; set; } = 0m;
    public decimal TotalAmount { get; set; } = 0m;
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "BORRADOR"; 
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightPricingSimulation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? FreightPricingQuoteId { get; set; }
    public string SimulationFolio { get; set; } = string.Empty;
    public decimal TotalKmRoundTrip { get; set; } = 0m;
    public decimal EmptyKmPercent { get; set; } = 0m;
    public decimal DieselCostPerLiter { get; set; } = 24.50m;
    public decimal FuelEfficiencyKmPerLiter { get; set; } = 2.40m;
    public decimal EstimatedFuelExpense { get; set; } = 0m;
    public decimal EstimatedTollsCost { get; set; } = 0m;
    public decimal TiresDepreciationPerKm { get; set; } = 0.85m;
    public decimal DriverWagesEstimated { get; set; } = 0m;
    public decimal MaintenanceReservePerKm { get; set; } = 1.20m;
    public decimal IndirectOverheadPercentage { get; set; } = 12.0m;
    public decimal TargetProfitMarginPercentage { get; set; } = 20.0m;
    public decimal MinimumViableRate { get; set; } = 0m;
    public decimal RecommendedCommercialRate { get; set; } = 0m;
    public decimal ProjectedMarginAmount { get; set; } = 0m;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DynamicKmTariffMatrix : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string VehicleType { get; set; } = "TRACTO_SENCILLO";
    public decimal MinKmRange { get; set; } = 0m;
    public decimal MaxKmRange { get; set; } = 0m;
    public decimal StandardRatePerKm { get; set; } = 0m;
    public decimal SpecializedRatePerKm { get; set; } = 0m;
    public decimal DeadheadRatePerKm { get; set; } = 0m;
    public decimal MinimumBaseFreightFee { get; set; } = 0m;
    public bool IsActive { get; set; } = true;
    public DateTime EffectiveFromUtc { get; set; }
    public DateTime EffectiveToUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ManueverChargeTariff : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ManueverCode { get; set; } = string.Empty;
    public string ManueverName { get; set; } = string.Empty;
    public string ServiceType { get; set; } = "CARGA_MANUAL"; 
    public decimal BaseFee { get; set; } = 0m;
    public decimal ExtraTonFee { get; set; } = 0m;
    public decimal NightShiftSurchargePercent { get; set; } = 0m;
    public bool RequiresSupervisor { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightQuoteClause : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ClauseCode { get; set; } = string.Empty;
    public string ClauseTitle { get; set; } = string.Empty;
    public string ClauseContentText { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = true;
    public int DisplayOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PricingSystemParameter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ParameterKey { get; set; } = string.Empty;
    public string ParameterDescription { get; set; } = string.Empty;
    public decimal NumericValue { get; set; } = 0m;
    public string? TextValue { get; set; }
    public string UnitOfMeasure { get; set; } = "MXN"; 
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PricingAgreementApprovalLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CommercialFreightAgreementId { get; set; }
    public string ApprovalLevel { get; set; } = "NIVEL_1_COMERCIAL"; 
    public string ApproverUser { get; set; } = string.Empty;
    public string Decision { get; set; } = "APROBADO"; 
    public string DecisionNotes { get; set; } = string.Empty;
    public DateTime DecidedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightQuoteNotificationLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightPricingQuoteId { get; set; }
    public string RecipientEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;
    public string DeliveryStatus { get; set; } = "ENVIADO"; 
    public DateTime? ClientAcceptedAtUtc { get; set; }
    public string? ClientComments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OrderClassification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsTransfer { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerTransferClient : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? TaxId { get; set; }
    public int? ManufacturerId { get; set; }
    public string? ManufacturerName { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProductCodeSequenceConfiguration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CodeType { get; set; } = "CODIGO";
    public string PrefixSeries { get; set; } = string.Empty;
    public bool PadWithZeros { get; set; } = false;
    public int DigitCount { get; set; } = 0;
    public int InitialValue { get; set; } = 0;
    public string? DynamicWordId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
