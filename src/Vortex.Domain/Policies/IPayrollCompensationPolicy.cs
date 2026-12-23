using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IPayrollCompensationPolicy
{
        decimal CalculateExemptBonus(decimal grossBonus, decimal currentUma);

        bool RequiresCfoApproval(decimal totalGrossAmount);

        (decimal NinetyDaysIndemnity, decimal TwentyDaysPerYear) CalculateSeveranceIndemnities(
        decimal integratedDailySalary,
        decimal seniorityYears,
        TerminationReason reason);

        decimal CalculateSeniorityPremium(
        decimal dailySalary,
        decimal seniorityYears,
        decimal minimumWage,
        TerminationReason reason);

        bool AllowDispersalWithoutRatificationAct(decimal netPayableAmount);

        decimal MaxDeductionPercentageAllowable();
}
