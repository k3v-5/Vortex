using System;

namespace Vortex.Domain.Policies;

public interface ITreasuryReconciliationPolicy
{
        decimal GetMaxUnreconciledToleranceThreshold();

        decimal GetDualAuthorizationTransferThreshold();

        bool RequireImssCertificateAttachment(int daysAuthorized);

        bool EnforceDailyTreasuryCutoff();

        bool RequireInvestigationForDevolucionSpei(decimal amount);
}
