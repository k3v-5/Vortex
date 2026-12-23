using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record DryRunChargeResult(
    bool IsChargeable,
    decimal ChargeAmountMxn,
    double ChargePercentage,
    string Message);

public record TripProfitabilityEvaluationResult(
    decimal GrossProfitMxn,
    double ProfitMarginPercent,
    decimal MarginPerKm,
    string EvaluationCategory, 
    bool MeetsCompanyTarget,
    string Message);

public record BorderSecurityComplianceResult(
    bool CanCross,
    IReadOnlyList<string> MissingRequirements,
    string SecurityLevel); 

public interface IBorderCrossingPolicy
{
    DryRunChargeResult CalculateDryRunCharge(
        BorderCrossingTransfer transfer,
        string reason);

    TripProfitabilityEvaluationResult EvaluateTripProfitability(
        decimal totalRevenueMxn,
        decimal totalDirectCostsMxn,
        double totalDistanceKm);

    BorderSecurityComplianceResult ValidateCrossingReadiness(
        BorderCrossingTransfer transfer);
}
