using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record DriverPayCalculation(
    decimal BasePay,
    decimal KilometerPay,
    decimal TripBonus,
    decimal SafetyBonus,
    decimal GrossTotal,
    string SchemeApplied
);

public record StatutoryDeductionsResult(
    decimal IsrWithholding,
    decimal ImssWorkerContribution,
    decimal TotalStatutoryDeductions,
    decimal EffectiveTaxRatePercent
);

public record LoanDeductionValidationResult(
    bool IsAllowed,
    decimal MaxDeductionAllowed,
    decimal AdjustedDeduction,
    string Reason
);

public record StampingEvaluationResult(
    bool CanBeStamped,
    IReadOnlyList<string> ValidationErrors
);

public interface IPayrollExecutionPolicy
{
    DriverPayCalculation CalculateDriverEarnings(decimal baseSalary, decimal kilometers, int completedTrips, bool fullSafetyInspectionPassed);
    StatutoryDeductionsResult CalculateStatutoryDeductions(decimal grossSalary, decimal integratedDailySalary);
    LoanDeductionValidationResult ValidateLoanDeduction(decimal netSalaryBeforeLoans, decimal requestedDeduction);
    StampingEvaluationResult EvaluateReceiptForStamping(PayrollReceipt receipt);
}
