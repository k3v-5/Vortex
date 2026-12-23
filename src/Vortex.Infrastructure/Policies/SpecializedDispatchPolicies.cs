using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultSpecializedDispatchPolicy : ISpecializedDispatchPolicy
{
    public virtual decimal GetMaxAllowedFreeHoursAtClient(int companyId) => 12.0m;

    public virtual decimal GetHourlyDemurrageCharge(int companyId) => 350.0m;

    public virtual bool RequiresSupervisorAuthForReverseLogistics(int companyId) => false;

    public virtual decimal GetMaxFuelVariancePercentage(int companyId) => 5.0m;

    public virtual int GetMinGpsSignalIntervalMinutes(int companyId) => 30;

    public virtual bool RequiresTollReceiptValidation(int companyId) => false;

    public virtual decimal CalculateExtraDieselLiters(decimal distanceKm, decimal benchmarkKmPerLiter, decimal roadDifficultyFactor)
    {
        if (benchmarkKmPerLiter <= 0) benchmarkKmPerLiter = 2.5m;
        var baseLiters = distanceKm / benchmarkKmPerLiter;
        var factor = Math.Max(1.0m, roadDifficultyFactor);
        return Math.Round(baseLiters * (factor - 1.0m), 2);
    }
}

public class StrictProfileDispatchPolicy : DefaultSpecializedDispatchPolicy
{
    public override decimal GetMaxAllowedFreeHoursAtClient(int companyId) => 6.0m; 

    public override decimal GetHourlyDemurrageCharge(int companyId) => 750.0m; 

    public override bool RequiresSupervisorAuthForReverseLogistics(int companyId) => true; 

    public override decimal GetMaxFuelVariancePercentage(int companyId) => 2.5m; 

    public override int GetMinGpsSignalIntervalMinutes(int companyId) => 10; 

    public override bool RequiresTollReceiptValidation(int companyId) => true;

    public override decimal CalculateExtraDieselLiters(decimal distanceKm, decimal benchmarkKmPerLiter, decimal roadDifficultyFactor)
    {
        if (benchmarkKmPerLiter <= 0) benchmarkKmPerLiter = 2.2m;
        var baseLiters = distanceKm / benchmarkKmPerLiter;
        var factor = Math.Max(1.05m, roadDifficultyFactor); 
        return Math.Round(baseLiters * (factor - 1.0m), 2);
    }
}
