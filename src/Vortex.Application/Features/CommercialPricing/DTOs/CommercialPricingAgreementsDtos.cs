using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialPricing.DTOs;

public record CommercialPricingParameterDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    string UnitOfMeasure,
    bool IsMandatory,
    decimal AddLoadingCost,
    decimal AddUnloadingCost,
    decimal DivideRouteKm,
    decimal DivideRouteHours,
    bool IsDefaultConfiguration,
    string CalculationRule,
    decimal CurrentValue,
    DateTime? EffectiveStartDate,
    bool IsActive
);

public record CreateOrUpdateCommercialPricingParameterPayload(
    int? Id,
    string Code,
    string Name,
    string Description,
    string UnitOfMeasure,
    bool IsMandatory,
    decimal AddLoadingCost,
    decimal AddUnloadingCost,
    decimal DivideRouteKm,
    decimal DivideRouteHours,
    bool IsDefaultConfiguration,
    string CalculationRule,
    decimal CurrentValue,
    DateTime? EffectiveStartDate
);

public record CommercialPricingRateMatrixDto(
    int Id,
    int CompanyId,
    string TravelType,
    string CargoType,
    string TripModality,
    decimal PricePerKm,
    decimal DriverSalaryPerKm,
    decimal FixedBaseRate,
    decimal TargetProfitMarginPercentage,
    decimal MinimumKmCharge,
    string Currency,
    bool IsActive
);

public record CreateOrUpdateCommercialPricingRateMatrixPayload(
    int? Id,
    string TravelType,
    string CargoType,
    string TripModality,
    decimal PricePerKm,
    decimal DriverSalaryPerKm,
    decimal FixedBaseRate,
    decimal TargetProfitMarginPercentage,
    decimal MinimumKmCharge,
    string Currency
);

public record CommercialCustomerAgreementDto(
    int Id,
    int CompanyId,
    string Folio,
    int CustomerId,
    string CustomerName,
    string AgreementCategory,
    DateTime EffectiveFrom,
    DateTime EffectiveTo,
    int PaymentCreditDays,
    decimal BaseTariffAmount,
    decimal FuelSurchargePercentage,
    decimal VolumeDiscountPercentage,
    string Status,
    string ApprovedBy,
    string Notes,
    List<CommercialAgreementVehicleCategoryRateDto> VehicleCategoryRates
);

public record CreateOrUpdateCommercialCustomerAgreementPayload(
    int? Id,
    string Folio,
    int CustomerId,
    string CustomerName,
    string AgreementCategory,
    DateTime EffectiveFrom,
    DateTime EffectiveTo,
    int PaymentCreditDays,
    decimal BaseTariffAmount,
    decimal FuelSurchargePercentage,
    decimal VolumeDiscountPercentage,
    string Status,
    string ApprovedBy,
    string Notes
);

public record CommercialAgreementVehicleCategoryRateDto(
    int Id,
    int CustomerAgreementId,
    string VehicleCategory,
    int ModelYearMin,
    int ModelYearMax,
    decimal SurchargePerKm,
    decimal GuaranteedPerformanceKmL,
    decimal EmptyReturnDiscountPercentage,
    bool RequiresGpsTracking
);

public record AddVehicleCategoryRatePayload(
    int CustomerAgreementId,
    string VehicleCategory,
    int ModelYearMin,
    int ModelYearMax,
    decimal SurchargePerKm,
    decimal GuaranteedPerformanceKmL,
    decimal EmptyReturnDiscountPercentage,
    bool RequiresGpsTracking
);

public record CommercialCustomerIncidentDto(
    int Id,
    int CompanyId,
    string IncidentFolio,
    int CustomerId,
    string CustomerName,
    string TravelFolio,
    string IncidentType,
    string Severity,
    decimal ClaimAmount,
    decimal IndemnificationAgreedAmount,
    string Description,
    string ResolutionNotes,
    string Status,
    DateTime CreatedAtUtc
);

public record RegisterCommercialCustomerIncidentPayload(
    string IncidentFolio,
    int CustomerId,
    string CustomerName,
    string TravelFolio,
    string IncidentType,
    string Severity,
    decimal ClaimAmount,
    string Description
);

public record ResolveCommercialCustomerIncidentPayload(
    int IncidentId,
    decimal IndemnificationAgreedAmount,
    string ResolutionNotes,
    string Status
);

public record CommercialPricingAuthorizationDto(
    int Id,
    int CompanyId,
    int UserId,
    string UserName,
    string UserRole,
    decimal MaxDiscountPercentageAllowed,
    decimal MinProfitMarginPercentageRequired,
    decimal MaxCreditDaysAllowed,
    bool RequiresDualApproval,
    string Observations,
    bool IsActive
);

public record ConfigureCommercialPricingAuthorizationPayload(
    int? Id,
    int UserId,
    string UserName,
    string UserRole,
    decimal MaxDiscountPercentageAllowed,
    decimal MinProfitMarginPercentageRequired,
    decimal MaxCreditDaysAllowed,
    bool RequiresDualApproval,
    string Observations
);

public record QuoteCalculationRequestPayload(
    decimal DistanceKm,
    string TravelType,
    string CargoType,
    string TripModality,
    decimal CustomPricePerKm,
    decimal LoadingCost,
    decimal UnloadingCost,
    decimal FuelSurchargePercentage,
    decimal RequestedDiscountPercentage,
    int RequestingUserId
);

public record QuoteCalculationResultDto(
    decimal DistanceKm,
    decimal EffectiveKmCharged,
    decimal PricePerKm,
    decimal BaseFreightSubtotal,
    decimal ExtraCostsSubtotal,
    decimal FuelSurchargeAmount,
    decimal DiscountAmount,
    decimal SubtotalBeforeVat,
    decimal VatAmount,
    decimal TotalQuoteAmount,
    decimal EstimatedProfitMarginPercentage,
    bool RequiresDualApproval,
    string? ApprovalJustification
);

public record CommercialPricingSummaryDto(
    int TotalActiveParameters,
    int TotalRateMatrixEntries,
    int TotalActiveCustomerAgreements,
    int TotalOpenIncidents,
    decimal TotalClaimAmountPending,
    decimal AveragePricePerKmFleet
);
