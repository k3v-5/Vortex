using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultOccupationalHealthAndQualityPolicy : IOccupationalHealthAndQualityPolicy
{
    public int GetClinicalEvaluationValidityDays(string jobRole)
    {
        if (string.IsNullOrWhiteSpace(jobRole))
            return 365;

        var lower = jobRole.ToLowerInvariant();
        if (lower.Contains("hazmat") || lower.Contains("peligros") || lower.Contains("quimic"))
            return 180;

        return 365;
    }

    public bool IsToxicologyMandatory(int companyId) => false;

    public bool IsDc3CertificationMandatory(int companyId) => false;

    public decimal GetMinimumPassingGrade(int companyId) => 80.0m;

    public bool ValidateDriverFitness(decimal systolicPressure, decimal diastolicPressure, decimal glucoseMgDl, decimal visualAcuityBothEyes, ToxicologyTestResult toxicology)
    {
        if (toxicology == ToxicologyTestResult.Positivo)
            return false;

        if (systolicPressure > 145 || diastolicPressure > 95)
            return false;

        if (glucoseMgDl > 200)
            return false;

        if (visualAcuityBothEyes < 0.6m)
            return false;

        return true;
    }
}

public class StrictProfileOccupationalHealthAndQualityPolicy : IOccupationalHealthAndQualityPolicy
{
    public int GetClinicalEvaluationValidityDays(string jobRole)
    {
        if (string.IsNullOrWhiteSpace(jobRole))
            return 365;

        var lower = jobRole.ToLowerInvariant();
        if (lower.Contains("operador") || lower.Contains("chofer") || lower.Contains("hazmat") || lower.Contains("transfer"))
            return 180;

        return 365;
    }

    public bool IsToxicologyMandatory(int companyId) => true;

    public bool IsDc3CertificationMandatory(int companyId) => true;

    public decimal GetMinimumPassingGrade(int companyId) => 85.0m;

    public bool ValidateDriverFitness(decimal systolicPressure, decimal diastolicPressure, decimal glucoseMgDl, decimal visualAcuityBothEyes, ToxicologyTestResult toxicology)
    {
        if (toxicology != ToxicologyTestResult.Negativo)
            return false;

        if (systolicPressure > 135 || diastolicPressure > 85)
            return false;

        if (glucoseMgDl > 160)
            return false;

        if (visualAcuityBothEyes < 0.8m)
            return false;

        return true;
    }
}
