using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IPodControlPolicy
{
    string PolicyName { get; }
    int MaxSlaUploadHours { get; }
    IReadOnlyList<PodDocumentType> MandatoryDocumentTypes { get; }
    bool RequiresDualApprovalForBilling { get; }

    (bool IsWithinSla, int ElapsedHours, string? AlertMessage) EvaluateUploadSla(DateTime actualDeliveryUtc, DateTime uploadedAtUtc);
    (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateBillingLiberation(
        bool hasUnresolvedDiscrepancies,
        IEnumerable<PodDocumentType> approvedDocTypes,
        bool isDualApproved);
}

public class DefaultPodControlPolicy : IPodControlPolicy
{
    public string PolicyName => "Políticas Estándar de Evidencias de Entrega (Nacional E1)";
    public int MaxSlaUploadHours => 72; 
    public IReadOnlyList<PodDocumentType> MandatoryDocumentTypes => new[] { PodDocumentType.RemisionSelladaCliente };
    public bool RequiresDualApprovalForBilling => false;

    public (bool IsWithinSla, int ElapsedHours, string? AlertMessage) EvaluateUploadSla(DateTime actualDeliveryUtc, DateTime uploadedAtUtc)
    {
        var diff = (uploadedAtUtc - actualDeliveryUtc).TotalHours;
        int hours = diff > 0 ? (int)diff : 0;
        if (hours > MaxSlaUploadHours)
        {
            return (false, hours, $"SLA de carga de evidencias excedido: {hours} hrs transcurridas (máximo permitido: {MaxSlaUploadHours} hrs).");
        }
        return (true, hours, null);
    }

    public (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateBillingLiberation(
        bool hasUnresolvedDiscrepancies,
        IEnumerable<PodDocumentType> approvedDocTypes,
        bool isDualApproved)
    {
        if (hasUnresolvedDiscrepancies)
        {
            return (false, "POD_UNRESOLVED_DISCREPANCIES", "No se puede liberar para facturación si existen discrepancias, faltantes o daños pendientes de resolución.");
        }

        var approvedList = approvedDocTypes.ToList();
        var missing = MandatoryDocumentTypes.Where(m => !approvedList.Contains(m)).ToList();
        if (missing.Any())
        {
            return (false, "POD_MISSING_MANDATORY_DOCUMENTS", $"Faltan documentos obligatorios para liberar facturación: {string.Join(", ", missing)}.");
        }

        return (true, null, null);
    }
}

public class StrictProfilePodControlPolicy : IPodControlPolicy
{
    public string PolicyName => "Políticas de Alta Calidad y Auditoría Seguridad de Evidencias (Especializada E2)";
    public int MaxSlaUploadHours => 24; 
    public IReadOnlyList<PodDocumentType> MandatoryDocumentTypes => new[]
    {
        PodDocumentType.RemisionSelladaCliente,
        PodDocumentType.CartaPorteOriginalSellada,
        PodDocumentType.TicketBasculaDescarga
    };
    public bool RequiresDualApprovalForBilling => true;

    public (bool IsWithinSla, int ElapsedHours, string? AlertMessage) EvaluateUploadSla(DateTime actualDeliveryUtc, DateTime uploadedAtUtc)
    {
        var diff = (uploadedAtUtc - actualDeliveryUtc).TotalHours;
        int hours = diff > 0 ? (int)diff : 0;
        if (hours > MaxSlaUploadHours)
        {
            return (false, hours, $"[POD_SLA_EXCEEDED] Incumplimiento de SLA Seguridad: {hours} hrs transcurridas (tope normativo estricto: {MaxSlaUploadHours} hrs).");
        }
        return (true, hours, null);
    }

    public (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateBillingLiberation(
        bool hasUnresolvedDiscrepancies,
        IEnumerable<PodDocumentType> approvedDocTypes,
        bool isDualApproved)
    {
        if (hasUnresolvedDiscrepancies)
        {
            return (false, "POD_UNRESOLVED_DISCREPANCIES", "[POD_UNRESOLVED_DISCREPANCIES] Protocolo Seguridad: Imposible liberar facturación con actas de merma, faltante o sellos violados sin acuerdo bilateral.");
        }

        var approvedList = approvedDocTypes.ToList();
        var missing = MandatoryDocumentTypes.Where(m => !approvedList.Contains(m)).ToList();
        if (missing.Any())
        {
            return (false, "POD_MISSING_MANDATORY_DOCUMENTS", $"[POD_MISSING_MANDATORY_DOCUMENTS] Requisitos documentales Seguridad incompletos. Faltan: {string.Join(", ", missing)}.");
        }

        if (!isDualApproved)
        {
            return (false, "POD_DUAL_APPROVAL_REQUIRED", "[POD_DUAL_APPROVAL_REQUIRED] La liberación de facturación Seguridad requiere obligatoriamente el visto bueno del Auditor Documental y del Supervisor de Facturación.");
        }

        return (true, null, null);
    }
}
