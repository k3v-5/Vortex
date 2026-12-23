using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IRoutePlanningPolicy
{
    int CompanyId { get; }
    decimal MaxAllowedDistanceDeviationPercentage { get; }
    bool AllowNightDrivingOnCriticalRoutes { get; }
    bool RequireSupervisorApprovalForRouteActivation { get; }
    int MaxGeofenceStopRadiusMeters { get; }
    int LegTimeToleranceMinutes { get; }

    bool IsDistanceDeviationAcceptable(decimal plannedKm, decimal actualKm);
    bool CanExecuteRouteAtTime(bool isCriticalRoute, DateTime departureUtc);
    bool ValidateRouteForApproval(MasterRoute route, out string validationError);
}
