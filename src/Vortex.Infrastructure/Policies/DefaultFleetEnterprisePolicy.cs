using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFleetEnterprisePolicy : IFleetEnterprisePolicy
{
    public UnitReadinessResult ValidateUnitForTrip(Unit unit, DateTime departureDate)
    {
        var issues = new List<string>();

        if (unit.Status != "DISPONIBLE")
        {
            issues.Add($"La unidad {unit.EconomicNumber} no está disponible (Estatus actual: {unit.Status}).");
        }

        if (unit.Insurance == null || !unit.Insurance.IsCivilValid(departureDate))
        {
            issues.Add($"La unidad {unit.EconomicNumber} no cuenta con póliza de Responsabilidad Civil vigente para la fecha {departureDate:yyyy-MM-dd}.");
        }

        if (unit.SctInspection == null || !unit.SctInspection.IsMechanicalValid(departureDate))
        {
            issues.Add($"La unidad {unit.EconomicNumber} tiene vencida la inspección físico-mecánica de la SCT.");
        }

        var isReady = issues.Count == 0;
        var message = isReady
            ? $"Unidad {unit.EconomicNumber} aprobada para viaje bajo política estándar."
            : $"Unidad {unit.EconomicNumber} no apta para salida: {string.Join("; ", issues)}";

        return new UnitReadinessResult(isReady, message, issues);
    }

    public CompanyTaxComplianceResult ValidateCompanyCompliance(Company company)
    {
        var issues = new List<string>();

        if (string.IsNullOrWhiteSpace(company.Rfc) || company.Rfc.Length < 12)
        {
            issues.Add("RFC de la empresa no válido.");
        }

        if (company.DigitalCertificate == null || !company.DigitalCertificate.IsCertificateValid)
        {
            issues.Add("El certificado de sello digital (CSD) SAT no está instalado o se encuentra vencido.");
        }

        var isCompliant = issues.Count == 0;
        var message = isCompliant
            ? $"Empresa {company.BusinessName} cumple con los requisitos fiscales estándar."
            : $"Empresa {company.BusinessName} presenta inconsistencias fiscales: {string.Join("; ", issues)}";

        return new CompanyTaxComplianceResult(isCompliant, message, issues);
    }
}
