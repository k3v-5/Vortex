using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Policies;

internal static class PayrollEngineDbCalculator
{
    private static readonly (decimal LowerLimit, decimal FixedFee, decimal Rate)[] FallbackIsrMonthlyBrackets =
    [
        (0.01m, 0.00m, 0.0192m),
        (746.05m, 14.32m, 0.0640m),
        (6332.06m, 371.83m, 0.1088m),
        (11128.02m, 893.63m, 0.1600m),
        (12935.83m, 1182.88m, 0.1792m),
        (15487.72m, 1640.18m, 0.2136m),
        (31236.50m, 5004.12m, 0.2352m),
        (49233.01m, 9236.89m, 0.3000m),
        (93993.91m, 22665.17m, 0.3200m),
        (125325.21m, 32691.18m, 0.3400m),
        (375975.62m, 117912.32m, 0.3500m)
    ];

    public static decimal ResolveStatePayrollTaxRate(IServiceProvider? sp, int companyId, decimal defaultRate)
    {
        var map = TenantPolicyConfigReader.LoadConfigMap(sp, companyId);
        var configured = TenantPolicyConfigReader.GetRate(map, -1m, "Payroll.StateTaxRate", "Payroll.IsnRate", "ISN_RATE");
        if (configured >= 0m) return configured;

        var dbRate = TenantPolicyConfigReader.QueryDb(sp, db =>
            db.StatePayrollTaxRateConfigurations
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(s => !s.IsDeleted && s.Status == "ACTIVO" && (s.CompanyId == companyId || s.CompanyId == 0))
                .OrderByDescending(s => s.CompanyId == companyId)
                .Select(s => (decimal?)s.TaxRatePercentage)
                .FirstOrDefault());

        if (dbRate.HasValue && dbRate.Value > 0m)
            return dbRate.Value > 1m ? dbRate.Value / 100m : dbRate.Value;

        return defaultRate;
    }

    public static decimal CalculateProgressiveIsr(
        IServiceProvider? sp,
        int companyId,
        decimal taxableAmount,
        int periodDays)
    {
        if (taxableAmount <= 0m || periodDays <= 0) return 0m;

        decimal monthlyEquivalent = (taxableAmount / periodDays) * 30.4167m;

        var dbBrackets = TenantPolicyConfigReader.QueryDb(sp, db =>
        {
            var query = db.TaxWithholdingBracketRecords
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(b => !b.IsDeleted && b.IsActive &&
                            (b.CompanyId == companyId || b.CompanyId == 0) &&
                            b.BracketType == "ISR" &&
                            b.Periodicity == "Monthly");

            var targetYear = query
                .OrderByDescending(b => b.CompanyId == companyId)
                .ThenByDescending(b => b.FiscalYear)
                .Select(b => (int?)b.FiscalYear)
                .FirstOrDefault();

            if (!targetYear.HasValue) return new List<(decimal LowerLimit, decimal FixedFee, decimal Rate)>();

            var targetCid = query.Any(b => b.CompanyId == companyId && b.FiscalYear == targetYear.Value)
                ? companyId
                : 0;

            return query
                .Where(b => b.CompanyId == targetCid && b.FiscalYear == targetYear.Value)
                .OrderBy(b => b.LowerLimit)
                .Select(b => new ValueTuple<decimal, decimal, decimal>(
                    b.LowerLimit,
                    b.FixedFee,
                    b.OverLimitPercentage > 1m ? b.OverLimitPercentage / 100m : b.OverLimitPercentage))
                .ToList();
        });

        (decimal LowerLimit, decimal FixedFee, decimal Rate)[] brackets = dbBrackets is { Count: > 0 }
            ? dbBrackets.Select(b => (LowerLimit: b.Item1, FixedFee: b.Item2, Rate: b.Item3)).ToArray()
            : FallbackIsrMonthlyBrackets;

        decimal monthlyIsr = 0m;
        for (int i = brackets.Length - 1; i >= 0; i--)
        {
            if (monthlyEquivalent >= brackets[i].LowerLimit)
            {
                decimal excess = monthlyEquivalent - brackets[i].LowerLimit;
                monthlyIsr = brackets[i].FixedFee + (excess * brackets[i].Rate);
                break;
            }
        }

        decimal periodIsr = (monthlyIsr / 30.4167m) * periodDays;
        return Math.Round(Math.Max(0m, periodIsr), 2);
    }

