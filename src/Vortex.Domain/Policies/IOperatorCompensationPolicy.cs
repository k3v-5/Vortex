using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IOperatorCompensationPolicy
{
    string PolicyName { get; }

    decimal CalculateTripCompensation(
        OperatorWageMatrixRule rule,
        decimal loadedKm,
        decimal emptyKm,
        bool isHazMat,
        bool isFullDouble,
        bool isBorderTransfer,
        bool isPrimaryOperator);

    (bool IsAllowed, string? BlockReason) ValidateDebtHoldForDispatch(
        decimal totalRemainingDebt,
        bool isRestructured);

    (bool IsValid, string? ValidationError) ValidateSuaMovement(
        OperatorSuaAffiliationMovement movement);

    string GenerateCompensationAuditDigest(
        int employeeId,
        decimal amount,
        string operationType,
        string secretKey);
}

public class OperatorCompensationDefaultPolicy : IOperatorCompensationPolicy
{
    public string PolicyName => "VORTEX_OPERATOR_COMPENSATION_STANDARD";

    public decimal CalculateTripCompensation(
        OperatorWageMatrixRule rule,
        decimal loadedKm,
        decimal emptyKm,
        bool isHazMat,
        bool isFullDouble,
        bool isBorderTransfer,
        bool isPrimaryOperator)
    {
        decimal rateKmLoaded = isPrimaryOperator ? rule.LoadedRatePerKmPrimaryOperator : rule.LoadedRatePerKmSecondaryOperator;
        decimal rateKmEmpty = isPrimaryOperator ? rule.EmptyRatePerKmPrimaryOperator : rule.EmptyRatePerKmSecondaryOperator;

        decimal subtotalKm = (loadedKm * rateKmLoaded) + (emptyKm * rateKmEmpty);

        if (isHazMat)
        {
            subtotalKm += (loadedKm * rule.HazMatLoadedSurchargePerKm);
        }

        if (isFullDouble)
        {
            subtotalKm += ((loadedKm + emptyKm) * rule.FullDoubleTrailerSurchargePerKm);
        }

        if (isBorderTransfer)
        {
            subtotalKm += rule.BorderTransferFixedBonus;
        }

        return Math.Round(subtotalKm, 2);
    }

    public (bool IsAllowed, string? BlockReason) ValidateDebtHoldForDispatch(
        decimal totalRemainingDebt,
        bool isRestructured)
    {
        if (totalRemainingDebt > 5000.00m && !isRestructured)
        {
            return (false, $"El operador presenta un saldo deudor acumulado de ${totalRemainingDebt:N2} MXN que excede el límite de tolerancia de $5,000.00 MXN sin reestructuración.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ValidationError) ValidateSuaMovement(
        OperatorSuaAffiliationMovement movement)
    {
        if (movement.EmployeeId <= 0)
            return (false, "Identificador de empleado inválido.");

        if (movement.NewContributionWageSbc <= 0)
            return (false, "El nuevo Salario Base de Cotización (SBC) debe ser estrictamente mayor a 0.");

        return (true, null);
    }

    public string GenerateCompensationAuditDigest(
        int employeeId,
        decimal amount,
        string operationType,
        string secretKey)
    {
        string raw = $"{PolicyName}:{employeeId}:{amount:F2}:{operationType}:{secretKey}";
        using var sha = SHA256.Create();
        byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class OperatorCompensationStrictPolicy : IOperatorCompensationPolicy
{
    public string PolicyName => "VORTEX_OPERATOR_COMPENSATION_SPECIALIZED";

    public decimal CalculateTripCompensation(
        OperatorWageMatrixRule rule,
        decimal loadedKm,
        decimal emptyKm,
        bool isHazMat,
        bool isFullDouble,
        bool isBorderTransfer,
        bool isPrimaryOperator)
    {
        decimal rateKmLoaded = isPrimaryOperator ? rule.LoadedRatePerKmPrimaryOperator : rule.LoadedRatePerKmSecondaryOperator;
        decimal rateKmEmpty = isPrimaryOperator ? rule.EmptyRatePerKmPrimaryOperator : rule.EmptyRatePerKmSecondaryOperator;

        decimal subtotalKm = (loadedKm * rateKmLoaded) + (emptyKm * rateKmEmpty);

        if (isHazMat)
        {
            subtotalKm += (loadedKm * (rule.HazMatLoadedSurchargePerKm > 0 ? rule.HazMatLoadedSurchargePerKm : 0.85m));
        }

        if (isFullDouble)
        {
            subtotalKm += ((loadedKm + emptyKm) * (rule.FullDoubleTrailerSurchargePerKm > 0 ? rule.FullDoubleTrailerSurchargePerKm : 0.60m));
        }

        if (isBorderTransfer)
        {
            subtotalKm += (rule.BorderTransferFixedBonus > 0 ? rule.BorderTransferFixedBonus : 1200.00m);
        }

        return Math.Round(subtotalKm, 2);
    }

    public (bool IsAllowed, string? BlockReason) ValidateDebtHoldForDispatch(
        decimal totalRemainingDebt,
        bool isRestructured)
    {
        if (totalRemainingDebt > 0.00m && !isRestructured)
        {
            return (false, $"El colaborador mantiene un adeudo activo de ${totalRemainingDebt:N2} MXN no reestructurado.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ValidationError) ValidateSuaMovement(
        OperatorSuaAffiliationMovement movement)
    {
        if (movement.EmployeeId <= 0)
            return (false, "Identificador de empleado inválido.");

        if (string.IsNullOrWhiteSpace(movement.Curp) || movement.Curp.Length != 18)
            return (false, "CURP inválida para movimiento IDSE/SUA.");

        if (string.IsNullOrWhiteSpace(movement.SocialSecurityNumber) || movement.SocialSecurityNumber.Length != 11)
            return (false, "NSS debe contener exactamente 11 dígitos numéricos.");

        if (movement.NewContributionWageSbc <= 0)
            return (false, "El nuevo Salario Base de Cotización (SBC) debe ser mayor a cero.");

        return (true, null);
    }

    public string GenerateCompensationAuditDigest(
        int employeeId,
        decimal amount,
        string operationType,
        string secretKey)
    {
        string raw = $"{PolicyName}:{employeeId}:{amount:F2}:{operationType}";
        byte[] keyBytes = Encoding.UTF8.GetBytes(string.IsNullOrEmpty(secretKey) ? "VORTEX_COMPENSATION_AUDIT_KEY" : secretKey);
        using var hmac = new HMACSHA256(keyBytes);
        byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
