using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IOccupationalHealthAndQualityPolicy
{
        int GetClinicalEvaluationValidityDays(string jobRole);

        bool IsToxicologyMandatory(int companyId);

        bool IsDc3CertificationMandatory(int companyId);

        decimal GetMinimumPassingGrade(int companyId);

        bool ValidateDriverFitness(decimal systolicPressure, decimal diastolicPressure, decimal glucoseMgDl, decimal visualAcuityBothEyes, ToxicologyTestResult toxicology);
}
