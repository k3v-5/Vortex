using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTireLifecyclePolicy : ITireLifecyclePolicy
{
    public virtual decimal GetCriticalMinimumTreadDepthMm(int companyId) => 3.0m;

    public virtual decimal GetWarningTreadDepthMm(int companyId) => 5.0m;

    public virtual decimal GetMaxDualMateDepthVarianceMm(int companyId) => 3.0m;

    public virtual int GetMaxRetreadCyclesAllowed(int companyId) => 2;

    public virtual bool AllowRetreadOnSteerAxles(int companyId) => false; 

    public virtual string DetermineWearStatus(decimal averageDepthMm, int companyId)
    {
        if (averageDepthMm <= GetCriticalMinimumTreadDepthMm(companyId))
            return "ROJO_RETIRO_INMEDIATO";
        if (averageDepthMm <= GetWarningTreadDepthMm(companyId))
            return "AMARILLO_PRECAUCION";
        return "VERDE_OPTIMO";
    }

    public virtual bool ValidateDualPairing(decimal depthTire1Mm, decimal depthTire2Mm, int companyId, out decimal variance)
    {
        variance = Math.Abs(depthTire1Mm - depthTire2Mm);
        return variance <= GetMaxDualMateDepthVarianceMm(companyId);
    }
}

public class StrictProfileTireLifecyclePolicy : DefaultTireLifecyclePolicy
{
    public override decimal GetCriticalMinimumTreadDepthMm(int companyId) => 4.5m;

    public override decimal GetWarningTreadDepthMm(int companyId) => 6.5m;

    public override decimal GetMaxDualMateDepthVarianceMm(int companyId) => 1.5m;

    public override int GetMaxRetreadCyclesAllowed(int companyId) => 1;

    public override bool AllowRetreadOnSteerAxles(int companyId) => false;
}
