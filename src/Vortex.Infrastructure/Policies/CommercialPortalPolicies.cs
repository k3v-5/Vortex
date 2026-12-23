using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCommercialPortalPolicy : ICommercialPortalPolicy
{
    public int StandardCreditDaysAllowed => 30;
    public decimal MaximumStandardCreditLimit => 500000.00m;
    public int IncidentResolutionSlaHours => 48;
    public bool RequiresStrictPodBeforeBilling => true;
    public bool RequiresPurchaseOrderToStamp => false;

    public bool EvaluateCreditEligibility(decimal currentBalance, decimal requestedAmount, decimal creditLimit, int overdueDays, out string reason)
    {
        if (overdueDays > 45)
        {
            reason = $"Cuenta bloqueada por saldo vencido de {overdueDays} días (límite permitido: 45 días).";
            return false;
        }

        if (currentBalance + requestedAmount > creditLimit && creditLimit > 0)
        {
            reason = $"Límite de crédito excedido: Balance actual ${currentBalance:N2} + Solicitud ${requestedAmount:N2} supera el límite de ${creditLimit:N2}.";
            return false;
        }

        reason = "Crédito aprobado conforme a política comercial estándar.";
        return true;
    }

    public bool ValidateDeliveryEvidence(B2bDeliveryEvidence evidence, out string failureReason)
    {
        if (evidence == null)
        {
            failureReason = "La evidencia de entrega no puede ser nula.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(evidence.ReceiverPersonName))
        {
            failureReason = "Se requiere el nombre legible de la persona que recibe la mercancía.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(evidence.FileSha256Hash) || evidence.FileSha256Hash.Length < 32)
        {
            failureReason = "La evidencia digital carece de firma criptográfica Integridad válida.";
            return false;
        }

        failureReason = string.Empty;
        return true;
    }
}

public class StrictProfileCommercialPortalPolicy : ICommercialPortalPolicy
{
    public int StandardCreditDaysAllowed => 15;
    public decimal MaximumStandardCreditLimit => 2000000.00m;
    public int IncidentResolutionSlaHours => 24;
    public bool RequiresStrictPodBeforeBilling => true;
    public bool RequiresPurchaseOrderToStamp => true;

    public bool EvaluateCreditEligibility(decimal currentBalance, decimal requestedAmount, decimal creditLimit, int overdueDays, out string reason)
    {
        if (overdueDays > 15)
        {
            reason = $"Bloqueo estricto Seguridad: La cuenta presenta facturas vencidas con más de {overdueDays} días de retraso.";
            return false;
        }

        if (currentBalance + requestedAmount > creditLimit && creditLimit > 0)
        {
            reason = $"Límite corporativo excedido: Solicitud excede el techo autorizado de ${creditLimit:N2}.";
            return false;
        }

        reason = "Línea de crédito autorizada bajo programa corporativo preferencial.";
        return true;
    }

    public bool ValidateDeliveryEvidence(B2bDeliveryEvidence evidence, out string failureReason)
    {
        if (evidence == null)
        {
            failureReason = "Evidencia nula.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(evidence.ReceiverPersonName) || evidence.ReceiverPersonName.Length < 4)
        {
            failureReason = "Nombre completo de receptor requerido con identificación oficial.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(evidence.FileSha256Hash) || evidence.FileSha256Hash.Length != 64)
        {
            failureReason = "Hash criptográfico Integridad no cumple con estándar de 64 caracteres.";
            return false;
        }

        if (!evidence.Latitude.HasValue || !evidence.Longitude.HasValue)
        {
            failureReason = "Georreferenciación GPS obligatoria al momento de recepción de la mercancía.";
            return false;
        }

        failureReason = string.Empty;
        return true;
    }
}
