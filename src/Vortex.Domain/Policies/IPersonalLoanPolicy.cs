using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IPersonalLoanPolicy
{
        decimal GetMaxDebtCapacityPercentage(string employeePosition);

        decimal GetDefaultAnnualInterestRate(string agreementCode);

        int GetMaxInstallmentTermQuincenas(string loanType);

        bool RequiresDualApproval(decimal principalAmount);

        decimal GetMaxSalaryAdvanceAmount(decimal employeeDailySalary);

        decimal CalculatePeriodicInstallment(decimal principal, decimal annualInterestRatePercentage, int installmentsCount, LoanDeductionFrequency frequency);
}

public class DefaultPersonalLoanPolicy : IPersonalLoanPolicy
{
    public decimal GetMaxDebtCapacityPercentage(string employeePosition)
    {
        return 30.0m; 
    }

    public decimal GetDefaultAnnualInterestRate(string agreementCode)
    {
        if (agreementCode.Equals("PREST-ORD", StringComparison.OrdinalIgnoreCase) ||
            agreementCode.Equals("PREST-MED", StringComparison.OrdinalIgnoreCase))
        {
            return 0.0m; 
        }

        return 18.0m; 
    }

    public int GetMaxInstallmentTermQuincenas(string loanType)
    {
        return 24; 
    }

    public bool RequiresDualApproval(decimal principalAmount)
    {
        return principalAmount > 20000.00m;
    }

    public decimal GetMaxSalaryAdvanceAmount(decimal employeeDailySalary)
    {
        return Math.Max(1000.00m, employeeDailySalary * 10); 
    }

    public decimal CalculatePeriodicInstallment(decimal principal, decimal annualInterestRatePercentage, int installmentsCount, LoanDeductionFrequency frequency)
    {
        if (installmentsCount <= 0) return principal;

        decimal totalInterest = principal * (annualInterestRatePercentage / 100.0m) * (installmentsCount / (frequency == LoanDeductionFrequency.Semanal ? 52.0m : 24.0m));
        decimal totalPayable = principal + Math.Round(totalInterest, 2);
        return Math.Round(totalPayable / installmentsCount, 2);
    }
}

public class StrictProfilePersonalLoanPolicy : IPersonalLoanPolicy
{
    public decimal GetMaxDebtCapacityPercentage(string employeePosition)
    {
        return 25.0m; 
    }

    public decimal GetDefaultAnnualInterestRate(string agreementCode)
    {
        if (agreementCode.Equals("PREST-MED", StringComparison.OrdinalIgnoreCase) ||
            agreementCode.Equals("PREST-ESC", StringComparison.OrdinalIgnoreCase))
        {
            return 0.0m; 
        }

        return 12.0m; 
    }

    public int GetMaxInstallmentTermQuincenas(string loanType)
    {
        return 16; 
    }

    public bool RequiresDualApproval(decimal principalAmount)
    {
        return true; 
    }

    public decimal GetMaxSalaryAdvanceAmount(decimal employeeDailySalary)
    {
        return Math.Max(1500.00m, employeeDailySalary * 15); 
    }

    public decimal CalculatePeriodicInstallment(decimal principal, decimal annualInterestRatePercentage, int installmentsCount, LoanDeductionFrequency frequency)
    {
        if (installmentsCount <= 0) return principal;

        decimal totalInterest = principal * (annualInterestRatePercentage / 100.0m) * (installmentsCount / (frequency == LoanDeductionFrequency.Semanal ? 52.0m : 24.0m));
        decimal totalPayable = principal + Math.Round(totalInterest, 2);
        return Math.Round(totalPayable / installmentsCount, 2);
    }
}
