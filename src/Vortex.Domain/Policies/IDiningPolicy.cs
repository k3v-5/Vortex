using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record MealCostSplitResult(
    decimal TotalCost,
    decimal CompanySubsidy,
    decimal EmployeeCostShare,
    bool IsExemptFromSbc
);

public interface IDiningPolicy
{
    MealCostSplitResult CalculateMealCostSplit(decimal totalMealCost, bool isLongHaulDriver, MealServiceType serviceType, decimal dailyMinimumWage);
    bool IsExemptFromSbcIntegration(decimal employeeCostShare, decimal dailyMinimumWage);
    bool CanRedeemMultipleMealsPerShift();
    bool RequiresBiometricOrRfidValidation();
    decimal MaximumAllowedDiscrepancyPercentage();
}

public class DefaultDiningPolicy : IDiningPolicy
{
    public MealCostSplitResult CalculateMealCostSplit(decimal totalMealCost, bool isLongHaulDriver, MealServiceType serviceType, decimal dailyMinimumWage)
    {
        decimal subsidyRate = isLongHaulDriver ? 0.70m : 0.50m;
        if (serviceType == MealServiceType.BoxLunchRuta)
            subsidyRate = 0.75m;

        decimal companySubsidy = Math.Round(totalMealCost * subsidyRate, 2);
        decimal employeeShare = Math.Max(0m, totalMealCost - companySubsidy);

        bool isExemptSbc = IsExemptFromSbcIntegration(employeeShare, dailyMinimumWage);

        return new MealCostSplitResult(
            totalMealCost,
            companySubsidy,
            employeeShare,
            isExemptSbc
        );
    }

    public bool IsExemptFromSbcIntegration(decimal employeeCostShare, decimal dailyMinimumWage)
    {

        decimal twentyPercentMinimumWage = Math.Round(dailyMinimumWage * 0.20m, 2);
        return employeeCostShare >= twentyPercentMinimumWage;
    }

    public bool CanRedeemMultipleMealsPerShift()
    {
        return false; 
    }

    public bool RequiresBiometricOrRfidValidation()
    {
        return false; 
    }

    public decimal MaximumAllowedDiscrepancyPercentage()
    {
        return 2.0m; 
    }
}

public class StrictProfileDiningPolicy : IDiningPolicy
{
    public MealCostSplitResult CalculateMealCostSplit(decimal totalMealCost, bool isLongHaulDriver, MealServiceType serviceType, decimal dailyMinimumWage)
    {

        if (isLongHaulDriver || serviceType == MealServiceType.BoxLunchRuta)
        {
            return new MealCostSplitResult(
                totalMealCost,
                totalMealCost,
                0m,
                false 
            );
        }

        decimal companySubsidy = Math.Round(totalMealCost * 0.60m, 2);
        decimal employeeShare = Math.Max(0m, totalMealCost - companySubsidy);

        bool isExemptSbc = IsExemptFromSbcIntegration(employeeShare, dailyMinimumWage);

        return new MealCostSplitResult(
            totalMealCost,
            companySubsidy,
            employeeShare,
            isExemptSbc
        );
    }

    public bool IsExemptFromSbcIntegration(decimal employeeCostShare, decimal dailyMinimumWage)
    {
        decimal twentyPercentMinimumWage = Math.Round(dailyMinimumWage * 0.20m, 2);
        return employeeCostShare >= twentyPercentMinimumWage;
    }

    public bool CanRedeemMultipleMealsPerShift()
    {
        return false; 
    }

    public bool RequiresBiometricOrRfidValidation()
    {
        return true; 
    }

    public decimal MaximumAllowedDiscrepancyPercentage()
    {
        return 0.0m; 
    }
}
