using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public record SavingsContributionCalculation(
    decimal EmployeeRequestedContribution,
    decimal EmployeeAllowedContribution,
    decimal EmployerMatchingContribution,
    decimal TotalContribution,
    bool IsWithinLisrLimit,
    decimal LisrExemptLimit,
    string ComplianceNotes
);

public record LoanAmortizationScheduleItem(
    int InstallmentNumber,
    DateTime DueDateUtc,
    decimal PrincipalAmount,
    decimal InterestAmount,
    decimal TotalInstallmentAmount,
    decimal RemainingBalance
);

public record CafeteriaPricingCalculation(
    decimal MenuItemBasePrice,
    decimal EmployerSubsidyAmount,
    decimal EmployeeChargeAmount,
    decimal UmaDailyValue,
    decimal MinEmployeeChargeForSbcExemption,
    bool IsExemptFromSbcIntegration,
    string ComplianceNotes
);

public interface ISavingsAndCafeteriaPolicy
{
    int CompanyId { get; }
    string CompanyName { get; }

    decimal MaxSavingsPercentageOfSalary { get; }
    decimal MaxMonthlySavingsCap { get; }
    decimal EmployerMatchingPercentage { get; }
    decimal MaxEmployerMatchingPercentageOfSalary { get; }

    decimal MaxLoanPercentageOfSavingsBalance { get; }
    decimal AnnualLoanInterestRate { get; }
    decimal TripartiteApprovalThresholdAmount { get; }
    bool RequiresTripartiteApproval(decimal loanAmount);

    decimal CafeteriaSubsidyPercentage { get; }
    decimal MinEmployeeChargePercentageOfUma { get; } 

    SavingsContributionCalculation CalculateContribution(decimal monthlySalary, decimal requestedContribution, decimal umaDaily);
    List<LoanAmortizationScheduleItem> GenerateAmortizationSchedule(decimal principal, int installmentCount, string periodicity, DateTime startDateUtc);
    CafeteriaPricingCalculation CalculateMealPricing(decimal basePrice, decimal currentUmaDaily);
    string SignTransaction(string payload, string secretKey);
}

