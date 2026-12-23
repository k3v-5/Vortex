using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITireLifecycleAndRetreadPolicy
{
        (TireWearSemaphoreStatus Status, bool CanContinueRunning, string? AlertMessage) EvaluateTireSafetyThreshold(
        decimal currentDepthMm, decimal pressurePsi, string position);

        (bool IsEligible, string? Reason) ValidateRetreadEligibility(
        int currentRetreadCycles, decimal casingAgeYears, bool hasCrownOrSidewallDamage);

        decimal CalculateScrapSalvageValue(decimal initialCost, int lifecyclesCompleted);

        decimal GetRecommendedPressurePsi(string axleType);
}
