using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ICommercialPortalPolicy
{
    int StandardCreditDaysAllowed { get; }
    decimal MaximumStandardCreditLimit { get; }
    int IncidentResolutionSlaHours { get; }
    bool RequiresStrictPodBeforeBilling { get; }
    bool RequiresPurchaseOrderToStamp { get; }

        bool EvaluateCreditEligibility(decimal currentBalance, decimal requestedAmount, decimal creditLimit, int overdueDays, out string reason);

        bool ValidateDeliveryEvidence(B2bDeliveryEvidence evidence, out string failureReason);
}
