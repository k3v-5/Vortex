using Vortex.Common.Results;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class OperationalExpenseVerificationStandardPolicy : IOperationalExpenseVerificationPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyCode => "POL-EXP-VERIF-STD-01";
    public string PolicyName => "Política Estándar de Comprobación de Gastos y Viáticos";
    public int MaxDaysToVerifyExpense => 7;
    public decimal MaxNonDeductibleCashAllowanceMxn => 1500m;
    public decimal AmountThresholdRequiringSoxHmacMxn => 10000m;
    public decimal MaxPayrollAgreementDeductionRatioPercent => 30m;
    public bool RequireXmlUuidForHighwayExpenses => false;

    public Result<bool> ValidateExpenseReceiptVerification(
        string documentType,
        decimal netAmountMxn,
        bool isFiscalDeductible,
        string? cfdiUuid,
        string? authorizationTokenHmac)
    {
        if (netAmountMxn <= 0m)
            return Result<bool>.Failure("El importe neto comprobado debe ser mayor a cero.", "EXP_INVALID_AMOUNT");

        if (!isFiscalDeductible && netAmountMxn > MaxNonDeductibleCashAllowanceMxn && string.IsNullOrWhiteSpace(authorizationTokenHmac))
        {
            return Result<bool>.Failure(
                $"En política estándar los gastos sin requisitos fiscales mayores a ${MaxNonDeductibleCashAllowanceMxn:N2} MXN requieren token de autorización gerencial.",
                "STD_NON_FISCAL_LIMIT_EXCEEDED");
        }

        if (netAmountMxn >= AmountThresholdRequiringSoxHmacMxn && string.IsNullOrWhiteSpace(authorizationTokenHmac))
        {
            return Result<bool>.Failure(
                $"Comprobaciones iguales o mayores a ${AmountThresholdRequiringSoxHmacMxn:N2} MXN requieren token de firma criptográfica.",
                "STD_HMAC_REQUIRED");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateBalanceToAgreementConversion(
        decimal pendingBalanceMxn,
        int installmentsCount,
        string? authorizationTokenHmac)
    {
        if (pendingBalanceMxn <= 0m)
            return Result<bool>.Failure("El saldo pendiente para convenio debe ser mayor a cero.", "EXP_AGREEMENT_ZERO");

        if (installmentsCount < 1 || installmentsCount > 24)
            return Result<bool>.Failure("El número de parcialidades debe estar entre 1 y 24.", "EXP_AGREEMENT_INSTALLMENTS");

        if (pendingBalanceMxn >= AmountThresholdRequiringSoxHmacMxn && string.IsNullOrWhiteSpace(authorizationTokenHmac))
        {
            return Result<bool>.Failure(
                $"Convenios por saldo no comprobado mayores a ${AmountThresholdRequiringSoxHmacMxn:N2} MXN requieren firma criptográfica.",
                "STD_AGREEMENT_HMAC_REQUIRED");
        }

        return Result<bool>.Success(true);
    }
}

public class OperationalExpenseVerificationSpecializedPolicy : IOperationalExpenseVerificationPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyCode => "POL-EXP-VERIF-SPEC-Control Interno";
    public string PolicyName => "Política Especializada de Comprobación Fiscal de Gastos y Viáticos";
    public int MaxDaysToVerifyExpense => 3;
    public decimal MaxNonDeductibleCashAllowanceMxn => 350m;
    public decimal AmountThresholdRequiringSoxHmacMxn => 3500m;
    public decimal MaxPayrollAgreementDeductionRatioPercent => 20m;
    public bool RequireXmlUuidForHighwayExpenses => true;

    public Result<bool> ValidateExpenseReceiptVerification(
        string documentType,
        decimal netAmountMxn,
        bool isFiscalDeductible,
        string? cfdiUuid,
        string? authorizationTokenHmac)
    {
        if (netAmountMxn <= 0m)
            return Result<bool>.Failure("El importe neto comprobado debe ser mayor a cero.", "EXP_INVALID_AMOUNT");

        if (documentType == "CFDI_FACTURA" && string.IsNullOrWhiteSpace(cfdiUuid))
        {
            return Result<bool>.Failure(
                "Política especializada: Toda comprobación de tipo CFDI_FACTURA exige folio fiscal UUID SAT válido.",
                "SPEC_UUID_REQUIRED");
        }

        if (!isFiscalDeductible && netAmountMxn > MaxNonDeductibleCashAllowanceMxn)
        {
            return Result<bool>.Failure(
                $"Política especializada: No se permiten comprobantes no deducibles superiores a ${MaxNonDeductibleCashAllowanceMxn:N2} MXN.",
                "SPEC_NON_DEDUCTIBLE_EXCEEDED");
        }

        if (netAmountMxn >= AmountThresholdRequiringSoxHmacMxn && string.IsNullOrWhiteSpace(authorizationTokenHmac))
        {
            return Result<bool>.Failure(
                $"Política especializada: Toda comprobación igual o mayor a ${AmountThresholdRequiringSoxHmacMxn:N2} MXN requiere token de autorización de Contraloría.",
                "SPEC_SOX_HMAC_REQUIRED");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateBalanceToAgreementConversion(
        decimal pendingBalanceMxn,
        int installmentsCount,
        string? authorizationTokenHmac)
    {
        if (pendingBalanceMxn <= 0m)
            return Result<bool>.Failure("El saldo pendiente para convenio debe ser mayor a cero.", "EXP_AGREEMENT_ZERO");

        if (installmentsCount < 1 || installmentsCount > 12)
            return Result<bool>.Failure("Política especializada: Los convenios de saldo de viáticos no pueden exceder 12 parcialidades.", "SPEC_MAX_INSTALLMENTS_EXCEEDED");

        if ((pendingBalanceMxn >= AmountThresholdRequiringSoxHmacMxn || installmentsCount > 6) &&
            string.IsNullOrWhiteSpace(authorizationTokenHmac))
        {
            return Result<bool>.Failure(
                "Política especializada: Convenios mayores a $3,500 MXN o mayores a 6 parcialidades exigen token de autorización de Contraloría.",
                "SPEC_AGREEMENT_SOX_HMAC_REQUIRED");
        }

        return Result<bool>.Success(true);
    }
}
