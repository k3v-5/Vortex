using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileFleetEnterprisePolicy : IFleetEnterprisePolicy
{
    private const int MinInsuranceMarginDays = 15;
    private const int MinCsdMarginDays = 30;

    public UnitReadinessResult ValidateUnitForTrip(Unit unit, DateTime departureDate)
    {
        var issues = new List<string>();

        if (unit.Status != "DISPONIBLE")
        {
            issues.Add($"La unidad {unit.EconomicNumber} no está disponible (Estatus: {unit.Status}).");
        }

        if (unit.Insurance == null)
        {
            issues.Add($"La unidad {unit.EconomicNumber} carece de expediente de pólizas de seguro.");
        }
        else
        {
            var targetMarginDate = departureDate.AddDays(MinInsuranceMarginDays);

            if (!unit.Insurance.IsCivilValid(targetMarginDate))
            {
                issues.Add($"Póliza de Responsabilidad Civil sin margen de {MinInsuranceMarginDays} días.");
            }

            if (!unit.Insurance.IsCargoValid(targetMarginDate))
            {
                issues.Add($"Póliza de Seguro de Carga sin margen de {MinInsuranceMarginDays} días (Obligatorio en Vortex Logistics).");
            }

            if (!unit.Insurance.IsEnvironmentalValid(targetMarginDate))
            {
                issues.Add($"Póliza Ecológica / Medio Ambiente sin margen de {MinInsuranceMarginDays} días (Obligatorio en Vortex Logistics).");
            }
        }

        if (unit.SctInspection == null || !unit.SctInspection.IsMechanicalValid(departureDate.AddDays(MinInsuranceMarginDays)))
        {
            issues.Add($"Inspección físico-mecánica SCT no cuenta con al menos {MinInsuranceMarginDays} días de margen.");
        }

        if (unit.Telemetry == null || string.IsNullOrWhiteSpace(unit.Telemetry.GpsDeviceId))
        {
            issues.Add("Dispositivo de telemetría y rastreo satelital GPS obligatorio no registrado.");
        }

        var isReady = issues.Count == 0;
        var message = isReady
            ? $"Unidad {unit.EconomicNumber} aprobada bajo política de alta seguridad Vortex Logistics (Triple póliza y GPS)."
            : $"Unidad {unit.EconomicNumber} bloqueada para salida: {string.Join("; ", issues)}";

        return new UnitReadinessResult(isReady, message, issues);
    }

    public CompanyTaxComplianceResult ValidateCompanyCompliance(Company company)
    {
        var issues = new List<string>();

        if (string.IsNullOrWhiteSpace(company.Rfc) || company.Rfc.Length < 12)
        {
            issues.Add("RFC corporativo inválido.");
        }

        if (company.DigitalCertificate == null || !company.DigitalCertificate.HasCsdInstalled)
        {
            issues.Add("Certificado CSD SAT no instalado.");
        }
        else if (company.DigitalCertificate.DaysUntilCertificateExpiry < MinCsdMarginDays)
        {
            issues.Add($"Alerta Preventiva SAT: El CSD expira en {company.DigitalCertificate.DaysUntilCertificateExpiry} días (Margen legal mínimo: {MinCsdMarginDays} días).");
        }

        if (company.TaxProfile == null || string.IsNullOrWhiteSpace(company.TaxProfile.SctGeneralPermitNumber))
        {
            issues.Add("Falta número de permiso general de autotransporte federal SCT en el perfil fiscal.");
        }

        var isCompliant = issues.Count == 0;
        var message = isCompliant
            ? $"Empresa {company.BusinessName} cumple con los estándares fiscales estrictos Vortex Logistics."
            : $"Inconsistencias fiscales en {company.BusinessName}: {string.Join("; ", issues)}";

        return new CompanyTaxComplianceResult(isCompliant, message, issues);
    }
}
