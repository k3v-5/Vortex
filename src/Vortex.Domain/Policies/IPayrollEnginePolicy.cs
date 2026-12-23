using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IPayrollEnginePolicy
{
    int CompanyId { get; }
    decimal DailyUmaValue { get; }
    decimal StatePayrollTaxRate { get; }

    int GetDefaultDaysForPeriod(PayrollPeriodType periodType);
    decimal CalculateIntegrationFactor(int yearsSeniority);
    decimal CalculateSbc(decimal dailySalary, int yearsSeniority);
    decimal CalculateProgressiveIsr(decimal taxableAmount, PayrollPeriodType periodType);
    decimal CalculateEmploymentSubsidy(decimal taxableAmount, PayrollPeriodType periodType);
    decimal CalculateEmployeeImss(decimal sbc, int days);
    decimal CalculateEmployerImss(decimal sbc, int days);
    decimal CalculateStatePayrollTax(decimal totalGross);
    bool IsDualAuthorizationRequired { get; }
}
