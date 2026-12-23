using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record TollCrossingValidationResult(
    bool IsAllowed,
    string Message,
    string SecurityDigest,
    decimal TollRateDifference
);

public record TollReconciliationEvaluationResult(
    bool CanAutoReconcile,
    string ReconciliationStatus,
    decimal AmountVariance,
    decimal VariancePercentage,
    string DiscrepancyReason
);

public interface ITollBoothAndIavePolicy
{
    string PolicyCode { get; }
    decimal MaxTollRateVariancePercentage { get; }
    int MaxDaysForDisputeFiling { get; }
    bool RequireGpsGeofenceValidation { get; }
    int MaxGpsTimeWindowMinutes { get; }
    bool RequireCfdiValidationBeforeLiquidation { get; }
    bool BlockLiquidationIfUnresolvedDiscrepancy { get; }
    string SecurityHashAlgorithm { get; }

    TollCrossingValidationResult ValidateTollCrossing(IaveTagTransaction transaction, TollBoothMaster? booth, bool hasUnresolvedDispute);
    TollReconciliationEvaluationResult EvaluateTollReconciliation(IaveTagTransaction transaction, decimal invoicedAmount, string? cfdiUuid);
    string GenerateTollSecurityDigest(IaveTagTransaction transaction);
    string GenerateBoothSecurityDigest(TollBoothMaster booth);
}

public class DefaultTollBoothPolicy : ITollBoothAndIavePolicy
{
    public string PolicyCode => "VTX-TOLL-STANDARD";
    public decimal MaxTollRateVariancePercentage => 3.00m; 
    public int MaxDaysForDisputeFiling => 15; 
    public bool RequireGpsGeofenceValidation => false;
    public int MaxGpsTimeWindowMinutes => 30;
    public bool RequireCfdiValidationBeforeLiquidation => false;
    public bool BlockLiquidationIfUnresolvedDiscrepancy => false;
    public string SecurityHashAlgorithm => "SHA256";

    public TollCrossingValidationResult ValidateTollCrossing(IaveTagTransaction transaction, TollBoothMaster? booth, bool hasUnresolvedDispute)
    {
        if (transaction.DebitedAmount <= 0)
        {
            return new TollCrossingValidationResult(false, "El importe debitado por caseta debe ser estrictamente mayor a cero.", string.Empty, 0m);
        }

        if (booth == null)
        {
            return new TollCrossingValidationResult(
                false,
                "Caseta no identificada en el catálogo maestro. Requiere autorización de tráfico.",
                GenerateTollSecurityDigest(transaction),
                0m
            );
        }

        decimal expectedRate = transaction.AxlesDetected switch
        {
            2 => booth.Rate2Axles,
            3 => booth.Rate3Axles,
            4 => booth.Rate4Axles,
            5 => booth.Rate5Axles,
            6 => booth.Rate6Axles,
            7 => booth.Rate7Axles,
            8 => booth.Rate8Axles,
            >= 9 => booth.Rate9Axles,
            _ => booth.Rate5Axles
        };

        decimal difference = 0m;
        if (expectedRate > 0)
        {
            difference = transaction.DebitedAmount - expectedRate;
            decimal diffPercent = Math.Abs(difference) / expectedRate * 100m;

            if (diffPercent > MaxTollRateVariancePercentage && !transaction.IsAuthorized)
            {
                return new TollCrossingValidationResult(
                    false,
                    $"Discrepancia de tarifa detectada ({diffPercent:F2}% excede el margen permitido de {MaxTollRateVariancePercentage}%). Requiere autorización de tráfico.",
                    GenerateTollSecurityDigest(transaction),
                    difference
                );
            }
        }

        return new TollCrossingValidationResult(
            true,
            "Cruce de caseta validado exitosamente bajo política estándar Vortex.",
            GenerateTollSecurityDigest(transaction),
            difference
        );
    }

    public TollReconciliationEvaluationResult EvaluateTollReconciliation(IaveTagTransaction transaction, decimal invoicedAmount, string? cfdiUuid)
    {
        decimal variance = invoicedAmount - transaction.DebitedAmount;
        decimal variancePct = transaction.DebitedAmount > 0 ? (Math.Abs(variance) / transaction.DebitedAmount) * 100m : 0m;

        if (variancePct <= MaxTollRateVariancePercentage)
        {
            return new TollReconciliationEvaluationResult(
                true,
                "AutoReconciled",
                variance,
                variancePct,
                string.Empty
            );
        }

        return new TollReconciliationEvaluationResult(
            false,
            "DiscrepancyPending",
            variance,
            variancePct,
            $"Varianza de importe ({variancePct:F2}%) supera el umbral de tolerancia ({MaxTollRateVariancePercentage}%)."
        );
    }