public class SavingsAndCafeteriaStandardPolicy : ISavingsAndCafeteriaPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string CompanyName => "Vortex Transportes (VTX)";

    public decimal MaxSavingsPercentageOfSalary => 10.0m;
    public decimal MaxMonthlySavingsCap => 5000.0m;
    public decimal EmployerMatchingPercentage => 50.0m;
    public decimal MaxEmployerMatchingPercentageOfSalary => 5.0m;

    public decimal MaxLoanPercentageOfSavingsBalance => 80.0m;
    public decimal AnnualLoanInterestRate => 12.0m; 
    public decimal TripartiteApprovalThresholdAmount => 25000.0m;

    public decimal CafeteriaSubsidyPercentage => 60.0m;
    public decimal MinEmployeeChargePercentageOfUma => 20.0m; 

    public bool RequiresTripartiteApproval(decimal loanAmount) => loanAmount >= TripartiteApprovalThresholdAmount;

    public SavingsContributionCalculation CalculateContribution(decimal monthlySalary, decimal requestedContribution, decimal umaDaily)
    {

        var maxSalaryAllowed = monthlySalary * (MaxSavingsPercentageOfSalary / 100.0m);
        var allowedEmployee = Math.Min(requestedContribution, Math.Min(maxSalaryAllowed, MaxMonthlySavingsCap));

        var employerMatch = Math.Min(allowedEmployee * (EmployerMatchingPercentage / 100.0m), monthlySalary * (MaxEmployerMatchingPercentageOfSalary / 100.0m));

        var lisrMonthlyExemptCap = (umaDaily * 1.3m * 365m) / 12m;
        var total = allowedEmployee + employerMatch;
        var isWithinLisr = total <= lisrMonthlyExemptCap;

        return new SavingsContributionCalculation(
            requestedContribution,
            Math.Round(allowedEmployee, 2),
            Math.Round(employerMatch, 2),
            Math.Round(total, 2),
            isWithinLisr,
            Math.Round(lisrMonthlyExemptCap, 2),
            isWithinLisr ? "Cumple lineamientos LISR Art. 27 Fracc. XI" : "Supera tope mensual exento LISR; el excedente acumula para ISR"
        );
    }

    public List<LoanAmortizationScheduleItem> GenerateAmortizationSchedule(decimal principal, int installmentCount, string periodicity, DateTime startDateUtc)
    {
        var schedule = new List<LoanAmortizationScheduleItem>();
        if (principal <= 0 || installmentCount <= 0) return schedule;

        var periodicRate = (AnnualLoanInterestRate / 100.0m) / (periodicity.ToUpperInvariant() switch
        {
            "SEMANAL" => 52m,
            "CATORCENAL" => 26m,
            "QUINCENAL" => 24m,
            _ => 12m
        });

        var principalPerInstallment = principal / installmentCount;
        var balance = principal;
        var daysStep = periodicity.ToUpperInvariant() switch
        {
            "SEMANAL" => 7,
            "CATORCENAL" => 14,
            "QUINCENAL" => 15,
            _ => 30
        };

        for (int i = 1; i <= installmentCount; i++)
        {
            var interest = balance * periodicRate;
            var payment = principalPerInstallment + interest;
            balance -= principalPerInstallment;
            if (balance < 0.01m || i == installmentCount) balance = 0m;

            schedule.Add(new LoanAmortizationScheduleItem(
                i,
                startDateUtc.AddDays(i * daysStep),
                Math.Round(principalPerInstallment, 2),
                Math.Round(interest, 2),
                Math.Round(payment, 2),
                Math.Round(balance, 2)
            ));
        }

        return schedule;
    }

    public CafeteriaPricingCalculation CalculateMealPricing(decimal basePrice, decimal currentUmaDaily)
    {
        var subsidy = basePrice * (CafeteriaSubsidyPercentage / 100.0m);
        var employeeCharge = basePrice - subsidy;
        var minForExemption = currentUmaDaily * (MinEmployeeChargePercentageOfUma / 100.0m);
        var isExempt = employeeCharge >= minForExemption;

        return new CafeteriaPricingCalculation(
            basePrice,
            Math.Round(subsidy, 2),
            Math.Round(employeeCharge, 2),
            currentUmaDaily,
            Math.Round(minForExemption, 2),
            isExempt,
            isExempt ? "Exento de integración a SBC IMSS (Art. 27 LSS Fracc. V)" : "Integra al SBC IMSS por cobro inferior al 20% de UMA"
        );
    }

    public string SignTransaction(string payload, string secretKey)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(string.IsNullOrEmpty(secretKey) ? "VTX_SAVINGS_STANDARD_KEY_2026" : secretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash);
    }
}

