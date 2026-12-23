using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record FuelSurchargeCalculationResult(
    decimal BasePrice,
    decimal CurrentPrice,
    decimal PriceDelta,
    decimal SurchargePercentage,
    string IndexFrequency,
    string Description
);

public record LayoverCalculationResult(
    int TotalHoursRequested,
    int FreeGraceHours,
    int BillableHours,
    decimal HourlyRate,
    decimal TotalLayoverCharge,
    string Notes
);

public record MarginAuthorizationResult(
    bool IsAuthorized,
    bool RequiresSpecialApproval,
    decimal MinimumAllowedMargin,
    decimal ActualMargin,
    string Reason
);

public record CommercialQuotationRequest(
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
    string Currency,
    decimal ExchangeRate,
    decimal EstimatedOperatingCost,
    decimal AdditionalAccessorials
);

public record FreightQuotationResult(
    decimal BaseFreightRate,
    string Currency,
    decimal DistanceKm,
    string VehicleConfiguration,
    decimal TollsAmount,
    bool TollsIncludedInBaseRate,
    decimal TollsBillableAmount,
    decimal FuelSurchargePercentage,
    decimal FuelSurchargeAmount,
    int LayoverHoursRequested,
    int LayoverFreeGraceHours,
    int LayoverBillableHours,
    decimal LayoverHourlyRate,
    decimal LayoverTotalCharge,
    decimal ArmedEscortCharge,
    bool ArmedEscortMandatory,
    decimal AdditionalAccessorials,
    decimal SubtotalBeforeTax,
    decimal VatRate,
    decimal VatAmount,
    decimal VatWithholdingRate,
    decimal VatWithholdingAmount,
    decimal TotalQuotationAmount,
    decimal EstimatedOperatingCost,
    decimal ProjectedProfitMarginPercentage,
    decimal MinimumRequiredProfitMargin,
    bool RequiresManagerAuthorization,
    string AuthorizationStatus,
    string PolicyApplied,
    string SummaryNotes
);

public interface ICommercialPricingPolicy
{
    string PolicyName { get; }
    decimal GetDefaultHourlyLayoverRate();
    int GetFreeGraceHours();
    decimal GetBaseDieselReferencePrice();
    decimal GetArmedEscortSurcharge(string corridorOrRoute, bool isHighRiskCorridor);
    FuelSurchargeCalculationResult CalculateFuelSurcharge(decimal currentDieselPrice, decimal baseDieselPrice);
    LayoverCalculationResult CalculateLayoverCharge(int layoverHours, decimal customHourlyRate = 0);
    MarginAuthorizationResult ValidateRateAuthorization(decimal profitMarginPercentage);
    FreightQuotationResult CalculateQuotation(CommercialQuotationRequest request);

    decimal MinimumTargetMarginPercent { get; }
    int DefaultQuotationValidityDays { get; }
    bool RequiresDualApprovalForLowMargin { get; }
    decimal HazmatSurchargePercent { get; }
    decimal ReeferSurchargePercent { get; }
    bool RequiresTaxComplianceCheckForAgreement { get; }
    bool ValidateQuotationMargin(CommercialPricingQuotation quotation, out string validationError);
    bool ValidateAgreementConversion(CommercialPricingQuotation quotation, out string validationError);
    decimal CalculateFuelSurcharge(decimal distanceKm, decimal currentFuelPrice, decimal baseFuelPrice);
}