    public string GenerateTollSecurityDigest(IaveTagTransaction transaction)
    {
        var raw = $"{transaction.CompanyId}|{transaction.TagNumber}|{transaction.VehicleUnitNumber}|{transaction.DebitedAmount:F2}|{transaction.CrossingDateTimeUtc:yyyyMMddHHmmss}|VTX-TOLL-SALT";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public string GenerateBoothSecurityDigest(TollBoothMaster booth)
    {
        var raw = $"{booth.CompanyId}|{booth.BoothCode}|{booth.Name}|{booth.Rate5Axles:F2}|{booth.Rate6Axles:F2}|VTX-BOOTH-SALT";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class StrictProfileTollBoothPolicy : ITollBoothAndIavePolicy
{


    public string PolicyCode => "VTX-TOLL-SPECIALIZED";
    public decimal MaxTollRateVariancePercentage => 0.00m; 
    public int MaxDaysForDisputeFiling => 5; 
    public bool RequireGpsGeofenceValidation => true;
    public int MaxGpsTimeWindowMinutes => 5; 
    public bool RequireCfdiValidationBeforeLiquidation => true; 
    public bool BlockLiquidationIfUnresolvedDiscrepancy => true;
    public string SecurityHashAlgorithm => "SHA256";

    public TollCrossingValidationResult ValidateTollCrossing(IaveTagTransaction transaction, TollBoothMaster? booth, bool hasUnresolvedDispute)
    {
        if (transaction.DebitedAmount <= 0)
        {
            return new TollCrossingValidationResult(false, "El importe de peaje debe ser estrictamente positivo.", string.Empty, 0m);
        }

        if (string.IsNullOrWhiteSpace(transaction.VehicleUnitNumber))
        {
            return new TollCrossingValidationResult(false, "Unidad económica obligatoria vinculada a la tarjeta de telepeaje.", string.Empty, 0m);
        }

        if (hasUnresolvedDispute)
        {
            return new TollCrossingValidationResult(false, "La transacción se encuentra bloqueada por controversia/aclaración no resuelta.", string.Empty, 0m);
        }

        if (booth == null)
        {
            return new TollCrossingValidationResult(
                false,
                "Caseta no registrada en el catálogo maestro oficial.",
                GenerateTollSecurityDigest(transaction),
                0m
            );
        }

        decimal expectedRate = transaction.AxlesDetected switch
        {
            2 => booth.Rate2Axles,
            3 => booth.Rate3Axles,
            4 => booth.Rate4Axles,
            5 => booth.Rate5Axles,
            6 => booth.Rate6Axles,
            7 => booth.Rate7Axles,
            8 => booth.Rate8Axles,
            >= 9 => booth.Rate9Axles,
            _ => booth.Rate5Axles
        };

        decimal difference = 0m;
        if (expectedRate > 0)
        {
            difference = transaction.DebitedAmount - expectedRate;
            if (difference != 0m && !transaction.IsAuthorized)
            {
                return new TollCrossingValidationResult(
                    false,
                    $"Discrepancia tarifaria exacta detectada (Esperado: ${expectedRate:F2}, Debitado: ${transaction.DebitedAmount:F2}). Tolerancia $0.00 MXN.",
                    GenerateTollSecurityDigest(transaction),
                    difference
                );
            }
        }

        return new TollCrossingValidationResult(
            true,
            "Cruce de caseta certificado bajo estándar especializado.",
            GenerateTollSecurityDigest(transaction),
            difference
        );
    }

    public TollReconciliationEvaluationResult EvaluateTollReconciliation(IaveTagTransaction transaction, decimal invoicedAmount, string? cfdiUuid)
    {
        if (RequireCfdiValidationBeforeLiquidation && string.IsNullOrWhiteSpace(cfdiUuid))
        {
            return new TollReconciliationEvaluationResult(
                false,
                "FlaggedForDispute",
                invoicedAmount - transaction.DebitedAmount,
                100m,
                "Se requiere UUID SAT de comprobante CFDI 4.0 para acreditar la conciliación fiscal."
            );
        }

        decimal variance = invoicedAmount - transaction.DebitedAmount;
        if (Math.Abs(variance) > 0.01m)
        {
            return new TollReconciliationEvaluationResult(
                false,
                "DiscrepancyPending",
                variance,
                transaction.DebitedAmount > 0 ? (Math.Abs(variance) / transaction.DebitedAmount) * 100m : 0m,
                $"Varianza financiera de ${variance:F2} no permitida bajo política de cero tolerancia."
            );
        }

        return new TollReconciliationEvaluationResult(
            true,
            "AutoReconciled",
            0m,
            0m,
            string.Empty
        );
    }

    public string GenerateTollSecurityDigest(IaveTagTransaction transaction)
    {
        var raw = $"{transaction.CompanyId}|{transaction.TagNumber}|{transaction.VehicleUnitNumber}|{transaction.DebitedAmount:F2}|{transaction.CrossingDateTimeUtc:yyyyMMddHHmmss}|VTX-SPEC-TOLL";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public string GenerateBoothSecurityDigest(TollBoothMaster booth)
    {
        var raw = $"{booth.CompanyId}|{booth.BoothCode}|{booth.Name}|{booth.Rate5Axles:F2}|{booth.Rate6Axles:F2}|VTX-SPEC-BOOTH";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
