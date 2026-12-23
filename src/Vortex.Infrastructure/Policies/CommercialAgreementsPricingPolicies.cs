using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCommercialAgreementsPricingPolicy : ICommercialAgreementsPricingPolicy
{
    public decimal MinimumRequiredProfitMarginPercentage => 15.0m;
    public decimal MaxAllowedDiscountWithoutExecutiveApproval => 10.0m;
    public int MaxQuoteValidityDays => 15;
    public bool RequireFormalContractForBillingAboveThreshold => true;
    public decimal FormalContractThresholdAmount => 100000m;
    public bool MandatoryTollInclusionInFreightCalculation => false;
    public decimal MaximumDemurrageFreeHours => 4m;

    public bool IsMarginAcceptable(decimal profitMarginPercentage) =>
        profitMarginPercentage >= MinimumRequiredProfitMarginPercentage;

    public bool RequiresDualApproval(decimal requestedDiscountPercentage) =>
        requestedDiscountPercentage > MaxAllowedDiscountWithoutExecutiveApproval;
}

public class StrictProfileCommercialAgreementsPricingPolicy : ICommercialAgreementsPricingPolicy
{
    public decimal MinimumRequiredProfitMarginPercentage => 22.0m;
    public decimal MaxAllowedDiscountWithoutExecutiveApproval => 5.0m;
    public int MaxQuoteValidityDays => 30;
    public bool RequireFormalContractForBillingAboveThreshold => true;
    public decimal FormalContractThresholdAmount => 50000m;
    public bool MandatoryTollInclusionInFreightCalculation => true;
    public decimal MaximumDemurrageFreeHours => 2m;

    public bool IsMarginAcceptable(decimal profitMarginPercentage) =>
        profitMarginPercentage >= MinimumRequiredProfitMarginPercentage;

    public bool RequiresDualApproval(decimal requestedDiscountPercentage) =>
        requestedDiscountPercentage > MaxAllowedDiscountWithoutExecutiveApproval;
}
