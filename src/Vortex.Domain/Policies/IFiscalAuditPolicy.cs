using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IFiscalAuditPolicy
{
        decimal MaxCentTolerance { get; }

        bool BlockPresumedEfos { get; }

        bool RequireLegalClearanceForBlacklist { get; }

        decimal HighValueThresholdForRealtimeSatCheck { get; }

        (string DiscrepancyType, string RiskLevel, string Recommendation) EvaluateDiscrepancy(
        decimal satAmount,
        decimal erpAmount,
        string satStatus,
        string erpStatus,
        SatBlacklistRecord? blacklistMatch);

        (bool IsBlocked, string RiskLevel, string BlockingReason) EvaluateVendorRisk(
        string rfc,
        SatBlacklistRecord? blacklistMatch,
        int activeCancelledSatInvoicesCount,
        decimal exposureAmount);
}
