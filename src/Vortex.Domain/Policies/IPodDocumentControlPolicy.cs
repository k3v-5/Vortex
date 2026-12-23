using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IPodDocumentControlPolicy
{
    bool RequiresPhysicalStampVerification { get; }
    bool AllowBillingWithPartialDocuments { get; }
    int MaxAllowedDiscrepancies { get; }

    (bool IsValid, string Reason) ValidateCompleteness(
        TripDocumentPackage package,
        IEnumerable<DeliveryProofDocument> proofs,
        IEnumerable<ClientDocumentRequirement> requirements);

    (bool CanRelease, string Reason) CanReleaseForBilling(
        TripDocumentPackage package,
        IEnumerable<DeliveryProofDocument> proofs,
        IEnumerable<ClientDocumentRequirement> requirements);
}
