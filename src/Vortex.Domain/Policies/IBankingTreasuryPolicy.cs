using System;
using System.Text.RegularExpressions;
using Vortex.Common.Results;
using Vortex.Common.Security;

namespace Vortex.Domain.Policies;

public interface IBankingTreasuryPolicy
{
    decimal MaxTransferAmountWithoutDualApproval { get; }
    decimal AllowedReconciliationVarianceTolerance { get; }
    bool RequiresStrictBanxicoCepValidation { get; }
    bool RequiresStrictRealtimeSpeiOnly { get; }

    Result<bool> ValidateInternalTransfer(decimal amount, bool dualApprovalGranted);
    Result<bool> ValidateReconciliationBalance(decimal varianceAmount);
    Result<bool> ValidateBeneficiaryClabe(string clabe, string institutionSatCode);
    string GenerateConciliationDigitalSeal(
        string conciliationFolio,
        int accountId,
        string periodCode,
        decimal statementBalance,
        decimal bookBalance,
        int itemsCount,
        string closedByUsername,
        int companyId);
}

public class DefaultBankingTreasuryPolicy : IBankingTreasuryPolicy
{
    public decimal MaxTransferAmountWithoutDualApproval => 250000m;
    public decimal AllowedReconciliationVarianceTolerance => 1.00m; 
    public bool RequiresStrictBanxicoCepValidation => false;
    public bool RequiresStrictRealtimeSpeiOnly => false;

    public Result<bool> ValidateInternalTransfer(decimal amount, bool dualApprovalGranted)
    {
        if (amount <= 0)
        {
            return Result<bool>.Failure("El importe del traspaso debe ser mayor a cero.");
        }

        if (amount > MaxTransferAmountWithoutDualApproval && !dualApprovalGranted)
        {
            return Result<bool>.Failure($"Traspasos mayores a ${MaxTransferAmountWithoutDualApproval:N2} MXN requieren autorización dual en tesorería.");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateReconciliationBalance(decimal varianceAmount)
    {
        var absVariance = Math.Abs(varianceAmount);
        if (absVariance > AllowedReconciliationVarianceTolerance)
        {
            return Result<bool>.Failure($"La conciliación presenta un descuadre de ${absVariance:N2} MXN que excede la tolerancia permitida (${AllowedReconciliationVarianceTolerance:N2} MXN).");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateBeneficiaryClabe(string clabe, string institutionSatCode)
    {
        if (string.IsNullOrWhiteSpace(clabe) || clabe.Length != 18 || !Regex.IsMatch(clabe, @"^\d{18}$"))
        {
            return Result<bool>.Failure("La CLABE interbancaria debe contener exactamente 18 dígitos numéricos.");
        }

        int[] weights = { 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7 };
        int sum = 0;
        for (int i = 0; i < 17; i++)
        {
            int digit = clabe[i] - '0';
            sum += (digit * weights[i]) % 10;
        }

        int calculatedCheckDigit = (10 - (sum % 10)) % 10;
        int actualCheckDigit = clabe[17] - '0';

        if (calculatedCheckDigit != actualCheckDigit)
        {
            return Result<bool>.Failure("El dígito de control de la CLABE interbancaria no es válido según el algoritmo Banxico.");
        }

        return Result<bool>.Success(true);
    }

    public string GenerateConciliationDigitalSeal(
        string conciliationFolio,
        int accountId,
        string periodCode,
        decimal statementBalance,
        decimal bookBalance,
        int itemsCount,
        string closedByUsername,
        int companyId)
    {
        var raw = $"{conciliationFolio}|{accountId}|{periodCode}|{statementBalance:F2}|{bookBalance:F2}|{itemsCount}|{closedByUsername}|{companyId}";
        return SecurityHelper.ComputeSha256Hash(raw);
    }
}

public class StrictProfileBankingTreasuryPolicy : IBankingTreasuryPolicy
{
    public decimal MaxTransferAmountWithoutDualApproval => 50000m;
    public decimal AllowedReconciliationVarianceTolerance => 0.00m; 
    public bool RequiresStrictBanxicoCepValidation => true;
    public bool RequiresStrictRealtimeSpeiOnly => true; 

    public Result<bool> ValidateInternalTransfer(decimal amount, bool dualApprovalGranted)
    {
        if (amount <= 0)
        {
            return Result<bool>.Failure("El importe del traspaso debe ser mayor a cero.");
        }

        if (amount > MaxTransferAmountWithoutDualApproval && !dualApprovalGranted)
        {
            return Result<bool>.Failure($"Todo traspaso superior a ${MaxTransferAmountWithoutDualApproval:N2} MXN exige firma dual mancomunada de Tesorería y Contraloría.");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateReconciliationBalance(decimal varianceAmount)
    {
        if (Math.Abs(varianceAmount) > AllowedReconciliationVarianceTolerance)
        {
            return Result<bool>.Failure($"Política Estricta: Se prohíbe el cierre de conciliación con diferencias monetarias (${varianceAmount:N2} MXN). Todo movimiento debe estar 100% cuadrado.");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateBeneficiaryClabe(string clabe, string institutionSatCode)
    {
        if (string.IsNullOrWhiteSpace(clabe) || clabe.Length != 18 || !Regex.IsMatch(clabe, @"^\d{18}$"))
        {
            return Result<bool>.Failure("La CLABE interbancaria debe contener exactamente 18 dígitos numéricos.");
        }

        if (!string.IsNullOrWhiteSpace(institutionSatCode) && institutionSatCode.Length == 3)
        {
            var clabeBankCode = clabe.Substring(0, 3);
            if (clabeBankCode != institutionSatCode)
            {
                return Result<bool>.Failure($"Los primeros 3 dígitos de la CLABE ({clabeBankCode}) no coinciden con la clave SAT de la institución ({institutionSatCode}).");
            }
        }

        int[] weights = { 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7 };
        int sum = 0;
        for (int i = 0; i < 17; i++)
        {
            int digit = clabe[i] - '0';
            sum += (digit * weights[i]) % 10;
        }

        int calculatedCheckDigit = (10 - (sum % 10)) % 10;
        int actualCheckDigit = clabe[17] - '0';

        if (calculatedCheckDigit != actualCheckDigit)
        {
            return Result<bool>.Failure("El dígito de control de la CLABE interbancaria es inválido.");
        }

        return Result<bool>.Success(true);
    }

    public string GenerateConciliationDigitalSeal(
        string conciliationFolio,
        int accountId,
        string periodCode,
        decimal statementBalance,
        decimal bookBalance,
        int itemsCount,
        string closedByUsername,
        int companyId)
    {
        var raw = $"VTX-CONC-SPEC|{conciliationFolio}|{accountId}|{periodCode}|{statementBalance:F2}|{bookBalance:F2}|{itemsCount}|{closedByUsername}|{companyId}|{DateTime.UtcNow:O}";
        return SecurityHelper.ComputeSha256Hash(raw);
    }
}
