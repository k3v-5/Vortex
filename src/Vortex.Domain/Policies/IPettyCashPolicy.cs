using System;

namespace Vortex.Domain.Policies;

public interface IPettyCashPolicy
{
    decimal MaxAmountWithoutCfdi { get; }
    decimal ReplenishmentThresholdPercentage { get; }
    int MaxDaysToSettleProvisionalVoucher { get; }
    decimal MaxAllowedDiscrepancyInAudit { get; }
    bool RequiresDualAuthorizationForReplenishment { get; }
    bool RequiresCfdiVerificationOnline { get; }

    (bool IsAllowed, string? ErrorMessage) ValidateExpense(decimal amount, bool hasCfdi, string? categoryName);
    (bool ShouldReplenish, decimal SuggestedAmount) EvaluateReplenishmentNeed(decimal limitAmount, decimal currentBalance);
    (bool IsCompliant, string ResultVerdict) EvaluateAuditResult(decimal difference);
}

public class DefaultPettyCashPolicy : IPettyCashPolicy
{
    public decimal MaxAmountWithoutCfdi => 2000m;
    public decimal ReplenishmentThresholdPercentage => 0.30m;
    public int MaxDaysToSettleProvisionalVoucher => 5;
    public decimal MaxAllowedDiscrepancyInAudit => 50.00m;
    public bool RequiresDualAuthorizationForReplenishment => false;
    public bool RequiresCfdiVerificationOnline => false;

    public (bool IsAllowed, string? ErrorMessage) ValidateExpense(decimal amount, bool hasCfdi, string? categoryName)
    {
        if (amount <= 0)
        {
            return (false, "El importe del gasto de caja chica debe ser mayor a cero.");
        }

        if (!hasCfdi && amount > MaxAmountWithoutCfdi)
        {
            return (false, $"Para gastos superiores a ${MaxAmountWithoutCfdi:N2} MXN es obligatorio comprobante fiscal digital CFDI con UUID SAT.");
        }

        return (true, null);
    }

    public (bool ShouldReplenish, decimal SuggestedAmount) EvaluateReplenishmentNeed(decimal limitAmount, decimal currentBalance)
    {
        var threshold = limitAmount * ReplenishmentThresholdPercentage;
        var shouldReplenish = currentBalance <= threshold;
        var suggestedAmount = Math.Max(0m, limitAmount - currentBalance);
        return (shouldReplenish, suggestedAmount);
    }

    public (bool IsCompliant, string ResultVerdict) EvaluateAuditResult(decimal difference)
    {
        var absDiff = Math.Abs(difference);
        if (absDiff <= MaxAllowedDiscrepancyInAudit)
        {
            return (true, difference == 0 ? "CUADRADA" : (difference > 0 ? "SOBRANTE_TOLERABLE" : "FALTANTE_TOLERABLE"));
        }

        return (false, difference > 0 ? "SOBRANTE_EXCESIVO" : "FALTANTE_CRITICO");
    }
}

public class StrictProfilePettyCashPolicy : IPettyCashPolicy
{
    public decimal MaxAmountWithoutCfdi => 500m;
    public decimal ReplenishmentThresholdPercentage => 0.50m;
    public int MaxDaysToSettleProvisionalVoucher => 2;
    public decimal MaxAllowedDiscrepancyInAudit => 0.00m;
    public bool RequiresDualAuthorizationForReplenishment => true;
    public bool RequiresCfdiVerificationOnline => true;

    public (bool IsAllowed, string? ErrorMessage) ValidateExpense(decimal amount, bool hasCfdi, string? categoryName)
    {
        if (amount <= 0)
        {
            return (false, "El importe del gasto debe ser estrictamente positivo.");
        }

        if (!hasCfdi && amount > MaxAmountWithoutCfdi)
        {
            return (false, $"[Control Interno/Seguridad] Todo gasto superior a ${MaxAmountWithoutCfdi:N2} MXN exige factura electrónica CFDI 4.0 validada.");
        }

        return (true, null);
    }

    public (bool ShouldReplenish, decimal SuggestedAmount) EvaluateReplenishmentNeed(decimal limitAmount, decimal currentBalance)
    {
        var threshold = limitAmount * ReplenishmentThresholdPercentage;
        var shouldReplenish = currentBalance <= threshold;
        var suggestedAmount = Math.Max(0m, limitAmount - currentBalance);
        return (shouldReplenish, suggestedAmount);
    }

    public (bool IsCompliant, string ResultVerdict) EvaluateAuditResult(decimal difference)
    {
        if (difference == 0m)
        {
            return (true, "CUADRADA");
        }

        return (false, difference > 0 ? "SOBRANTE_NO_PERMITIDO" : "FALTANTE_REVISION_CONTRALORIA");
    }
}