public class SavingsAndCafeteriaSpecializedPolicy : ISavingsAndCafeteriaPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string CompanyName => "Vortex Logística Especializada (VLE)";

    public decimal MaxSavingsPercentageOfSalary => 13.0m; 
    public decimal MaxMonthlySavingsCap => 8500.0m;
    public decimal EmployerMatchingPercentage => 100.0m; 
    public decimal MaxEmployerMatchingPercentageOfSalary => 13.0m;

    public decimal MaxLoanPercentageOfSavingsBalance => 100.0m;
    public decimal AnnualLoanInterestRate => 9.6m; 
    public decimal TripartiteApprovalThresholdAmount => 10000.0m;

    public decimal CafeteriaSubsidyPercentage => 75.0m;
    public decimal MinEmployeeChargePercentageOfUma => 20.0m; 

    public bool RequiresTripartiteApproval(decimal loanAmount) => loanAmount >= TripartiteApprovalThresholdAmount;

    public SavingsContributionCalculation CalculateContribution(decimal monthlySalary, decimal requestedContribution, decimal umaDaily)
    {
        var maxSalaryAllowed = monthlySalary * (MaxSavingsPercentageOfSalary / 100.0m);
        var allowedEmployee = Math.Min(requestedContribution, Math.Min(maxSalaryAllowed, MaxMonthlySavingsCap));

        var employerMatch = Math.Min(allowedEmployee * (EmployerMatchingPercentage / 100.0m), monthlySalary * (MaxEmployerMatchingPercentageOfSalary / 100.0m));

        var lisrMonthlyExemptCap = (umaDaily * 1.3m * 365m) / 12m;
        var total = allowedEmployee + employerMatch;
        var isWithinLisr = total <= lisrMonthlyExemptCap;

        return new SavingsContributionCalculation(
            requestedContribution,
            Math.Round(allowedEmployee, 2),
            Math.Round(employerMatch, 2),
            Math.Round(total, 2),
            isWithinLisr,
            Math.Round(lisrMonthlyExemptCap, 2),
            isWithinLisr ? "Cumple lineamientos Control Interno y LISR Art. 27 Fracc. XI al 100%" : "Alerta Control Interno: Excede tope de exención fiscal LISR"
        );
    }

    public List<LoanAmortizationScheduleItem> GenerateAmortizationSchedule(decimal principal, int installmentCount, string periodicity, DateTime startDateUtc)
    {
        var schedule = new List<LoanAmortizationScheduleItem>();
        if (principal <= 0 || installmentCount <= 0) return schedule;

        var periodicRate = (AnnualLoanInterestRate / 100.0m) / (periodicity.ToUpperInvariant() switch
        {
            "SEMANAL" => 52m,
            "CATORCENAL" => 26m,
            "QUINCENAL" => 24m,
            _ => 12m
        });

        var principalPerInstallment = principal / installmentCount;
        var balance = principal;
        var daysStep = periodicity.ToUpperInvariant() switch
        {
            "SEMANAL" => 7,
            "CATORCENAL" => 14,
            "QUINCENAL" => 15,
            _ => 30
        };

        for (int i = 1; i <= installmentCount; i++)
        {
            var interest = balance * periodicRate;
            var payment = principalPerInstallment + interest;
            balance -= principalPerInstallment;
            if (balance < 0.01m || i == installmentCount) balance = 0m;

            schedule.Add(new LoanAmortizationScheduleItem(
                i,
                startDateUtc.AddDays(i * daysStep),
                Math.Round(principalPerInstallment, 2),
                Math.Round(interest, 2),
                Math.Round(payment, 2),
                Math.Round(balance, 2)
            ));
        }

        return schedule;
    }

    public CafeteriaPricingCalculation CalculateMealPricing(decimal basePrice, decimal currentUmaDaily)
    {
        var subsidy = basePrice * (CafeteriaSubsidyPercentage / 100.0m);
        var employeeCharge = basePrice - subsidy;
        var minForExemption = currentUmaDaily * (MinEmployeeChargePercentageOfUma / 100.0m);
        var isExempt = employeeCharge >= minForExemption;

        return new CafeteriaPricingCalculation(
            basePrice,
            Math.Round(subsidy, 2),
            Math.Round(employeeCharge, 2),
            currentUmaDaily,
            Math.Round(minForExemption, 2),
            isExempt,
            isExempt ? "Control Interno Validado: Exento de integración a SBC IMSS (Art. 27 LSS Fracc. V)" : "Alerta de Auditoría: No cumple con mínimo del 20% de UMA para exención SBC"
        );
    }

    public string SignTransaction(string payload, string secretKey)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(string.IsNullOrEmpty(secretKey) ? "VTX_SAVINGS_SPECIALIZED_KEY_2026" : secretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash);
    }
}

public static class SavingsAndCafeteriaPolicyFactory
{
    private static readonly ISavingsAndCafeteriaPolicy StandardPolicy = new SavingsAndCafeteriaStandardPolicy();
    private static readonly ISavingsAndCafeteriaPolicy SpecializedPolicy = new SavingsAndCafeteriaSpecializedPolicy();
    private static readonly Dictionary<int, ISavingsAndCafeteriaPolicy> PoliciesByCompany = new()
    {
        [TenantPolicyDefaults.StandardProfileId] = StandardPolicy,
        [TenantPolicyDefaults.SpecializedProfileId] = SpecializedPolicy
    };

    public static ISavingsAndCafeteriaPolicy GetPolicy(int companyId) =>
        PoliciesByCompany.TryGetValue(companyId, out var policy) ? policy : StandardPolicy;
}
