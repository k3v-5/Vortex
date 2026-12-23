using System;

namespace Vortex.Domain.Policies;

public interface IImssAffiliationPolicy
{
        bool ValidateAffiliationSalaryLimits(decimal dailyIntegratedSalary, decimal minimumWage, decimal maxUmaCap, out string error);

        bool ValidateMedicalDisabilityDays(string disabilityBranch, int daysSubsidized, bool hasSt7, out string error);

        bool ValidateAlimonyPensionLimit(decimal calculatedDeduction, decimal netSalary, out string error);
}
