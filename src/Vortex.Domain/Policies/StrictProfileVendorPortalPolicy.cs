using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class StrictProfileVendorPortalPolicy : IVendorPortalPolicy
{
    public VendorComplianceResult EvaluateCompliance(IEnumerable<VendorComplianceDocument> documents, DateTime referenceDateUtc)
    {
        var docList = documents.Where(d => !d.IsDeleted).ToList();
        var missing = new List<string>();

        var opinion32D = docList.FirstOrDefault(d => d.DocumentType == "OPINION_32D" && d.VerificationStatus == "VALIDO");
        if (opinion32D == null)
        {
            missing.Add("Falta Opinión de Cumplimiento SAT 32-D positiva aprobada.");
        }
        else
        {
            var ageDays = (referenceDateUtc - opinion32D.IssueDate).TotalDays;
            if (ageDays > 15)
            {
                missing.Add($"La Opinión 32-D excede la antigüedad máxima permitida de 15 días (emitida hace {Math.Floor(ageDays)} días).");
            }
            if (opinion32D.ExpiryDate.HasValue && opinion32D.ExpiryDate.Value < referenceDateUtc)
            {
                missing.Add($"La Opinión 32-D expiró formalmente el {opinion32D.ExpiryDate.Value:yyyy-MM-dd}.");
            }
        }

        var csf = docList.FirstOrDefault(d => d.DocumentType == "CSF_SAT" && d.VerificationStatus == "VALIDO");
        if (csf == null)
        {
            missing.Add("Falta Constancia de Situación Fiscal (CSF) actualizada.");
        }
        else
        {
            var csfAge = (referenceDateUtc - csf.IssueDate).TotalDays;
            if (csfAge > 30)
            {
                missing.Add($"La CSF tiene más de 30 días de emisión ({Math.Floor(csfAge)} días). Se requiere actualización mensual.");
            }
        }

        var securityCert = docList.FirstOrDefault(d => d.DocumentType == "CERTIFICADO_VTXSEC" && d.VerificationStatus == "VALIDO");
        if (securityCert == null)
        {
            missing.Add("Falta Certificado de Seguridad de Cadena de Suministro (Seguridad / OEA) vigente.");
        }
        else if (securityCert.ExpiryDate.HasValue && securityCert.ExpiryDate.Value < referenceDateUtc)
        {
            missing.Add($"El Certificado de Seguridad de Cadena de Suministro (Seguridad / OEA) expiró el {securityCert.ExpiryDate.Value:yyyy-MM-dd}.");
        }

        bool isCompliant = missing.Count == 0;
        return new VendorComplianceResult(
            IsCompliant: isCompliant,
            ComplianceLevel: isCompliant ? "CUMPLIMIENTO_TOTAL" : "NO_CONFORME",
            MissingOrExpiredDocuments: missing,
            CanSubmitInvoices: isCompliant,
            CanBookAppointments: isCompliant
        );
    }

    public DockAppointmentValidationResult EvaluateDockPunctuality(DateTime scheduledStartUtc, DateTime actualArrivalUtc)
    {
        var diff = (decimal)(actualArrivalUtc - scheduledStartUtc).TotalMinutes;

        if (diff <= 0)
        {
            return new DockAppointmentValidationResult(
                IsAllowed: true,
                Status: "A_TIEMPO",
                MinutesDifference: diff,
                Message: "Arribo puntual dentro del slot programado. Asignación inmediata a rampa de descarga.",
                RequiresYardEscort: false
            );
        }
        else if (diff <= 15)
        {
            return new DockAppointmentValidationResult(
                IsAllowed: true,
                Status: "TOLERANCIA_ACEPTADA",
                MinutesDifference: diff,
                Message: $"Arribo dentro del margen de gracia de 15 minutos ({Math.Round(diff, 1)} min). Acceso autorizado.",
                RequiresYardEscort: false
            );
        }
        else
        {
            return new DockAppointmentValidationResult(
                IsAllowed: false,
                Status: "CUARENTENA_PATIO",
                MinutesDifference: diff,
                Message: $"Retraso de {Math.Round(diff, 1)} min supera la ventana de gracia de 15 min. Cita invalidada; unidad remitida a cajón de cuarentena y revisión de seguridad.",
                RequiresYardEscort: true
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
                Message: "Pre-factura rechazada: No cuenta con Opinión de Cumplimiento 32-D vigente de menos de 15 días."
            );
        }

        if (!hasCtpat)
        {
            return new PreInvoiceMatchResult(
                IsApproved: false,
                Status: "BLOQUEADA_INCUMPLIMIENTO_FISCAL",
                DifferenceAmount: 0,
                DifferencePercentage: 0,
                Message: "Pre-factura rechazada: Proveedor sin certificación de seguridad de cadena de suministro validada en expediente."
            );
        }

        if (!hasSignedPod)
        {
            return new PreInvoiceMatchResult(
                IsApproved: false,
                Status: "BLOQUEADA_FALTA_POD",
                DifferenceAmount: 0,
                DifferencePercentage: 0,
                Message: "Pre-factura rechazada: Es obligatorio adjuntar el POD (Proof of Delivery) digitalizado y sellado por caseta/recinto."
            );
        }

        decimal diff = Math.Abs(xmlTotal - expectedPoTotal);

        if (diff > 0.01m)
        {
            decimal percent = expectedPoTotal > 0 ? (diff / expectedPoTotal) * 100m : 0m;
            return new PreInvoiceMatchResult(
                IsApproved: false,
                Status: "RECHAZADA_DIFERENCIA_IMPORTE",
                DifferenceAmount: diff,
                DifferencePercentage: percent,
                Message: $"Cero tolerancia en Vortex Logistics: Diferencia de ${Math.Round(diff, 2)} contra la O.C. o Carta Porte de flete."
            );
        }

        return new PreInvoiceMatchResult(
            IsApproved: true,
            Status: "APROBADA_CXP",
            DifferenceAmount: 0,
            DifferencePercentage: 0,
            Message: "Three-Way Match 100% exitoso: CFDI XML, O.C. y POD firmado coinciden plenamente. Pasa a programación de pago."
        );
    }
}
