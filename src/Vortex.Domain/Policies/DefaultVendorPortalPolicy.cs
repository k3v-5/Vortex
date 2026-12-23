using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class DefaultVendorPortalPolicy : IVendorPortalPolicy
{
    public VendorComplianceResult EvaluateCompliance(IEnumerable<VendorComplianceDocument> documents, DateTime referenceDateUtc)
    {
        var docList = documents.Where(d => !d.IsDeleted).ToList();
        var missing = new List<string>();

        var opinion32D = docList.FirstOrDefault(d => d.DocumentType == "OPINION_32D" && d.VerificationStatus == "VALIDO");
        if (opinion32D == null)
        {
            missing.Add("Falta Opinión de Cumplimiento 32-D del SAT vigente.");
        }
        else if (opinion32D.ExpiryDate.HasValue && opinion32D.ExpiryDate.Value < referenceDateUtc)
        {
            missing.Add($"La Opinión 32-D expiró el {opinion32D.ExpiryDate.Value:yyyy-MM-dd}.");
        }

        var csf = docList.FirstOrDefault(d => d.DocumentType == "CSF_SAT" && d.VerificationStatus == "VALIDO");
        if (csf == null)
        {
            missing.Add("Falta Constancia de Situación Fiscal (CSF) emitida por el SAT.");
        }

        bool isCompliant = missing.Count == 0;
        return new VendorComplianceResult(
            IsCompliant: isCompliant,
            ComplianceLevel: isCompliant ? "CUMPLIMIENTO_TOTAL" : "CUMPLIMIENTO_PARCIAL",
            MissingOrExpiredDocuments: missing,
            CanSubmitInvoices: isCompliant,
            CanBookAppointments: true 
        );
    }

    public DockAppointmentValidationResult EvaluateDockPunctuality(DateTime scheduledStartUtc, DateTime actualArrivalUtc)
    {
        var diff = (decimal)(actualArrivalUtc - scheduledStartUtc).TotalMinutes;

        if (diff <= 15)
        {
            return new DockAppointmentValidationResult(
                IsAllowed: true,
                Status: "A_TIEMPO",
                MinutesDifference: diff,
                Message: "Unidad arribó a tiempo para asignación directa de muelle.",
                RequiresYardEscort: false
            );
        }
        else if (diff <= 60)
        {
            return new DockAppointmentValidationResult(
                IsAllowed: true,
                Status: "TOLERANCIA_ACEPTADA",
                MinutesDifference: diff,
                Message: $"Unidad arribó con retraso aceptable ({Math.Round(diff, 1)} min). Asignación sujeta a disponibilidad de rampa.",
                RequiresYardEscort: false
            );
        }
        else
        {
            return new DockAppointmentValidationResult(
                IsAllowed: false,
                Status: "RETRASO_REPROGRAMAR",
                MinutesDifference: diff,
                Message: $"Retraso excesivo de {Math.Round(diff, 1)} min sobrepasa la tolerancia de 60 min. Debe solicitar reprogramación.",
                RequiresYardEscort: false
            );
        }
    }

    public PreInvoiceMatchResult EvaluatePreInvoiceMatch(decimal xmlTotal, decimal expectedPoTotal, bool hasValid32D, bool hasCtpat, bool hasSignedPod)
    {
        if (!hasValid32D)
        {
            return new PreInvoiceMatchResult(
                IsApproved: false,
                Status: "BLOQUEADA_INCUMPLIMIENTO_FISCAL",
                DifferenceAmount: 0,
                DifferencePercentage: 0,
                Message: "Pre-factura rechazada: El proveedor no cuenta con Opinión 32-D vigente aprobada."
            );
        }

        decimal diff = Math.Abs(xmlTotal - expectedPoTotal);
        decimal percent = expectedPoTotal > 0 ? (diff / expectedPoTotal) * 100m : 0m;

        if (percent <= 3.0m)
        {
            return new PreInvoiceMatchResult(
                IsApproved: true,
                Status: "APROBADA_CXP",
                DifferenceAmount: diff,
                DifferencePercentage: percent,
                Message: percent == 0m 
                    ? "Coincidencia exacta con Orden de Compra / Carta Porte."
                    : $"Aprobada con tolerancia comercial menor al 3% ({Math.Round(percent, 2)}%)."
            );
        }

        return new PreInvoiceMatchResult(
            IsApproved: false,
            Status: "RECHAZADA_DIFERENCIA_IMPORTE",
            DifferenceAmount: diff,
            DifferencePercentage: percent,
            Message: $"Diferencia de {Math.Round(diff, 2)} ({Math.Round(percent, 2)}%) excede el límite permitido del 3% contra la O.C. o Carta Porte."
        );
    }
}
