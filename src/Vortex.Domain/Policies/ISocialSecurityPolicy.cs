using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ISocialSecurityPolicy
{
    decimal CalculateIntegrationFactor(int seniorityYears);
    decimal CalculateBaseContributionSalary(decimal dailySalary, int seniorityYears, decimal umaValue);
    decimal CalculateImssDisabilityCompanyAbsorption(decimal dailySalary, int daysCount, ImssDisabilityBranchType branch);
    decimal GetWorkRiskPremiumRate();
    decimal CalculateInfonavitMonthlyDeduction(InfonavitDiscountType type, decimal discountValue, decimal sbc, decimal umaValue);
    bool RequiresImmediateIdseTransmission();
    decimal GetMaxSbcCapMultipleOfUma();
}

public class DefaultSocialSecurityPolicy : ISocialSecurityPolicy
{
    public decimal CalculateIntegrationFactor(int seniorityYears)
    {

        int vacationDays = seniorityYears switch
        {
            <= 1 => 12,
            2 => 14,
            3 => 16,
            4 => 18,
            5 => 20,
            <= 10 => 22,
            <= 15 => 24,
            _ => 26
        };

        decimal aguinaldoDays = 15m;
        decimal vacationPremiumRate = 0.25m;
        decimal vacationPremiumDays = vacationDays * vacationPremiumRate;

        decimal factor = (365m + aguinaldoDays + vacationPremiumDays) / 365m;
        return Math.Round(factor, 4, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateBaseContributionSalary(decimal dailySalary, int seniorityYears, decimal umaValue)
    {
        if (dailySalary <= 0) return 0m;

        decimal factor = CalculateIntegrationFactor(seniorityYears);
        decimal sbc = dailySalary * factor;

        decimal maxCap = umaValue * GetMaxSbcCapMultipleOfUma();
        if (sbc > maxCap)
        {
            sbc = maxCap;
        }

        return Math.Round(sbc, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateImssDisabilityCompanyAbsorption(decimal dailySalary, int daysCount, ImssDisabilityBranchType branch)
    {

        return 0.00m;
    }

    public decimal GetWorkRiskPremiumRate()
    {

        return 7.58875m;
    }

    public decimal CalculateInfonavitMonthlyDeduction(InfonavitDiscountType type, decimal discountValue, decimal sbc, decimal umaValue)
    {
        if (discountValue <= 0) return 0m;

        return type switch
        {
            InfonavitDiscountType.PorcentajeSalario => Math.Round(sbc * 30.4166m * (discountValue / 100m), 2, MidpointRounding.AwayFromZero),
            InfonavitDiscountType.CuotaFijaPesos => Math.Round(discountValue, 2, MidpointRounding.AwayFromZero),
            InfonavitDiscountType.FactorDescuentoVsmUma => Math.Round(discountValue * umaValue, 2, MidpointRounding.AwayFromZero),
            _ => 0m
        };
    }

    public bool RequiresImmediateIdseTransmission() => false;

    public decimal GetMaxSbcCapMultipleOfUma() => 25.0m;
}

public class StrictProfileSocialSecurityPolicy : ISocialSecurityPolicy
{
    public decimal CalculateIntegrationFactor(int seniorityYears)
    {

        int vacationDays = seniorityYears switch
        {
            <= 1 => 14,
            2 => 16,
            3 => 18,
            4 => 20,
            5 => 22,
            _ => 26
        };

        decimal aguinaldoDays = 30m;
        decimal vacationPremiumRate = 0.50m;
        decimal vacationPremiumDays = vacationDays * vacationPremiumRate;

        decimal factor = (365m + aguinaldoDays + vacationPremiumDays) / 365m;
        return Math.Round(factor, 4, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateBaseContributionSalary(decimal dailySalary, int seniorityYears, decimal umaValue)
    {
        if (dailySalary <= 0) return 0m;

        decimal factor = CalculateIntegrationFactor(seniorityYears);
        decimal sbc = dailySalary * factor;

        decimal maxCap = umaValue * GetMaxSbcCapMultipleOfUma();
        if (sbc > maxCap)
        {
            sbc = maxCap;
        }

        return Math.Round(sbc, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateImssDisabilityCompanyAbsorption(decimal dailySalary, int daysCount, ImssDisabilityBranchType branch)
    {

        if (branch == ImssDisabilityBranchType.EnfermedadGeneralEG)
        {
            int daysToAbsorb = Math.Min(daysCount, 3);
            return Math.Round(dailySalary * daysToAbsorb, 2, MidpointRounding.AwayFromZero);
        }

        if (branch == ImssDisabilityBranchType.AccidenteEnTrayecto)
        {
            return Math.Round(dailySalary * daysCount * 0.40m, 2, MidpointRounding.AwayFromZero);
        }

        return 0.00m;
    }

    public decimal GetWorkRiskPremiumRate()
    {

        return 4.85000m;
    }

    public decimal CalculateInfonavitMonthlyDeduction(InfonavitDiscountType type, decimal discountValue, decimal sbc, decimal umaValue)
    {
        if (discountValue <= 0) return 0m;

        return type switch
        {
            InfonavitDiscountType.PorcentajeSalario => Math.Round(sbc * 30.4166m * (discountValue / 100m), 2, MidpointRounding.AwayFromZero),
            InfonavitDiscountType.CuotaFijaPesos => Math.Round(discountValue, 2, MidpointRounding.AwayFromZero),
            InfonavitDiscountType.FactorDescuentoVsmUma => Math.Round(discountValue * umaValue, 2, MidpointRounding.AwayFromZero),
            _ => 0m
        };
    }

    public bool RequiresImmediateIdseTransmission() => true;

    public decimal GetMaxSbcCapMultipleOfUma() => 25.0m;
}
