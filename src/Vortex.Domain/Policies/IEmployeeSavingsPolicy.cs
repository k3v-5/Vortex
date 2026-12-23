using System;

namespace Vortex.Domain.Policies;

public interface IEmployeeSavingsPolicy
{
    decimal GetMaxMonthlySavingsLimit();
    decimal GetAnnualLoanInterestRate();
    decimal GetMaxLoanRatioAgainstSavings();
    bool RequiresThreeCommitteeSignatures(decimal loanAmount);
    bool AllowsExtraordinaryContributions();
    int GetMaxLoanTermMonths();
    bool RequiresSpeiOnlyForExtraordinaryContributions();
}

public class DefaultEmployeeSavingsPolicy : IEmployeeSavingsPolicy
{
    public decimal GetMaxMonthlySavingsLimit() => 10000.0m;
    public decimal GetAnnualLoanInterestRate() => 12.0m;
    public decimal GetMaxLoanRatioAgainstSavings() => 2.5m;
    public bool RequiresThreeCommitteeSignatures(decimal loanAmount) => loanAmount > 15000.0m;
    public bool AllowsExtraordinaryContributions() => true;
    public int GetMaxLoanTermMonths() => 12;
    public bool RequiresSpeiOnlyForExtraordinaryContributions() => false;
}

public class StrictProfileEmployeeSavingsPolicy : IEmployeeSavingsPolicy
{
    public decimal GetMaxMonthlySavingsLimit() => 15000.0m;
    public decimal GetAnnualLoanInterestRate() => 6.0m; 
    public decimal GetMaxLoanRatioAgainstSavings() => 3.0m;
    public bool RequiresThreeCommitteeSignatures(decimal loanAmount) => true; 
    public bool AllowsExtraordinaryContributions() => true;
    public int GetMaxLoanTermMonths() => 18;
    public bool RequiresSpeiOnlyForExtraordinaryContributions() => true; 
}
