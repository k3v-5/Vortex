using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileRoutePlanningPolicy : IRoutePlanningPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public decimal MaxAllowedDistanceDeviationPercentage => 3.0m; 
    public bool AllowNightDrivingOnCriticalRoutes => false; 
    public bool RequireSupervisorApprovalForRouteActivation => true; 
    public int MaxGeofenceStopRadiusMeters => 100; 
    public int LegTimeToleranceMinutes => 15; 

    public bool IsDistanceDeviationAcceptable(decimal plannedKm, decimal actualKm)
    {
        if (plannedKm <= 0) return true;
        var diff = Math.Abs(actualKm - plannedKm);
        var pct = (diff / plannedKm) * 100m;
        return pct <= MaxAllowedDistanceDeviationPercentage;
    }

    public bool CanExecuteRouteAtTime(bool isCriticalRoute, DateTime departureUtc)
    {
        if (!isCriticalRoute) return true;

        var hour = departureUtc.Hour;
        if (hour >= 22 || hour < 5)
        {
            return false;
        }

        return true;
    }

    public bool ValidateRouteForApproval(MasterRoute route, out string validationError)
    {
        if (string.IsNullOrWhiteSpace(route.RouteCode))
        {
            validationError = "[POLÍTICA Seguridad] El código de ruta es obligatorio y debe seguir nomenclatura corporativa.";
            return false;
        }

        if (route.TotalDistanceKm <= 0)
        {
            validationError = "[POLÍTICA Seguridad] Kilometraje de ruta no válido.";
            return false;
        }

        if (RequireSupervisorApprovalForRouteActivation && string.IsNullOrWhiteSpace(route.ApprovedByUser))
        {
            validationError = "[POLÍTICA Seguridad] La activación de la ruta requiere firma y aprobación obligatoria del supervisor de seguridad vial.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }
}
