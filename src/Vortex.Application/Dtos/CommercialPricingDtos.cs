using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record CommercialPricingQuotationDto(
    int Id,
    int CompanyId,
    string QuotationFolio,
    string CustomerCode,
    string CustomerName,
    string? CustomerContactEmail,
    string? CustomerContactPhone,
    string OriginLocationName,
    string OriginState,
    string DestinationLocationName,
    string DestinationState,
    decimal DistanceKm,
    PricingVehicleConfig VehicleConfigurationType,
    string CargoType,
    decimal WeightTons,
    decimal BaseFreightPrice,
    decimal FuelSurchargeAmount,
    decimal TollEstimateAmount,
    decimal ManeuversAmount,
    decimal AdditionalServicesAmount,
    decimal TotalFreightOffered,
    decimal EstimatedTotalCost,
    decimal TargetMarginPercent,
    decimal QuotedMarginPercent,
    string Currency,
    decimal ExchangeRate,
    int ValidityDays,
    DateTime QuotationDateUtc,
    DateTime ExpirationDateUtc,
    PricingQuotationStatus Status,
    string? AuthorizedByUser,
    DateTime? AuthorizedAtUtc,
    string? SecondAuthorizedByUser,
    DateTime? SecondAuthorizedAtUtc,
    string? RejectionReason,
    string? ConvertedToAgreementCode,
    DateTime? ConvertedAtUtc,
    string? DigitalSecurityHashSha256,
    string? TermsAndConditionsNotes,
    string? SalesRepresentativeUser,
    DateTime CreatedAtUtc,
    List<QuotationRouteStretchItemDto>? RouteStretches = null
);

public record QuotationRouteStretchItemDto(
    int Id,
    int CommercialPricingQuotationId,
    int StretchOrder,
    string OriginCity,
    string DestinationCity,
    decimal StretchDistanceKm,
    decimal TollEstimatedCost,
    decimal FuelEstimatedCost,
    decimal DriverEstimatedCost,
    decimal StretchPrice,
    bool IsEmptyReturnStretch
);

public record CreateCommercialPricingQuotationDto(
    int CompanyId,
    string CustomerCode,
    string CustomerName,
    string? CustomerContactEmail,
    string? CustomerContactPhone,
    string OriginLocationName,
    string OriginState,
    string DestinationLocationName,
    string DestinationState,
    decimal DistanceKm,
    PricingVehicleConfig VehicleConfigurationType,
    string CargoType,
    decimal WeightTons,
    decimal BaseFreightPrice,
    decimal FuelSurchargeAmount,
    decimal TollEstimateAmount,
    decimal ManeuversAmount,
    decimal AdditionalServicesAmount,
    decimal EstimatedTotalCost,
    decimal TargetMarginPercent,
    string Currency,
    decimal ExchangeRate,
    int ValidityDays,
    string? TermsAndConditionsNotes,
    string? SalesRepresentativeUser,
    List<CreateQuotationStretchDto>? Stretches = null
);

public record CreateQuotationStretchDto(
    int StretchOrder,
    string OriginCity,
    string DestinationCity,
    decimal StretchDistanceKm,
    decimal TollEstimatedCost,
    decimal FuelEstimatedCost,
    decimal DriverEstimatedCost,
    decimal StretchPrice,
    bool IsEmptyReturnStretch
);

public record CalculateRoutePricingQuoteDto(
    int CompanyId,
    string OriginLocationName,
    string OriginState,
    string DestinationLocationName,
    string DestinationState,
    decimal DistanceKm,
    PricingVehicleConfig VehicleConfigurationType,
    string CargoType,
    decimal WeightTons,
    decimal DesiredMarginPercent,
    decimal CurrentDieselPricePerLiter,
    List<string>? AdditionalServiceCodes = null
);

public record RoutePricingCalculationResultDto(
    decimal TotalDistanceKm,
    decimal BaseRatePerKm,
    decimal CalculatedBaseFreight,
    decimal EstimatedDieselCost,
    decimal EstimatedFuelSurcharge,
    decimal EstimatedTollsCost,
    decimal EstimatedManeuversCost,
    decimal TotalEstimatedCost,
    decimal SuggestedFreightPrice,
    decimal ProjectedMarginPercent,
    bool RequiresPricingApproval
);

public record AuthorizeCommercialQuotationDto(
    int QuotationId,
    string AuthorizedByUser,
    bool IsSecondLevelApproval = false,
    string? Notes = null
);

public record ConvertToCommercialAgreementDto(
    int QuotationId,
    string ConvertedByUser,
    string AgreementPrefix = "CONV"
);

public record RejectCommercialQuotationDto(
    int QuotationId,
    string RejectedByUser,
    string RejectionReason
);

public record PricingRatePerKilometerConfigDto(
    int Id,
    int CompanyId,
    string RateMatrixCode,
    PricingVehicleConfig VehicleConfiguration,
    decimal MinDistanceKm,
    decimal MaxDistanceKm,
    decimal BaseRatePerKm,
    decimal LoadedRatePerKm,
    decimal EmptyRatePerKm,
    decimal MinChargeFlatRate,
    decimal FuelIndexBasePrice,
    bool IsActive,
    DateTime EffectiveStartDateUtc,
    DateTime? EffectiveEndDateUtc,
    string? Description
);

public record CreatePricingRateConfigDto(
    int CompanyId,
    string RateMatrixCode,
    PricingVehicleConfig VehicleConfiguration,
    decimal MinDistanceKm,
    decimal MaxDistanceKm,
    decimal BaseRatePerKm,
    decimal LoadedRatePerKm,
    decimal EmptyRatePerKm,
    decimal MinChargeFlatRate,
    decimal FuelIndexBasePrice,
    string? Description
);

public record CommercialManeuverRateDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    CommercialServiceType ServiceType,
    decimal DefaultChargeAmount,
    string UnitOfMeasurement,
    bool RequiresCustomerAuthorization,
    bool IsActive,
    string? Notes
);

public record CreateCommercialManeuverRateDto(
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    CommercialServiceType ServiceType,
    decimal DefaultChargeAmount,
    string UnitOfMeasurement,
    bool RequiresCustomerAuthorization,
    string? Notes
);

public record CommercialQuotationTemplateClauseDto(
    int Id,
    int CompanyId,
    string ClauseCode,
    string Title,
    string ClauseBody,
    int DisplayOrder,
    bool IsMandatory,
    bool IsActive
);

public record CreateQuotationClauseDto(
    int CompanyId,
    string ClauseCode,
    string Title,
    string ClauseBody,
    int DisplayOrder,
    bool IsMandatory
);

public record CommercialPricingSummaryKpiDto(
    int TotalQuotationsCount,
    int PendingApprovalCount,
    int ApprovedQuotationsCount,
    int ConvertedToAgreementCount,
    int ExpiredQuotationsCount,
    decimal TotalQuotedAmount,
    decimal AverageQuotedMarginPercent,
    decimal TotalConvertedAgreementsAmount,
    int ActiveRateMatricesCount,
    int ActiveManeuverServicesCount
);
