using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record DispatchDocumentComplianceResult(
    bool IsAllowed,
    string Reason,
    IReadOnlyList<string> MissingMandatoryDocuments
);

public interface IIsoDocumentManagementPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    DateTime CalculateNextReviewDate(DateTime baseDate, string documentTypeName);
    int GetPersonnelAlertThresholdDays(string requirementCode);
    int GetActiveRetentionYears(string documentTypeName);
    DispatchDocumentComplianceResult ValidateDispatchCompliance(IEnumerable<TripDocumentRecord> tripDocs, bool isInternationalCross);
    string ComputeDocumentIntegrityHash(string dataToSign);
}

public class DefaultIsoDocumentPolicy : IIsoDocumentManagementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex - SGC ISO 9001:2015 Estándar Operativo Nacional";

    public DateTime CalculateNextReviewDate(DateTime baseDate, string documentTypeName)
    {

        return baseDate.AddYears(1);
    }

    public int GetPersonnelAlertThresholdDays(string requirementCode)
    {

        return 15;
    }

    public int GetActiveRetentionYears(string documentTypeName)
    {

        return 5;
    }

    public DispatchDocumentComplianceResult ValidateDispatchCompliance(IEnumerable<TripDocumentRecord> tripDocs, bool isInternationalCross)
    {
        var docList = tripDocs.ToList();
        var missing = new List<string>();

        var hasCartaPorte = docList.Any(d => d.DocumentName.Equals("CartaPorte", StringComparison.OrdinalIgnoreCase) && d.IsValidated);
        if (!hasCartaPorte) missing.Add("CartaPorte Digitalizada y Validada");

        if (isInternationalCross)
        {
            var hasPedimento = docList.Any(d => d.DocumentName.Equals("Pedimento", StringComparison.OrdinalIgnoreCase) && d.IsValidated);
            if (!hasPedimento) missing.Add("Pedimento Aduanal Validado");
        }

        if (missing.Count > 0)
        {
            return new DispatchDocumentComplianceResult(false, $"Despacho bloqueado: faltan {missing.Count} documento(s) mandatorio(s).", missing);
        }

        return new DispatchDocumentComplianceResult(true, "Documentación de viaje completa y validada según política estándar Vortex.", Array.Empty<string>());
    }

    public string ComputeDocumentIntegrityHash(string dataToSign)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(dataToSign ?? string.Empty);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}

public class StrictProfileIsoDocumentPolicy : IIsoDocumentManagementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Vortex - SGC ISO 9001:2015 & Seguridad Binacional";

    public DateTime CalculateNextReviewDate(DateTime baseDate, string documentTypeName)
    {

        if (documentTypeName.Contains("Procedimiento", StringComparison.OrdinalIgnoreCase) ||
            documentTypeName.Contains("Manual", StringComparison.OrdinalIgnoreCase) ||
            documentTypeName.Contains("Politica", StringComparison.OrdinalIgnoreCase))
        {
            return baseDate.AddMonths(6);
        }
        return baseDate.AddYears(1);
    }

    public int GetPersonnelAlertThresholdDays(string requirementCode)
    {
        var code = (requirementCode ?? string.Empty).ToUpperInvariant();

        if (code.Contains("FAST") || code.Contains("VISA") || code.Contains("LICENCIA") || code.Contains("MEDICO"))
        {
            return 45;
        }
        return 30;
    }

    public int GetActiveRetentionYears(string documentTypeName)
    {

        return 10;
    }

    public DispatchDocumentComplianceResult ValidateDispatchCompliance(IEnumerable<TripDocumentRecord> tripDocs, bool isInternationalCross)
    {
        var docList = tripDocs.ToList();
        var missing = new List<string>();

        var hasCartaPorte = docList.Any(d => d.DocumentName.Equals("CartaPorte", StringComparison.OrdinalIgnoreCase) && d.IsValidated);
        if (!hasCartaPorte) missing.Add("CartaPorte Timbrada y Validada");

        var hasChecklist17Puntos = docList.Any(d => d.DocumentName.Equals("Inspeccion17Puntos", StringComparison.OrdinalIgnoreCase) && d.IsValidated);
        if (!hasChecklist17Puntos) missing.Add("Inspección de Seguridad Seguridad 17 Puntos Validada");

        if (isInternationalCross)
        {
            var hasDodaPita = docList.Any(d => (d.DocumentName.Equals("DodaPita", StringComparison.OrdinalIgnoreCase) || d.DocumentName.Equals("DODA", StringComparison.OrdinalIgnoreCase)) && d.IsValidated);
            if (!hasDodaPita) missing.Add("DODA / PITA con Código de Barras Validado");

            var hasSelloSeguridad = docList.Any(d => d.DocumentName.Equals("CertificadoSelloSeguridad", StringComparison.OrdinalIgnoreCase) && d.IsValidated);
            if (!hasSelloSeguridad) missing.Add("Certificado de Sello de Alta Seguridad ISO 17712");

            var hasManifest = docList.Any(d => d.DocumentName.Equals("ManifiestoCarga", StringComparison.OrdinalIgnoreCase) && d.IsValidated);
            if (!hasManifest) missing.Add("Manifiesto Binacional de Carga");
        }

        if (missing.Count > 0)
        {
            return new DispatchDocumentComplianceResult(false, $"Bloqueo estricto de seguridad: faltan {missing.Count} documento(s) críticos de seguridad.", missing);
        }

        return new DispatchDocumentComplianceResult(true, "Cumplimiento documental y SGC verificado con éxito.", Array.Empty<string>());
    }

    public string ComputeDocumentIntegrityHash(string dataToSign)
    {


        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes($"VTX-SPEC|{dataToSign ?? string.Empty}");
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
