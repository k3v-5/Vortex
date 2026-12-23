namespace Vortex.Domain.Policies;

public interface IIndustrialMachineryWeighingPolicy
{
        decimal MaxTareVariationPercentageTolerance { get; }

        int HourMeterInspectionIntervalHours { get; }

        bool RequiresSemarnatManifestForCollection(bool isHazardousMaterial);

        decimal MaxAutoApprovedFerryFareAmount { get; }

        bool RequiresStrictCofeprisAndWashoutVerification(bool isFoodGrade);
}
