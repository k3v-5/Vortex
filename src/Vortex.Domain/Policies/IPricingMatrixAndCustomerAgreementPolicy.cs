namespace Vortex.Domain.Policies;

public interface IPricingMatrixAndCustomerAgreementPolicy
{
    int CompanyId { get; }
    decimal MinimumTargetProfitMarginPercentage { get; }
    decimal MinimumKmChargeThreshold { get; }
    decimal MaxUnauthorizedDiscountPercentage { get; }
    int MaxDefaultCreditDays { get; }
    decimal DefaultBasePricePerKm { get; }

    (bool IsValid, string? ErrorMessage) ValidateRateMargin(decimal pricePerKm, decimal driverCostPerKm, decimal expectedMarginPct);
    (bool RequiresDualApproval, string? Justification) EvaluateDiscountAuthorization(decimal requestedDiscountPct, decimal userMaxDiscountPct);
    decimal CalculateFuelSurcharge(decimal baseFreightAmount, decimal fuelSurchargePercentage);
    decimal CalculateQuoteTotal(decimal distanceKm, decimal pricePerKm, decimal loadingCost, decimal unloadingCost, decimal fuelSurchargePct, decimal discountPct);
}
