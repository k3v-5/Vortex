namespace Vortex.Domain.Policies;

public interface ICommercialAgreementsPricingPolicy
{
    decimal MinimumRequiredProfitMarginPercentage { get; }
    decimal MaxAllowedDiscountWithoutExecutiveApproval { get; }
    int MaxQuoteValidityDays { get; }
    bool RequireFormalContractForBillingAboveThreshold { get; }
    decimal FormalContractThresholdAmount { get; }
    bool MandatoryTollInclusionInFreightCalculation { get; }
    decimal MaximumDemurrageFreeHours { get; }

    bool IsMarginAcceptable(decimal profitMarginPercentage);
    bool RequiresDualApproval(decimal requestedDiscountPercentage);
}
