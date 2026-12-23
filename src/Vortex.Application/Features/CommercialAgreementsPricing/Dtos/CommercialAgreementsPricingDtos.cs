using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Dtos;

public record PricingAgreementKpisDto(
    int ActiveCommercialAgreementsCount,
    int PendingQuotesCount,
    int AcceptedQuotesThisMonthCount,
    decimal AverageProfitMarginPercent,
    decimal TotalAgreedPipelineAmount
);

public record CommercialFreightAgreementDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string AgreementFolio,
    string AgreementName,
    string AgreementType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string Status,
    string Currency,
    decimal FuelSurchargeBasePercentage,
    bool TollsIncluded,
    bool ManueversIncluded,
    decimal MinimumMonthlyBillingAmount,
    string PaymentCreditTermsDays,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    string? SuspensionReason,
    List<AgreementRouteTariffItemDto> RouteItems
);

public record CreateCommercialFreightAgreementRequest(
    int CustomerId,
    string CustomerName,
    string AgreementName,
    string AgreementType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string Currency,
    decimal FuelSurchargeBasePercentage,
    bool TollsIncluded,
    bool ManueversIncluded,
    decimal MinimumMonthlyBillingAmount,
    string PaymentCreditTermsDays
);

public record AgreementRouteTariffItemDto(
    int Id,
    int CommercialFreightAgreementId,
    string RouteCode,
    string OriginCity,
    string OriginState,
    string DestinationCity,
    string DestinationState,
    decimal DistanceKm,
    string VehicleType,
    decimal AgreedBaseRate,
    decimal RatePerKm,
    decimal EmptyKmRate,
    int LoadingHoursFree,
    int UnloadingHoursFree,
    decimal DemurrageRatePerHour,
    bool IsActive
);

public record CreateAgreementRouteTariffItemRequest(
    int CommercialFreightAgreementId,
    string RouteCode,
    string OriginCity,
    string OriginState,
    string DestinationCity,
    string DestinationState,
    decimal DistanceKm,
    string VehicleType,
    decimal AgreedBaseRate,
    decimal RatePerKm,
    decimal EmptyKmRate,
    int LoadingHoursFree,
    int UnloadingHoursFree,
    decimal DemurrageRatePerHour
);

public record FreightPricingQuoteDto(
    int Id,
    int CompanyId,
    int? CustomerId,
    string CustomerName,
    string ContactName,
    string ContactEmail,
    string ContactPhone,
    string QuoteFolio,
    DateTime QuoteDateUtc,
    int ValidityDays,
    DateTime ExpirationDateUtc,
    string OriginAddress,
    string DestinationAddress,
    decimal EstimatedDistanceKm,
    string VehicleType,
    string CargoDescription,
    decimal CargoWeightTons,
    decimal BaseRateAmount,
    decimal FuelSurchargeAmount,
    decimal TollsAmount,
    decimal ManueversAmount,
    decimal InsuranceFeeAmount,
    decimal SubtotalAmount,
    decimal VatAmount,
    decimal TotalAmount,
    string Currency,
    string Status,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    string? RejectionReason
);

public record CreateFreightPricingQuoteRequest(
    int? CustomerId,
    string CustomerName,
    string ContactName,
    string ContactEmail,
    string ContactPhone,
    int ValidityDays,
    string OriginAddress,
    string DestinationAddress,
    decimal EstimatedDistanceKm,
    string VehicleType,
    string CargoDescription,
    decimal CargoWeightTons,
    decimal BaseRateAmount,
    decimal FuelSurchargeAmount,
    decimal TollsAmount,
    decimal ManueversAmount,
    decimal InsuranceFeeAmount,
    string Currency
);

public record FreightPricingSimulationDto(
    int Id,
    int? FreightPricingQuoteId,
    string SimulationFolio,
    decimal TotalKmRoundTrip,
    decimal EmptyKmPercent,
    decimal DieselCostPerLiter,
    decimal FuelEfficiencyKmPerLiter,
    decimal EstimatedFuelExpense,
    decimal EstimatedTollsCost,
    decimal TiresDepreciationPerKm,
    decimal DriverWagesEstimated,
    decimal MaintenanceReservePerKm,
    decimal IndirectOverheadPercentage,
    decimal TargetProfitMarginPercentage,
    decimal MinimumViableRate,
    decimal RecommendedCommercialRate,
    decimal ProjectedMarginAmount
);

public record RunFreightPricingSimulationRequest(
    int? FreightPricingQuoteId,
    decimal TotalKmRoundTrip,
    decimal EmptyKmPercent,
    decimal DieselCostPerLiter,
    decimal FuelEfficiencyKmPerLiter,
    decimal EstimatedTollsCost,
    decimal DriverWagesEstimated,
    decimal TargetProfitMarginPercentage
);

public record DynamicKmTariffMatrixDto(
    int Id,
    string VehicleType,
    decimal MinKmRange,
    decimal MaxKmRange,
    decimal StandardRatePerKm,
    decimal SpecializedRatePerKm,
    decimal DeadheadRatePerKm,
    decimal MinimumBaseFreightFee,
    bool IsActive,
    DateTime EffectiveFromUtc,
    DateTime EffectiveToUtc
);

public record UpsertDynamicKmTariffRequest(
    string VehicleType,
    decimal MinKmRange,
    decimal MaxKmRange,
    decimal StandardRatePerKm,
    decimal SpecializedRatePerKm,
    decimal DeadheadRatePerKm,
    decimal MinimumBaseFreightFee,
    DateTime EffectiveFromUtc,
    DateTime EffectiveToUtc
);

public record ManueverChargeTariffDto(
    int Id,
    string ManueverCode,
    string ManueverName,
    string ServiceType,
    decimal BaseFee,
    decimal ExtraTonFee,
    decimal NightShiftSurchargePercent,
    bool RequiresSupervisor,
    bool IsActive
);

public record UpsertManueverChargeTariffRequest(
    string ManueverCode,
    string ManueverName,
    string ServiceType,
    decimal BaseFee,
    decimal ExtraTonFee,
    decimal NightShiftSurchargePercent,
    bool RequiresSupervisor
);

public record FreightQuoteClauseDto(
    int Id,
    string ClauseCode,
    string ClauseTitle,
    string ClauseContentText,
    bool IsMandatory,
    int DisplayOrder,
    bool IsActive
);

public record PricingSystemParameterDto(
    int Id,
    string ParameterKey,
    string ParameterDescription,
    decimal NumericValue,
    string? TextValue,
    string UnitOfMeasure,
    bool IsActive
);

public record CommercialAgreementApprovalLogDto(
    int Id,
    int CommercialFreightAgreementId,
    string ApprovalLevel,
    string ApproverUser,
    string Decision,
    string DecisionNotes,
    DateTime DecidedAtUtc
);

public record ProcessAgreementApprovalRequest(
    int CommercialFreightAgreementId,
    string ApprovalLevel,
    string ApproverUser,
    string Decision, 
    string DecisionNotes
);

public record FreightQuoteNotificationLogDto(
    int Id,
    int FreightPricingQuoteId,
    string RecipientEmail,
    string Subject,
    DateTime SentAtUtc,
    string DeliveryStatus,
    DateTime? ClientAcceptedAtUtc,
    string? ClientComments
);

public record SendQuoteEmailRequest(
    int FreightPricingQuoteId,
    string RecipientEmail,
    string Subject,
    string BodyNote
);
