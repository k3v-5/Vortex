using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class DefaultPayrollExecutionPolicy : IPayrollExecutionPolicy
{
    private const decimal RatePerKilometer = 1.65m;
    private const decimal StandardTripBonus = 500.00m;
    private const decimal StandardSafetyBonus = 300.00m;
    private const decimal MaxLoanDeductionPercentage = 0.30m; 

    public DriverPayCalculation CalculateDriverEarnings(
        decimal baseSalary,
        decimal kilometers,
        int completedTrips,
        bool fullSafetyInspectionPassed)
    {
        var effectiveBase = baseSalary > 0 ? baseSalary : 2500.00m;
        var kmPay = Math.Round(kilometers * RatePerKilometer, 2, MidpointRounding.AwayFromZero);
        var tripBonus = Math.Round(completedTrips * StandardTripBonus, 2, MidpointRounding.AwayFromZero);
        var safetyBonus = fullSafetyInspectionPassed ? StandardSafetyBonus : 0m;

        var grossTotal = effectiveBase + kmPay + tripBonus + safetyBonus;

        return new DriverPayCalculation(
            BasePay: effectiveBase,
            KilometerPay: kmPay,
            TripBonus: tripBonus,
            SafetyBonus: safetyBonus,
            GrossTotal: grossTotal,
            SchemeApplied: "DefaultPayrollExecutionPolicy (Sueldo Base + $1.65/Km + Bonos Estándar LFT)"
        );
    }

    public StatutoryDeductionsResult CalculateStatutoryDeductions(decimal grossSalary, decimal integratedDailySalary)
    {

        var isr = Math.Round(grossSalary * 0.105m, 2, MidpointRounding.AwayFromZero);

        var weeklySdiBase = (integratedDailySalary > 0 ? integratedDailySalary : (grossSalary / 7m)) * 7m;
        var imss = Math.Round(weeklySdiBase * 0.02375m, 2, MidpointRounding.AwayFromZero);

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
                Reason: "Deducción de préstamo autorizada dentro del tope legal del 30% (LFT Art. 110)."
            );
        }

        return new LoanDeductionValidationResult(
            IsAllowed: false,
            MaxDeductionAllowed: maxAllowed,
            AdjustedDeduction: maxAllowed,
            Reason: $"La cuota solicitada (${requestedDeduction:N2}) excede el tope legal del 30% (${maxAllowed:N2}). Ajustada al máximo permitido."
        );
    }

    public StampingEvaluationResult EvaluateReceiptForStamping(PayrollReceipt receipt)
    {
        var errors = new List<string>();

        if (receipt.NetPay <= 0)
        {
            errors.Add("El recibo de nómina debe tener un importe neto a pagar mayor a cero para ser timbrado.");
        }

        if (string.IsNullOrWhiteSpace(receipt.Rfc) || receipt.Rfc.Trim().Length < 12)
        {
            errors.Add("El RFC del trabajador es inválido o no cumple con la longitud mínima requerida por el SAT (mínimo 12 caracteres).");
        }

        if (string.IsNullOrWhiteSpace(receipt.Curp) || receipt.Curp.Trim().Length < 18)
        {
            errors.Add("La CURP del trabajador es requerida y debe tener exactamente 18 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(receipt.Nss) || receipt.Nss.Trim().Length < 10)
        {
            errors.Add("El NSS (Número de Seguridad Social IMSS) es obligatorio para el timbrado del Complemento de Nómina 1.2.");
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
