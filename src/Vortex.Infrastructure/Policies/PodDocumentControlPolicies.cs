using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPodDocumentControlPolicy : IPodDocumentControlPolicy
{
    public bool RequiresPhysicalStampVerification => false;
    public bool AllowBillingWithPartialDocuments => true;
    public int MaxAllowedDiscrepancies => 1;

    public (bool IsValid, string Reason) ValidateCompleteness(
        TripDocumentPackage package,
        IEnumerable<DeliveryProofDocument> proofs,
        IEnumerable<ClientDocumentRequirement> requirements)
    {
        var proofList = proofs.ToList();
        var reqList = requirements.Where(r => r.IsActive).ToList();

        if (!proofList.Any())
        {
            return (false, "El expediente no cuenta con ninguna evidencia o documento registrado.");
        }

        bool hasCoreDocument = proofList.Any(p =>
            p.DocumentType == DeliveryProofType.CARTA_PORTE_FIRMADA ||
            p.DocumentType == DeliveryProofType.REMISION_SELLADA_CLIENTE);

        if (!hasCoreDocument)
        {
            return (false, "Se requiere al menos la Carta de Porte firmada o la Remisión sellada.");
        }

        return (true, "Expediente con documentación mínima operativa aprobada.");
    }

    public (bool CanRelease, string Reason) CanReleaseForBilling(
        TripDocumentPackage package,
        IEnumerable<DeliveryProofDocument> proofs,
        IEnumerable<ClientDocumentRequirement> requirements)
    {
        var proofList = proofs.ToList();
        var validation = ValidateCompleteness(package, proofList, requirements);
        if (!validation.IsValid)
        {
            return (false, validation.Reason);
        }

        int rejectedCount = proofList.Count(p => p.Status == DocumentValidationStatus.RECHAZADO);
        if (rejectedCount > MaxAllowedDiscrepancies)
        {
            return (false, $"El expediente tiene {rejectedCount} documento(s) rechazado(s), excediendo el límite permitido.");
        }

        return (true, "Expediente liberado con éxito para emisión de factura.");
    }
}

public class StrictProfilePodDocumentControlPolicy : IPodDocumentControlPolicy
{
    public bool RequiresPhysicalStampVerification => true;
    public bool AllowBillingWithPartialDocuments => false;
    public int MaxAllowedDiscrepancies => 0;

    public (bool IsValid, string Reason) ValidateCompleteness(
        TripDocumentPackage package,
        IEnumerable<DeliveryProofDocument> proofs,
        IEnumerable<ClientDocumentRequirement> requirements)
    {
        var proofList = proofs.ToList();
        var reqList = requirements.Where(r => r.IsActive && r.IsMandatoryForBilling).ToList();

        if (!proofList.Any())
        {
            return (false, "[Política Estricta] El expediente no cuenta con evidencias digitales.");
        }

        foreach (var req in reqList)
        {
            var match = proofList.FirstOrDefault(p => p.DocumentType == req.DocumentType);
            if (match == null)
            {
                return (false, $"[Política Estricta] Falta el documento obligatorio '{req.RequirementName}' requerido por el cliente.");
            }

            if (req.RequiresCustomerSeal && !match.HasCustomerStamp)
            {
                return (false, $"[Política Estricta] El documento '{req.RequirementName}' no cuenta con el sello legible del cliente verificado.");
            }

            if (req.RequiresSignature && !match.HasCustomerSignature)
            {
                return (false, $"[Política Estricta] El documento '{req.RequirementName}' carece de firma de recepción autorizada.");
            }
        }

        return (true, "Validación documental rigurosa 100% conforme a los requisitos del cliente.");
    }

    public (bool CanRelease, string Reason) CanReleaseForBilling(
        TripDocumentPackage package,
        IEnumerable<DeliveryProofDocument> proofs,
        IEnumerable<ClientDocumentRequirement> requirements)
    {
        var proofList = proofs.ToList();
        var validation = ValidateCompleteness(package, proofList, requirements);
        if (!validation.IsValid)
        {
            return (false, validation.Reason);
        }

        bool hasPending = proofList.Any(p => p.Status == DocumentValidationStatus.PENDIENTE);
        if (hasPending)
        {
            return (false, "[Política Estricta] No se puede liberar para facturación mientras existan evidencias en estatus PENDIENTE de dictamen.");
        }

        bool hasRejected = proofList.Any(p => p.Status == DocumentValidationStatus.RECHAZADO || p.Status == DocumentValidationStatus.CON_DISCREPANCIA);
        if (hasRejected)
        {
            return (false, "[Política Estricta] Existen documentos con estatus RECHAZADO o CON DISCREPANCIA que impiden la liberación.");
        }

        return (true, "Expediente liberado con certificación documental y sellos fiscales completos.");
    }
}
