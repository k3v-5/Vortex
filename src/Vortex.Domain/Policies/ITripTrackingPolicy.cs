using System;

namespace Vortex.Domain.Policies;

public interface ITripTrackingPolicy
{
    bool StrictCtpatSecurityProtocols { get; }

    (bool IsDelayed, int DelayMinutes, string? AlertMessage) EvaluateCheckpointEta(DateTime? plannedArrivalUtc, DateTime? actualArrivalUtc);

    (bool IsSpeeding, string? AlertMessage) EvaluateSpeed(decimal speedKph);

    (bool IsDeviated, string? AlertMessage) EvaluateRouteDeviation(decimal deviationMeters);

    (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateTripClosure(bool hasPanicAlert, bool hasUnresolvedCriticalIncidents, bool isDualAuthorized);
}