    public static decimal CalculateEmploymentSubsidy(
        IServiceProvider? sp,
        int companyId,
        decimal taxableAmount,
        int periodDays)
    {
        if (taxableAmount <= 0m || periodDays <= 0) return 0m;

        decimal monthlyEquivalent = (taxableAmount / periodDays) * 30.4167m;

        var dbSubsidies = TenantPolicyConfigReader.QueryDb(sp, db =>
        {
            var query = db.TaxWithholdingBracketRecords
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(b => !b.IsDeleted && b.IsActive &&
                            (b.CompanyId == companyId || b.CompanyId == 0) &&
                            b.BracketType == "EMPLOYMENT_SUBSIDY" &&
                            b.Periodicity == "Monthly");

            var targetYear = query
                .OrderByDescending(b => b.CompanyId == companyId)
                .ThenByDescending(b => b.FiscalYear)
                .Select(b => (int?)b.FiscalYear)
                .FirstOrDefault();

            if (!targetYear.HasValue) return new List<TaxWithholdingBracketRecord>();

            var targetCid = query.Any(b => b.CompanyId == companyId && b.FiscalYear == targetYear.Value)
                ? companyId
                : 0;

            return query
                .Where(b => b.CompanyId == targetCid && b.FiscalYear == targetYear.Value)
                .OrderBy(b => b.LowerLimit)
                .ToList();
        });

        decimal monthlySubsidy = 0m;
        if (dbSubsidies is { Count: > 0 })
        {
            var match = dbSubsidies.FirstOrDefault(s =>
                monthlyEquivalent >= s.LowerLimit && (monthlyEquivalent <= s.UpperLimit || s.UpperLimit == 0m));
            monthlySubsidy = match?.EmploymentSubsidyAmount ?? 0m;
        }
        else if (monthlyEquivalent <= 9081.00m)
        {
            monthlySubsidy = 390.12m;
        }

        if (monthlySubsidy <= 0m) return 0m;
        decimal periodSubsidy = (monthlySubsidy / 30.4167m) * periodDays;
        return Math.Round(periodSubsidy, 2);
    }

    public static decimal ResolveImssRate(
        IServiceProvider? sp,
        int companyId,
        bool isEmployer,
        decimal fallbackRate)
    {
        var map = TenantPolicyConfigReader.LoadConfigMap(sp, companyId);
        var ruleRate = isEmployer
            ? TenantPolicyConfigReader.GetRate(map, -1m, "Payroll.ImssEmployerRate", "IMSS_EMPLOYER_RATE")
            : TenantPolicyConfigReader.GetRate(map, -1m, "Payroll.ImssEmployeeRate", "IMSS_EMPLOYEE_RATE");
        if (ruleRate >= 0m) return ruleRate;

        var dbSum = TenantPolicyConfigReader.QueryDb(sp, db =>
        {
            var query = db.SocialSecurityContributionRateRules
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(r => !r.IsDeleted && r.IsActive && (r.CompanyId == companyId || r.CompanyId == 0));

            var targetYear = query
                .OrderByDescending(r => r.CompanyId == companyId)
                .ThenByDescending(r => r.FiscalYear)
                .Select(r => (int?)r.FiscalYear)
                .FirstOrDefault();

            if (!targetYear.HasValue) return (decimal?)null;

            var targetCid = query.Any(r => r.CompanyId == companyId && r.FiscalYear == targetYear.Value)
                ? companyId
                : 0;

            var rates = query.Where(r => r.CompanyId == targetCid && r.FiscalYear == targetYear.Value).ToList();
            if (rates.Count == 0) return (decimal?)null;

            return isEmployer
                ? rates.Sum(r => (r.EmployerRatePercentage + (r.AppliesRiskClass ? r.RiskPremiumRate : 0m)) / 100m)
                : rates.Sum(r => r.EmployeeRatePercentage / 100m);
        });

        return dbSum.HasValue && dbSum.Value > 0m ? dbSum.Value : fallbackRate;
    }
}
