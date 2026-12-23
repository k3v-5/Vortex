using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialPricing.DTOs;

public record CommercialAgreementDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string AgreementType,
    string Currency,
    decimal AgreedFixExchangeRate,
    int CreditDays,
    decimal CreditLimit,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    string PaymentTermCondition,
    bool AppliesFuelSurcharge,
    decimal BaseDieselPrice,
    int FreeGraceHoursLoading,
    int FreeGraceHoursUnloading,
    decimal LayoverHourlyRate,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string Notes,
    int ActiveRoutesCount
);

public record CreateCommercialAgreementDto(
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string AgreementType,
    string Currency,
    decimal AgreedFixExchangeRate,
    int CreditDays,
    decimal CreditLimit,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    string PaymentTermCondition,
    bool AppliesFuelSurcharge,
    decimal BaseDieselPrice,
    int FreeGraceHoursLoading,
    int FreeGraceHoursUnloading,
    decimal LayoverHourlyRate,
    string Notes
);

public record RouteRateItemDto(
    int Id,
    int CompanyId,
    int CommercialAgreementId,
    string AgreementFolio,
    string CustomerName,
    string RouteCode,
    string OriginState,
    string OriginCity,
    string DestinationState,
    string DestinationCity,
    string RouteDescription,
    decimal DistanceKm,
    string VehicleConfiguration,
    decimal BaseFreightRate,
    string Currency,
    decimal TollsAmount,
    bool TollsIncludedInBaseRate,
    decimal EmptyMovementRate,
    decimal RatePerTonOrPallet,
    decimal TargetProfitMarginPercentage,
    decimal EstimatedCostAmount,
    bool RequiresManagerAuthorization,
    string Status,
    string? AuthorizationNotes
);

public record CreateRouteRateItemDto(
    int CommercialAgreementId,
    string RouteCode,
    string OriginState,
    string OriginCity,
    string DestinationState,
    string DestinationCity,
    decimal DistanceKm,
    string VehicleConfiguration,
    decimal BaseFreightRate,
    string Currency,
    decimal TollsAmount,
    bool TollsIncludedInBaseRate,
    decimal EmptyMovementRate,
    decimal RatePerTonOrPallet,
    decimal TargetProfitMarginPercentage,
    decimal EstimatedCostAmount,
    string? AuthorizationNotes
);

public record RateAccessorialChargeDto(
    int Id,
    int CompanyId,
    int CommercialAgreementId,
    string ChargeCode,
    string ChargeDescription,
    string ChargeType,
    decimal UnitAmount,
    string Currency,
    bool IsMandatory,
    decimal FreeUnitsIncluded,
    string Notes
);

public record FuelSurchargeMatrixDto(
    int Id,
    int CompanyId,
    int CommercialAgreementId,
    string IndexName,
    string UpdateFrequency,
    decimal BaseDieselPrice,
    decimal CurrentDieselPrice,
    decimal PercentageStepPerWeightUnit,
    decimal CalculatedSurchargePercentage,
    DateTime EffectiveFromDateUtc,
    DateTime EffectiveToDateUtc,
    string Status
);

public record CommercialQuotationInputDto(
    decimal BaseFreightRate,
    decimal DistanceKm,
    string VehicleConfiguration,
    decimal TollsAmount,
    bool TollsIncludedInBaseRate,
    decimal CurrentDieselPrice,
    decimal BaseDieselPrice,
    int LayoverHours,
    bool RequiresArmedEscort,
    string CorridorOrRoute,
    string Currency = "MXN",
    decimal ExchangeRate = 20.00m,
    decimal EstimatedOperatingCost = 0m,
    decimal AdditionalAccessorials = 0m
);

public record CommercialPricingDashboardSummaryDto(
    int TotalAgreements,
    int ActiveAgreements,
    int PendingAuthorizationAgreements,
    int TotalRoutes,
    decimal AverageProfitMarginPercentage,
    decimal CurrentNationalAverageDieselPrice,
    int QuotesGeneratedThisMonth,
    string ActivePolicyName
);
