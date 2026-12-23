using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultRoutePlanningPolicy : IRoutePlanningPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public decimal MaxAllowedDistanceDeviationPercentage => 10.0m;
    public bool AllowNightDrivingOnCriticalRoutes => true;
    public bool RequireSupervisorApprovalForRouteActivation => false;
    public int MaxGeofenceStopRadiusMeters => 300;
    public int LegTimeToleranceMinutes => 45;

    public bool IsDistanceDeviationAcceptable(decimal plannedKm, decimal actualKm)
    {
        if (plannedKm <= 0) return true;
        var diff = Math.Abs(actualKm - plannedKm);
        var pct = (diff / plannedKm) * 100m;
        return pct <= MaxAllowedDistanceDeviationPercentage;
    }

    public bool CanExecuteRouteAtTime(bool isCriticalRoute, DateTime departureUtc)
    {

        return true;
    }

    public bool ValidateRouteForApproval(MasterRoute route, out string validationError)
    {
        if (string.IsNullOrWhiteSpace(route.RouteCode))
        {
            validationError = "El código de ruta no puede estar vacío.";
            return false;
        }

        if (route.TotalDistanceKm <= 0)
        {
            validationError = "La distancia total de la ruta debe ser mayor a 0 km.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }
}
