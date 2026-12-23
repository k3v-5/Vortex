using System;

namespace Vortex.Domain.Policies;

public interface IPayrollIncidentsPolicy
{
    string PolicyName { get; }
    int CompanyId { get; }

        decimal MaxDeductionPercentageOfNetSalary { get; }

        int MaxUnjustifiedAbsencesThreshold { get; }

        decimal RequireHmacAdjustmentAmountThreshold { get; }

        bool RequireStrictRfcNssValidationInLayout { get; }

        bool RequireDualSignaturesForNonFiscalDisbursement { get; }

        bool ValidateManualAdjustment(decimal currentBalance, decimal adjustmentAmount, string adjustmentType, out string validationError);
}

public class PayrollIncidentsDefaultPolicy : IPayrollIncidentsPolicy
{
    public string PolicyName => "Vortex - Operación Logística Estándar";
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public decimal MaxDeductionPercentageOfNetSalary => 30.0m;
    public int MaxUnjustifiedAbsencesThreshold => 3;
    public decimal RequireHmacAdjustmentAmountThreshold => 25000.0m;
    public bool RequireStrictRfcNssValidationInLayout => false;
    public bool RequireDualSignaturesForNonFiscalDisbursement => false;

    public bool ValidateManualAdjustment(decimal currentBalance, decimal adjustmentAmount, string adjustmentType, out string validationError)
    {
        validationError = string.Empty;
        if (adjustmentAmount <= 0)
        {
            validationError = "El monto de ajuste debe ser estrictamente positivo.";
            return false;
        }

        if (adjustmentType == "Credit" && (currentBalance - adjustmentAmount) < 0)
        {
            validationError = "El abono/crédito no puede dejar el saldo programado en negativo.";
            return false;
        }

        return true;
    }
}

public class PayrollIncidentsSpecializedPolicy : IPayrollIncidentsPolicy
{
    public string PolicyName => "Vortex - Control & Auditoría Especializada";
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public decimal MaxDeductionPercentageOfNetSalary => 25.0m;
    public int MaxUnjustifiedAbsencesThreshold => 3;
    public decimal RequireHmacAdjustmentAmountThreshold => 5000.0m;
    public bool RequireStrictRfcNssValidationInLayout => true;
    public bool RequireDualSignaturesForNonFiscalDisbursement => true;

    public bool ValidateManualAdjustment(decimal currentBalance, decimal adjustmentAmount, string adjustmentType, out string validationError)
    {
        validationError = string.Empty;
        if (adjustmentAmount <= 0)
        {
            validationError = "El monto de ajuste debe ser estrictamente positivo.";
            return false;
        }

        if (adjustmentType == "Credit" && (currentBalance - adjustmentAmount) < 0)
        {
            validationError = "El abono/crédito no puede sobrepasar el saldo insoluto en política de control.";
            return false;
        }

        if (adjustmentAmount > 50000.0m)
        {
            validationError = "Ajustes individuales mayores a $50,000 MXN requieren autorización del Comité de Compensaciones.";
            return false;
        }

        return true;
    }
}
