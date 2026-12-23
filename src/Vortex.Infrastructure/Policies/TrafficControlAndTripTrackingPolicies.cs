using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTrafficControlAndTripTrackingPolicy : ITrafficControlAndTripTrackingPolicy
{
    public virtual int GetMaxMinutesWithoutGpsReport(int companyId) => 60;

    public virtual int GetCheckpointArrivalToleranceMinutes(int companyId) => 45;

    public virtual bool RequirePodEvidenceForTripClosure(int companyId) => true;

    public virtual bool AllowInterCompanyReShipment(int companyId) => false;

    public virtual (bool IsValid, string Reason) ValidateTripTrackingAlert(string alertCategory, int delayMinutes, int companyId)
    {
        if (delayMinutes < 0)
        {
            return (false, "El retraso reportado no puede ser un valor negativo.");
        }

        int maxTolerated = GetCheckpointArrivalToleranceMinutes(companyId);
        if (delayMinutes > maxTolerated * 2)
        {
            return (true, $"Alerta Crítica: El retraso de {delayMinutes} minutos excede severamente la tolerancia máxima de {maxTolerated} minutos.");
        }

        if (delayMinutes > maxTolerated)
        {
            return (true, $"Advertencia Operativa: Retraso de {delayMinutes} minutos fuera de ventana de tolerancia de {maxTolerated} minutos.");
        }

        return (true, "Parámetros de seguimiento dentro de la ventana normal de tolerancia operativa.");
    }

    public virtual (bool IsValid, string Reason) ValidateReShipmentTransfer(int originCompanyId, int targetCompanyId, string originUnit, string targetUnit, int companyId)
    {
        if (string.IsNullOrWhiteSpace(originUnit) || string.IsNullOrWhiteSpace(targetUnit))
        {
            return (false, "Se deben especificar tanto la unidad emisora como la unidad receptora para el reembarque.");
        }

        if (originUnit.Trim().Equals(targetUnit.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return (false, "La unidad destino del reembarque no puede ser idéntica a la unidad origen.");
        }

        if (originCompanyId != targetCompanyId && !AllowInterCompanyReShipment(companyId))
        {
            return (false, $"La empresa {companyId} tiene restringidos los reembarques cruzados entre razones sociales distintas.");
        }

        return (true, "Validación de transferencia de reembarque aprobada bajo directiva estándar.");
    }

    public virtual (bool IsValid, string Reason) ValidatePodSubmission(string documentType, bool isSigned, string fileUri, int companyId)
    {
        if (string.IsNullOrWhiteSpace(fileUri))
        {
            return (false, "La URI o ruta del archivo de comprobante de entrega (POD) es mandatoria.");
        }

        var validTypes = new[] { "POD", "SELLO_REMISION", "CARTA_PORTE_FIRMADA", "TICKET_BASCULA", "HOJA_DE_INSPECCION" };
        if (!validTypes.Contains(documentType?.ToUpperInvariant()))
        {
            return (false, $"El tipo de documento '{documentType}' no es válido para cierre de viaje.");
        }

        if (RequirePodEvidenceForTripClosure(companyId) && !isSigned)
        {
            return (false, "El documento comprobatorio requiere estar explícitamente firmado/sellado por el receptor para validar la entrega.");
        }

        return (true, "Documento POD verificado conforme a política estándar.");
    }
}

public class StrictProfileTrafficControlAndTripTrackingPolicy : DefaultTrafficControlAndTripTrackingPolicy
{
    public override int GetMaxMinutesWithoutGpsReport(int companyId) => 30; 

    public override int GetCheckpointArrivalToleranceMinutes(int companyId) => 20; 

    public override bool RequirePodEvidenceForTripClosure(int companyId) => true;

    public override bool AllowInterCompanyReShipment(int companyId) => true; 

    public override (bool IsValid, string Reason) ValidateTripTrackingAlert(string alertCategory, int delayMinutes, int companyId)
    {
        if (delayMinutes < 0)
        {
            return (false, "El tiempo de retraso reportado no puede ser negativo.");
        }

        if (delayMinutes > 30)
        {
            return (true, $"Alerta Crítica Especializada: Retraso de {delayMinutes} minutos excede el estándar estricto de 30 minutos para carga especializada.");
        }

        if (delayMinutes > 15)
        {
            return (true, $"Advertencia Especializada: Retraso de {delayMinutes} minutos en tránsito.");
        }

        return (true, "Seguimiento especializado dentro de parámetros normales.");
    }

    public override (bool IsValid, string Reason) ValidateReShipmentTransfer(int originCompanyId, int targetCompanyId, string originUnit, string targetUnit, int companyId)
    {
        if (string.IsNullOrWhiteSpace(originUnit) || string.IsNullOrWhiteSpace(targetUnit))
        {
            return (false, "Tanto la unidad emisora como la unidad receptora son requeridas.");
        }

        if (originUnit.Trim().Equals(targetUnit.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return (false, "No se puede transferir un reembarque a la misma unidad emisora.");
        }

        return (true, "Reembarque inter-empresa autorizado bajo protocolo de supervisión centralizada de flota.");
    }

    public override (bool IsValid, string Reason) ValidatePodSubmission(string documentType, bool isSigned, string fileUri, int companyId)
    {
        var result = base.ValidatePodSubmission(documentType, isSigned, fileUri, companyId);
        if (!result.IsValid)
            return result;

        if (!fileUri.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) &&
            !fileUri.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
            !fileUri.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "El formato de archivo del POD debe ser PDF, JPG o PNG de alta fidelidad para auditoría.");
        }

        return (true, "Documento POD de carga certificada validado con éxito.");
    }
}
