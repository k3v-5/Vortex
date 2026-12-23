using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTripTrackingPolicy : ITripTrackingPolicy
{
    public bool StrictCtpatSecurityProtocols => false;

    public (bool IsDelayed, int DelayMinutes, string? AlertMessage) EvaluateCheckpointEta(DateTime? plannedArrivalUtc, DateTime? actualArrivalUtc)
    {
        if (!plannedArrivalUtc.HasValue || !actualArrivalUtc.HasValue)
            return (false, 0, null);

        var diff = (int)(actualArrivalUtc.Value - plannedArrivalUtc.Value).TotalMinutes;
        if (diff > 30)
        {
            return (true, diff, $"Demora operativa de {diff} minutos respecto al itinerario programado.");
        }

        return (false, Math.Max(0, diff), null);
    }

    public (bool IsSpeeding, string? AlertMessage) EvaluateSpeed(decimal speedKph)
    {
        if (speedKph > 95m)
        {
            return (true, $"Exceso de velocidad: {speedKph:F1} km/h supera el límite normativo de 95.0 km/h");
        }

        return (false, null);
    }

    public (bool IsDeviated, string? AlertMessage) EvaluateRouteDeviation(decimal deviationMeters)
    {
        if (deviationMeters > 1500m)
        {
            return (true, $"Desvío de ruta detectado: {deviationMeters:F0} m.");
        }

        return (false, null);
    }

    public (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateTripClosure(bool hasPanicAlert, bool hasUnresolvedCriticalIncidents, bool isDualAuthorized)
    {
        if (hasPanicAlert)
        {
            return (false, "TRACKING_PANIC_ALERT_ACTIVE", "No se puede concluir el viaje mientras la alerta de pánico permanezca activa.");
        }

        if (hasUnresolvedCriticalIncidents)
        {
            return (false, "TRACKING_CRITICAL_INCIDENTS_UNRESOLVED", "Existen incidencias críticas no resueltas en el viaje.");
        }

        return (true, null, null);
    }
}

public class StrictProfileTripTrackingPolicy : ITripTrackingPolicy
{
    public bool StrictCtpatSecurityProtocols => true;

    public (bool IsDelayed, int DelayMinutes, string? AlertMessage) EvaluateCheckpointEta(DateTime? plannedArrivalUtc, DateTime? actualArrivalUtc)
    {
        if (!plannedArrivalUtc.HasValue || !actualArrivalUtc.HasValue)
            return (false, 0, null);

        var diff = (int)(actualArrivalUtc.Value - plannedArrivalUtc.Value).TotalMinutes;
        if (diff > 15)
        {
            return (true, diff, $"[TRACKING_STRICT_SLA_EXCEEDED] Alerta Seguridad: Retraso no justificado de {diff} minutos en punto de control.");
        }

        return (false, Math.Max(0, diff), null);
    }

    public (bool IsSpeeding, string? AlertMessage) EvaluateSpeed(decimal speedKph)
    {
        if (speedKph > 80m)
        {
            return (true, $"[TRACKING_SPEED_LIMIT_EXCEEDED] Alerta de seguridad estricta: {speedKph:F1} km/h excede el límite máximo de 80 km/h.");
        }

        return (false, null);
    }

    public (bool IsDeviated, string? AlertMessage) EvaluateRouteDeviation(decimal deviationMeters)
    {
        if (deviationMeters > 500m)
        {
            return (true, $"[TRACKING_UNAUTHORIZED_ROUTE_DEVIATION] Desvío de ruta no autorizado: {deviationMeters:F0} m.");
        }

        return (false, null);
    }

    public (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateTripClosure(bool hasPanicAlert, bool hasUnresolvedCriticalIncidents, bool isDualAuthorized)
    {
        if (hasPanicAlert)
        {
            return (false, "TRACKING_PANIC_ALERT_ACTIVE", "Protocolo de Seguridad Activo: Botón de pánico no desactivado.");
        }

        if (hasUnresolvedCriticalIncidents)
        {
            return (false, "TRACKING_CRITICAL_INCIDENTS_UNRESOLVED", "Protocolo Seguridad: Debe resolver todas las incidencias antes del cierre formal.");
        }

        if (!isDualAuthorized)
        {
            return (false, "TRACKING_DUAL_CLOSURE_REQUIRED", "Auditoría de seguridad requiere doble firma autorizada para cierre de viaje.");
        }

        return (true, null, null);
    }
}
