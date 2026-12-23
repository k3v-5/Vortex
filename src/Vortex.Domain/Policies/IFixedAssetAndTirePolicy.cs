using System;

namespace Vortex.Domain.Policies;

public record TireSafetyEvaluationResult(
    bool IsOperable,
    bool RequiresImmediateAction,
    string SafetyStatus, 
    decimal MinimumAllowedTreadDepthMm,
    decimal RecommendedAlertTreadDepthMm,
    string Message
);

public record TireMountingEligibilityResult(
    bool IsAllowed,
    string Reason,
    string AuthorizedAxleType 
);

public record InsuranceAlertEvaluationResult(
    bool IsValid,
    bool NeedsRenewalAlert,
    int DaysUntilExpiration,
    string AlertLevel, 
    string WarningMessage
);

public record AssetDepreciationCalculationResult(
    decimal AnnualRatePercentage,
    decimal MonthlyDepreciationAmount,
    decimal NewAccumulatedDepreciation,
    decimal NewCurrentBookValue,
    bool IsFullyDepreciated
);

public interface IFixedAssetAndTirePolicy
{
    string PolicyName { get; }

        decimal GetAnnualDepreciationRate(string assetType);

        AssetDepreciationCalculationResult CalculateMonthlyDepreciation(
        decimal moi,
        decimal residualValue,
        decimal accumulatedDepreciation,
        string assetType);

        TireSafetyEvaluationResult EvaluateTireSafety(
        decimal currentTreadDepthMm,
        string axlePosition,
        int retreadCount,
        bool isSteerAxle);

        TireMountingEligibilityResult ValidateTireMounting(
        string axlePosition,
        bool isSteerAxle,
        int retreadCount,
        string tireType);

        InsuranceAlertEvaluationResult EvaluateInsurancePolicyValidity(
        DateTime expirationDateUtc,
        DateTime currentDateUtc);
}
