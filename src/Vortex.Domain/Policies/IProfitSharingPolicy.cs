using System;

namespace Vortex.Domain.Policies;

public interface IProfitSharingPolicy
{
    int CompanyId { get; }
    string CompanyName { get; }

        decimal CalculateLegalPtuCap(decimal dailyWage, decimal threeYearsAveragePtu);

        decimal CalculateTaxExemption(decimal grossPtu, decimal umaValue);

        decimal CalculateEstimatedIncomeTax(decimal taxablePtu, decimal monthlyWage);

        bool RequiresMixedCommissionApproval { get; }

        bool RequiresHmacSha256Authorization { get; }

        bool RequiresSignedPhysicalMarbete { get; }

        decimal SuggestedMonthlyPtuProvisionRate { get; }
}

public class ProfitSharingDefaultPolicy : IProfitSharingPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string CompanyName => "Vortex Transportes (VTX)";

    public decimal CalculateLegalPtuCap(decimal dailyWage, decimal threeYearsAveragePtu)
    {

        var threeMonthsSalary = dailyWage * 90m;
        return Math.Max(threeMonthsSalary, threeYearsAveragePtu);
    }

    public decimal CalculateTaxExemption(decimal grossPtu, decimal umaValue)
    {

        var maxExemption = umaValue * 15m;
        return Math.Min(grossPtu, maxExemption);
    }

    public decimal CalculateEstimatedIncomeTax(decimal taxablePtu, decimal monthlyWage)
    {
        if (taxablePtu <= 0m) return 0m;

        var effectiveTaxRate = monthlyWage switch
        {
            <= 10000m => 0.08m,
            <= 25000m => 0.15m,
            <= 45000m => 0.22m,
            _ => 0.28m
        };

        return Math.Round(taxablePtu * (decimal)effectiveTaxRate, 2);
    }

    public bool RequiresMixedCommissionApproval => false;
    public bool RequiresHmacSha256Authorization => false;
    public bool RequiresSignedPhysicalMarbete => false;
    public decimal SuggestedMonthlyPtuProvisionRate => 0.0833m; 
}

public class ProfitSharingStrictPolicy : IProfitSharingPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string CompanyName => "Vortex Logística Especializada (VLE)";

    public decimal CalculateLegalPtuCap(decimal dailyWage, decimal threeYearsAveragePtu)
    {
        var threeMonthsSalary = dailyWage * 90m;
        return Math.Max(threeMonthsSalary, threeYearsAveragePtu);
    }

    public decimal CalculateTaxExemption(decimal grossPtu, decimal umaValue)
    {
        var maxExemption = umaValue * 15m;
        return Math.Min(grossPtu, maxExemption);
    }

    public decimal CalculateEstimatedIncomeTax(decimal taxablePtu, decimal monthlyWage)
    {
        if (taxablePtu <= 0m) return 0m;

        var effectiveTaxRate = monthlyWage switch
        {
            <= 12000m => 0.095m,
            <= 30000m => 0.175m,
            <= 60000m => 0.245m,
            _ => 0.300m
        };

        return Math.Round(taxablePtu * (decimal)effectiveTaxRate, 2);
    }

    public bool RequiresMixedCommissionApproval => true;
    public bool RequiresHmacSha256Authorization => true;
    public bool RequiresSignedPhysicalMarbete => true;
    public decimal SuggestedMonthlyPtuProvisionRate => 0.1000m; 
}
