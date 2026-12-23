using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfilePayrollEnginePolicy : IPayrollEnginePolicy
{
    private readonly IServiceProvider? _serviceProvider;

    public StrictProfilePayrollEnginePolicy(IServiceProvider? serviceProvider = null)
    {
        _serviceProvider = serviceProvider;
    }

    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public decimal DailyUmaValue => TenantPolicyConfigReader.ResolveUmaDaily(_serviceProvider, CompanyId, 117.89m);
    public decimal StatePayrollTaxRate => PayrollEngineDbCalculator.ResolveStatePayrollTaxRate(_serviceProvider, CompanyId, 0.03m);
    public bool IsDualAuthorizationRequired => TenantPolicyConfigReader.GetBool(
        TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId),
        true,
        "Payroll.RequireDualAuthorization");

    public int GetDefaultDaysForPeriod(PayrollPeriodType periodType) => periodType switch
    {
        PayrollPeriodType.Semanal => 7,
        PayrollPeriodType.Catorcenal => 14,
        PayrollPeriodType.Quincenal => 15,
        PayrollPeriodType.Mensual => 30,
        PayrollPeriodType.Extraordinaria => 1,
        _ => 14
    };

    public decimal CalculateIntegrationFactor(int yearsSeniority)
    {
        int vacationDays = yearsSeniority switch
        {
            <= 1 => 14,
            2 => 16,
            3 => 18,
            4 => 20,
            _ => 22
        };
        decimal vacationBonus = vacationDays * 0.50m;
        decimal christmasBonus = 30.0m;
        decimal factor = (365m + christmasBonus + vacationBonus) / 365m;
        return Math.Round(factor, 4);
    }

    public decimal CalculateSbc(decimal dailySalary, int yearsSeniority)
    {
        decimal factor = CalculateIntegrationFactor(yearsSeniority);
        decimal sbc = dailySalary * factor;
        decimal maxSbc = DailyUmaValue * 25.0m;
        return Math.Round(Math.Min(sbc, maxSbc), 2);
    }

    public decimal CalculateProgressiveIsr(decimal taxableAmount, PayrollPeriodType periodType)
        => PayrollEngineDbCalculator.CalculateProgressiveIsr(_serviceProvider, CompanyId, taxableAmount, GetDefaultDaysForPeriod(periodType));

    public decimal CalculateEmploymentSubsidy(decimal taxableAmount, PayrollPeriodType periodType)
        => PayrollEngineDbCalculator.CalculateEmploymentSubsidy(_serviceProvider, CompanyId, taxableAmount, GetDefaultDaysForPeriod(periodType));

    public decimal CalculateEmployeeImss(decimal sbc, int days)
    {
        if (sbc <= 0 || days <= 0) return 0m;
        decimal rate = PayrollEngineDbCalculator.ResolveImssRate(_serviceProvider, CompanyId, isEmployer: false, fallbackRate: 0.02375m);
        return Math.Round(sbc * days * rate, 2);
    }

    public decimal CalculateEmployerImss(decimal sbc, int days)
    {
        if (sbc <= 0 || days <= 0) return 0m;
        decimal rate = PayrollEngineDbCalculator.ResolveImssRate(_serviceProvider, CompanyId, isEmployer: true, fallbackRate: 0.225m);
        return Math.Round(sbc * days * rate, 2);
    }

    public decimal CalculateStatePayrollTax(decimal totalGross)
    {
        if (totalGross <= 0) return 0m;
        return Math.Round(totalGross * StatePayrollTaxRate, 2);
    }
}
