using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultImssAffiliationPolicy : IImssAffiliationPolicy
{
    public bool ValidateAffiliationSalaryLimits(decimal dailyIntegratedSalary, decimal minimumWage, decimal maxUmaCap, out string error)
    {
        error = string.Empty;
        if (dailyIntegratedSalary < minimumWage)
        {
            error = $"El Salario Diario Integrado (${dailyIntegratedSalary:N2}) no puede ser inferior al Salario Mínimo General vigente (${minimumWage:N2}).";
            return false;
        }

        if (maxUmaCap > 0 && dailyIntegratedSalary > maxUmaCap)
        {
            error = $"El Salario Diario Integrado (${dailyIntegratedSalary:N2}) excede el tope legal de 25 UMAs (${maxUmaCap:N2}).";
            return false;
        }

        return true;
    }

    public bool ValidateMedicalDisabilityDays(string disabilityBranch, int daysSubsidized, bool hasSt7, out string error)
    {
        error = string.Empty;
        if (daysSubsidized <= 0)
        {
            error = "Los días de subsidio de incapacidad deben ser mayores a 0.";
            return false;
        }

        if (string.Equals(disabilityBranch, "RIESGO_TRABAJO", StringComparison.OrdinalIgnoreCase) && daysSubsidized > 3 && !hasSt7)
        {
            error = "Las incapacidades por Riesgo de Trabajo que excedan los 3 días exigen dictamen oficial ST-7 debidamente calificado por el IMSS.";
            return false;
        }

        return true;
    }

    public bool ValidateAlimonyPensionLimit(decimal calculatedDeduction, decimal netSalary, out string error)
    {
        error = string.Empty;
        if (netSalary <= 0)
        {
            error = "El salario neto del trabajador debe ser mayor a cero para calcular la retención de pensión.";
            return false;
        }

        var maxDeduction = netSalary * 0.50m;
        if (calculatedDeduction > maxDeduction)
        {
            error = $"La retención de pensión alimenticia (${calculatedDeduction:N2}) excede el límite máximo legal estándar del 50% de las percepciones netas (${maxDeduction:N2}).";
            return false;
        }

        return true;
    }
}

public class StrictProfileImssAffiliationPolicy : IImssAffiliationPolicy
{
    public bool ValidateAffiliationSalaryLimits(decimal dailyIntegratedSalary, decimal minimumWage, decimal maxUmaCap, out string error)
    {
        error = string.Empty;

        if (dailyIntegratedSalary < minimumWage)
        {
            error = $"[Frontera Norte] El SDI (${dailyIntegratedSalary:N2}) no cumple con el Salario Mínimo Fronterizo obligatorio (${minimumWage:N2}).";
            return false;
        }

        if (maxUmaCap > 0 && dailyIntegratedSalary > maxUmaCap)
        {
            error = $"[Frontera Norte] El SDI (${dailyIntegratedSalary:N2}) excede el tope de cotización de 25 UMAs (${maxUmaCap:N2}).";
            return false;
        }

        return true;
    }

    public bool ValidateMedicalDisabilityDays(string disabilityBranch, int daysSubsidized, bool hasSt7, out string error)
    {
        error = string.Empty;
        if (daysSubsidized <= 0)
        {
            error = "Los días de subsidio de incapacidad deben ser mayores a 0.";
            return false;
        }

        if (string.Equals(disabilityBranch, "RIESGO_TRABAJO", StringComparison.OrdinalIgnoreCase) && !hasSt7)
        {
            error = "[Frontera Norte / Seguridad] Todo reporte de Riesgo de Trabajo exige certificación y dictamen ST-7 desde el primer día para auditoría binacional.";
            return false;
        }

        return true;
    }

    public bool ValidateAlimonyPensionLimit(decimal calculatedDeduction, decimal netSalary, out string error)
    {
        error = string.Empty;
        if (netSalary <= 0)
        {
            error = "El salario neto del trabajador debe ser mayor a cero para calcular la retención de pensión.";
            return false;
        }

        var maxDeduction = netSalary * 0.60m;
        if (calculatedDeduction > maxDeduction)
        {
            error = $"[Frontera Norte] La retención de pensión alimenticia (${calculatedDeduction:N2}) excede el tope legal fronterizo del 60% (${maxDeduction:N2}).";
            return false;
        }

        return true;
    }
}
