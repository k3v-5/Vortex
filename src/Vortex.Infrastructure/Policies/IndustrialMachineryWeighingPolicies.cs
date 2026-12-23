using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultIndustrialMachineryWeighingPolicy : IIndustrialMachineryWeighingPolicy
{
    public decimal MaxTareVariationPercentageTolerance => 2.0m;

    public int HourMeterInspectionIntervalHours => 50;

    public bool RequiresSemarnatManifestForCollection(bool isHazardousMaterial)
    {
        return isHazardousMaterial;
    }

    public decimal MaxAutoApprovedFerryFareAmount => 8000m;

    public bool RequiresStrictCofeprisAndWashoutVerification(bool isFoodGrade)
    {
        return isFoodGrade;
    }
}

public class StrictProfileIndustrialMachineryWeighingPolicy : IIndustrialMachineryWeighingPolicy
{
    public decimal MaxTareVariationPercentageTolerance => 0.5m;

    public int HourMeterInspectionIntervalHours => 8;

    public bool RequiresSemarnatManifestForCollection(bool isHazardousMaterial)
    {
        return true; 
    }

    public decimal MaxAutoApprovedFerryFareAmount => 4000m;

    public bool RequiresStrictCofeprisAndWashoutVerification(bool isFoodGrade)
    {
        return true; 
    }
}
