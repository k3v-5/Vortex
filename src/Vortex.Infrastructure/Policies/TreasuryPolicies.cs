using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTreasuryReconciliationPolicy : ITreasuryReconciliationPolicy
{
    public decimal GetMaxUnreconciledToleranceThreshold() => 5.00m;

    public decimal GetDualAuthorizationTransferThreshold() => 100000.00m;

    public bool RequireImssCertificateAttachment(int daysAuthorized) => daysAuthorized > 3;

    public bool EnforceDailyTreasuryCutoff() => false;

    public bool RequireInvestigationForDevolucionSpei(decimal amount) => amount > 10000.00m;
}

public class StrictProfileTreasuryReconciliationPolicy : ITreasuryReconciliationPolicy
{
    public decimal GetMaxUnreconciledToleranceThreshold() => 0.00m;

    public decimal GetDualAuthorizationTransferThreshold() => 25000.00m;

    public bool RequireImssCertificateAttachment(int daysAuthorized) => true;

    public bool EnforceDailyTreasuryCutoff() => true;

    public bool RequireInvestigationForDevolucionSpei(decimal amount) => true;
}
