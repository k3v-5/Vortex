using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPayrollCompensationPolicy : IPayrollCompensationPolicy
{
    public decimal CalculateExemptBonus(decimal grossBonus, decimal currentUma)
    {

        decimal maxExempt = currentUma * 30m;
        return Math.Min(grossBonus, Math.Max(0m, maxExempt));
    }

    public bool RequiresCfoApproval(decimal totalGrossAmount)
    {

        return totalGrossAmount > 100_000m;
    }

    public (decimal NinetyDaysIndemnity, decimal TwentyDaysPerYear) CalculateSeveranceIndemnities(
        decimal integratedDailySalary,
        decimal seniorityYears,
        TerminationReason reason)
    {
        if (reason == TerminationReason.UnjustifiedDismissal)
        {
            decimal ninetyDays = integratedDailySalary * 90m;
            decimal twentyDays = integratedDailySalary * 20m * Math.Max(0m, seniorityYears);
            return (ninetyDays, twentyDays);
        }

        return (0m, 0m);
    }

    public decimal CalculateSeniorityPremium(
        decimal dailySalary,
        decimal seniorityYears,
        decimal minimumWage,
        TerminationReason reason)
    {

        if (reason == TerminationReason.VoluntaryResignation && seniorityYears < 15m)
        {
            return 0m;
        }

        decimal cappedDailySalary = Math.Min(dailySalary, minimumWage * 2m);
        return cappedDailySalary * 12m * Math.Max(0m, seniorityYears);
    }

    public bool AllowDispersalWithoutRatificationAct(decimal netPayableAmount)
    {

        return netPayableAmount <= 30_000m;
    }

    public decimal MaxDeductionPercentageAllowable()
    {

        return 0.30m;
    }
}

public class StrictProfilePayrollCompensationPolicy : IPayrollCompensationPolicy
{
    public decimal CalculateExemptBonus(decimal grossBonus, decimal currentUma)
    {
        decimal maxExempt = currentUma * 30m;
        return Math.Min(grossBonus, Math.Max(0m, maxExempt));
    }

    public bool RequiresCfoApproval(decimal totalGrossAmount)
    {

        return totalGrossAmount > 25_000m;
    }

    public (decimal NinetyDaysIndemnity, decimal TwentyDaysPerYear) CalculateSeveranceIndemnities(
        decimal integratedDailySalary,
        decimal seniorityYears,
        TerminationReason reason)
    {
        if (reason == TerminationReason.UnjustifiedDismissal)
        {
            decimal ninetyDays = integratedDailySalary * 90m;
            decimal twentyDays = integratedDailySalary * 20m * Math.Max(0m, seniorityYears);
            return (ninetyDays, twentyDays);
        }

        return (0m, 0m);
    }

    public decimal CalculateSeniorityPremium(
        decimal dailySalary,
        decimal seniorityYears,
        decimal minimumWage,
        TerminationReason reason)
    {
        if (reason == TerminationReason.VoluntaryResignation && seniorityYears < 15m)
        {
            return 0m;
        }

        decimal cappedDailySalary = Math.Min(dailySalary, minimumWage * 2m);
        return cappedDailySalary * 12m * Math.Max(0m, seniorityYears);
    }

    public bool AllowDispersalWithoutRatificationAct(decimal netPayableAmount)
    {

        return netPayableAmount <= 5_000m;
    }

    public decimal MaxDeductionPercentageAllowable()
    {

        return 0.25m;
    }
}
