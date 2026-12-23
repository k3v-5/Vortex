using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultImssFiscalAuditPolicy : IImssFiscalAuditPolicy
{
    public decimal SbcVarianceThresholdMxn => 1.00m; 
    public bool RequireStrictTaxIdValidation => true;
    public bool EnforceAnnualAdjustmentDeadline => true;
    public int MaximumAllowedLayoutColumns => 60;
    public bool RequirePacSignatureVerificationOnIngest => true;
    public int MaxDaysToReconcileSatCancellation => 30;
}

public class StrictProfileImssFiscalAuditPolicy : IImssFiscalAuditPolicy
{
    public decimal SbcVarianceThresholdMxn => 0.00m; 
    public bool RequireStrictTaxIdValidation => true;
    public bool EnforceAnnualAdjustmentDeadline => true;
    public int MaximumAllowedLayoutColumns => 100;
    public bool RequirePacSignatureVerificationOnIngest => true;
    public int MaxDaysToReconcileSatCancellation => 15; 
}
