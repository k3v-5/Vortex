using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class StrictProfilePayrollExecutionPolicy : IPayrollExecutionPolicy
{
    private const decimal HighSkillBaseSalary = 4500.00m;
    private const decimal RatePerKilometer = 2.10m;
    private const decimal InternationalBorderCrossingBonus = 900.00m; 
    private const decimal CtpatSecurityExcellenceBonus = 1000.00m;
    private const decimal MaxLoanDeductionPercentage = 0.20m; 

    public DriverPayCalculation CalculateDriverEarnings(
        decimal baseSalary,
        decimal kilometers,
        int completedTrips,
        bool fullSafetyInspectionPassed)
    {
        var effectiveBase = baseSalary > 0 ? baseSalary : HighSkillBaseSalary;
        var kmPay = Math.Round(kilometers * RatePerKilometer, 2, MidpointRounding.AwayFromZero);
        var crossingBonus = Math.Round(completedTrips * InternationalBorderCrossingBonus, 2, MidpointRounding.AwayFromZero);
        var safetyBonus = fullSafetyInspectionPassed ? CtpatSecurityExcellenceBonus : 0m;

        var grossTotal = effectiveBase + kmPay + crossingBonus + safetyBonus;

        return new DriverPayCalculation(
            BasePay: effectiveBase,
            KilometerPay: kmPay,
            TripBonus: crossingBonus,
            SafetyBonus: safetyBonus,
            GrossTotal: grossTotal,
            SchemeApplied: "StrictProfilePayrollExecutionPolicy (Vortex Logistics B-1 / FAST: Base $4,500 + $900/Cruce Transfer + $1,000 Bono Seguridad)"
        );
    }

    public StatutoryDeductionsResult CalculateStatutoryDeductions(decimal grossSalary, decimal integratedDailySalary)
    {

        var isr = Math.Round(grossSalary * 0.145m, 2, MidpointRounding.AwayFromZero);

        var weeklySdiBase = (integratedDailySalary > 0 ? integratedDailySalary : (grossSalary / 7m)) * 7m;
        var imss = Math.Round(weeklySdiBase * 0.0265m, 2, MidpointRounding.AwayFromZero);

        var totalDeductions = isr + imss;
        var effectiveRate = grossSalary > 0 ? Math.Round((totalDeductions / grossSalary) * 100m, 2) : 0m;

        return new StatutoryDeductionsResult(
            IsrWithholding: isr,
            ImssWorkerContribution: imss,
            TotalStatutoryDeductions: totalDeductions,
            EffectiveTaxRatePercent: effectiveRate
        );
    }

    public LoanDeductionValidationResult ValidateLoanDeduction(decimal netSalaryBeforeLoans, decimal requestedDeduction)
    {
        var maxAllowed = Math.Round(netSalaryBeforeLoans * MaxLoanDeductionPercentage, 2, MidpointRounding.AwayFromZero);

        if (requestedDeduction <= maxAllowed)
        {
            return new LoanDeductionValidationResult(
                IsAllowed: true,
                MaxDeductionAllowed: maxAllowed,
                AdjustedDeduction: requestedDeduction,
                Reason: "Deducción de préstamo autorizada dentro del tope corporativo de solvencia del 20% (Vortex Logistics)."
            );
        }

        return new LoanDeductionValidationResult(
            IsAllowed: false,
            MaxDeductionAllowed: maxAllowed,
            AdjustedDeduction: maxAllowed,
            Reason: $"La cuota solicitada (${requestedDeduction:N2}) supera el límite prudencial de solvencia del 20% (${maxAllowed:N2}) exigido por la política Seguridad. Ajustada al límite."
        );
    }

    public StampingEvaluationResult EvaluateReceiptForStamping(PayrollReceipt receipt)
    {
        var errors = new List<string>();

        if (receipt.NetPay <= 0)
        {
            errors.Add("El recibo de nómina debe tener un importe neto a pagar mayor a cero para ser timbrado.");
        }

        if (string.IsNullOrWhiteSpace(receipt.Rfc) || receipt.Rfc.Trim().Length < 13)
        {
            errors.Add("El RFC del operador es mandatorio con homoclave completa (exactamente 13 caracteres para personas físicas).");
        }

        if (string.IsNullOrWhiteSpace(receipt.Curp) || receipt.Curp.Trim().Length != 18)
        {
            errors.Add("La CURP del operador debe tener exactamente 18 caracteres alfanuméricos según el estándar RENAPO.");
        }

        if (string.IsNullOrWhiteSpace(receipt.Nss) || receipt.Nss.Trim().Length < 11)
        {
            errors.Add("El NSS IMSS del operador debe contar con 11 dígitos para timbrado fiscal binacional.");
        }

        if (receipt.Items.Count == 0)
        {
            errors.Add("El recibo de nómina no cuenta con conceptos de percepciones o deducciones desglosados.");
        }

        return new StampingEvaluationResult(
            CanBeStamped: errors.Count == 0,
            ValidationErrors: errors
        );
    }
}
