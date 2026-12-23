namespace Vortex.Domain.Policies;

public interface ISpecializedDispatchPolicy
{
    decimal GetMaxAllowedFreeHoursAtClient(int companyId);
    decimal GetHourlyDemurrageCharge(int companyId);
    bool RequiresSupervisorAuthForReverseLogistics(int companyId);
    decimal GetMaxFuelVariancePercentage(int companyId);
    int GetMinGpsSignalIntervalMinutes(int companyId);
    bool RequiresTollReceiptValidation(int companyId);
    decimal CalculateExtraDieselLiters(decimal distanceKm, decimal benchmarkKmPerLiter, decimal roadDifficultyFactor);
}
