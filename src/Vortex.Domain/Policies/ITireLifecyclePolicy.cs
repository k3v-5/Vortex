namespace Vortex.Domain.Policies;

public interface ITireLifecyclePolicy
{
    decimal GetCriticalMinimumTreadDepthMm(int companyId);
    decimal GetWarningTreadDepthMm(int companyId);
    decimal GetMaxDualMateDepthVarianceMm(int companyId);
    int GetMaxRetreadCyclesAllowed(int companyId);
    bool AllowRetreadOnSteerAxles(int companyId);
    string DetermineWearStatus(decimal averageDepthMm, int companyId);
    bool ValidateDualPairing(decimal depthTire1Mm, decimal depthTire2Mm, int companyId, out decimal variance);
}
