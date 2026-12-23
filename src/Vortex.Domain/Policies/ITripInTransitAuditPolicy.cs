using System;

namespace Vortex.Domain.Policies;

public record TripTransitPolicyResult(bool IsAllowed, string Message)
{
    public static TripTransitPolicyResult Allowed(string message = "Operación permitida por política operativa.") => new(true, message);
    public static TripTransitPolicyResult Denied(string reason) => new(false, reason);
}

public interface ITripInTransitAuditPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    decimal MaxAllowedScheduleDeviationHours { get; }
    bool RequiresMandatorySecurityInspectionCheck { get; }
    bool RequiresIso17712BoltSeals { get; }

    TripTransitPolicyResult CanModifyAssignedEquipmentInTransit(bool hasCustomsClearance, bool isUnderActiveGpsEscort);
    TripTransitPolicyResult CanReopenFinishedTrip(int daysSinceCompletion, bool isSettledOrInvoiced);
    TripTransitPolicyResult ValidateScheduleAdjustment(decimal deviationHours, string delayReasonCode, bool clientNotified);
    string GenerateAuditIntegrityDigest(string payload);
}

public class DefaultTripInTransitAuditPolicy : ITripInTransitAuditPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex - Política Estándar de Auditoría en Tránsito";
    public decimal MaxAllowedScheduleDeviationHours => 48.0m;
    public bool RequiresMandatorySecurityInspectionCheck => false;
    public bool RequiresIso17712BoltSeals => false;

    public TripTransitPolicyResult CanModifyAssignedEquipmentInTransit(bool hasCustomsClearance, bool isUnderActiveGpsEscort)
    {
        return TripTransitPolicyResult.Allowed("Modificación de equipo autorizada bajo supervisión de tráfico.");
    }

    public TripTransitPolicyResult CanReopenFinishedTrip(int daysSinceCompletion, bool isSettledOrInvoiced)
    {
        if (isSettledOrInvoiced)
        {
            return TripTransitPolicyResult.Denied("El viaje ya se encuentra liquidado o facturado. Debe solicitar autorización a Dirección Operativa.");
        }

        if (daysSinceCompletion > 7)
        {
            return TripTransitPolicyResult.Denied($"No se puede reabrir un viaje finalizado con más de 7 días de antigüedad ({daysSinceCompletion} días transcurridos).");
        }

        return TripTransitPolicyResult.Allowed("Reapertura operativa de viaje concedida.");
    }

    public TripTransitPolicyResult ValidateScheduleAdjustment(decimal deviationHours, string delayReasonCode, bool clientNotified)
    {
        if (deviationHours > MaxAllowedScheduleDeviationHours && !clientNotified)
        {
            return TripTransitPolicyResult.Denied($"Desviaciones de tiempo mayores a {MaxAllowedScheduleDeviationHours} hrs requieren notificación registrada al cliente.");
        }

        return TripTransitPolicyResult.Allowed();
    }

    public string GenerateAuditIntegrityDigest(string payload)
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmm");
        var shortPayload = payload.Length >= 8 ? payload[..8] : payload;
        return $"VTX-TRANSIT-STD-{shortPayload}-{timestamp}";
    }
}

public class StrictProfileTripInTransitAuditPolicy : ITripInTransitAuditPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Vortex - Política Especializada de Auditoría en Tránsito";
    public decimal MaxAllowedScheduleDeviationHours => 4.0m;
    public bool RequiresMandatorySecurityInspectionCheck => true;
    public bool RequiresIso17712BoltSeals => true;

    public TripTransitPolicyResult CanModifyAssignedEquipmentInTransit(bool hasCustomsClearance, bool isUnderActiveGpsEscort)
    {
        if (hasCustomsClearance)
        {
            return TripTransitPolicyResult.Denied("Bloqueo de Seguridad: No se permite modificar tracto ni remolque en viaje con despacho aduanal concluido.");
        }

        if (isUnderActiveGpsEscort)
        {
            return TripTransitPolicyResult.Denied("Seguridad Patrimonial: Viaje bajo custodia armada activa o monitoreo de alto valor. Requiere intervención del Oficial de Seguridad.");
        }

        return TripTransitPolicyResult.Allowed("Modificación de equipo autorizada con verificación de seguridad vigente.");
    }

    public TripTransitPolicyResult CanReopenFinishedTrip(int daysSinceCompletion, bool isSettledOrInvoiced)
    {
        if (isSettledOrInvoiced)
        {
            return TripTransitPolicyResult.Denied("Auditoría: Queda prohibida la reapertura de viajes liquidados o con CFDI Carta Porte 3.1 timbrado.");
        }

        if (daysSinceCompletion > 1)
        {
            return TripTransitPolicyResult.Denied($"Protocolo operativo: Solo se permite reapertura técnica dentro de las primeras 24 horas del viaje ({daysSinceCompletion} días transcurridos).");
        }

        return TripTransitPolicyResult.Allowed("Reapertura técnica autorizada bajo bitácora de seguridad.");
    }

    public TripTransitPolicyResult ValidateScheduleAdjustment(decimal deviationHours, string delayReasonCode, bool clientNotified)
    {
        if (deviationHours > MaxAllowedScheduleDeviationHours)
        {
            if (string.IsNullOrWhiteSpace(delayReasonCode) || delayReasonCode == "OTHER")
            {
                return TripTransitPolicyResult.Denied($"Regla operativa: Desviaciones mayores a {MaxAllowedScheduleDeviationHours} hrs exigen código específico de demora justificada.");
            }

            if (!clientNotified)
            {
                return TripTransitPolicyResult.Denied($"Regla operativa: Es mandatoria la notificación formal al cliente ante demoras de ruta superiores a {MaxAllowedScheduleDeviationHours} hrs.");
            }
        }

        return TripTransitPolicyResult.Allowed();
    }

    public string GenerateAuditIntegrityDigest(string payload)
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmm");
        var shortPayload = payload.Length >= 8 ? payload[..8] : payload;
        return $"VTX-TRANSIT-SPEC-{shortPayload}-{timestamp}";
    }
}
