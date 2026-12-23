using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record FuelVoucherValidationResult(
    bool IsAllowed,
    string Message,
    string SecurityDigest,
    decimal EstimatedYieldKmPerLiter
);

public record DispensationReconciliationResult(
    bool CanAutoReconcile,
    string ReconciliationStatus,
    decimal VolumeVariancePercentage,
    decimal AmountVariance,
    string DiscrepancyReason
);

public interface IFuelCardAndDieselVoucherPolicy
{
    string PolicyCode { get; }
    decimal MaxLitersWithoutPriorAuthorization { get; }
    (decimal MinYield, decimal MaxYield) AcceptableYieldKmPerLiterRange { get; }
    decimal MaxVolumeVariancePercentageForAutoReconciliation { get; }
    bool RequirePriorAuthorizationForReeferFuel { get; }
    bool EnforceStrictOdometerValidation { get; }
    bool BlockNewVouchersIfUnresolvedDiscrepanciesExist { get; }
    string SecurityHashAlgorithm { get; }

    FuelVoucherValidationResult ValidateFuelVoucher(ElectronicDieselVoucher voucher, bool hasUnresolvedDiscrepancies);
    DispensationReconciliationResult EvaluateDispensationReconciliation(ElectronicDieselVoucher voucher, decimal invoicedLiters, decimal invoicedAmount);
    string GenerateFuelSecurityDigest(ElectronicDieselVoucher voucher);
    string GenerateCardSecurityToken(ElectronicFuelCard card);
}

public class DefaultFuelCardAndDieselVoucherPolicy : IFuelCardAndDieselVoucherPolicy
{
    public string PolicyCode { get; set; } = "VTX-FUEL-STANDARD";
    public decimal MaxLitersWithoutPriorAuthorization { get; set; } = 1200.00m;
    public (decimal MinYield, decimal MaxYield) AcceptableYieldKmPerLiterRange { get; set; } = (1.80m, 3.50m);
    public decimal MaxVolumeVariancePercentageForAutoReconciliation { get; set; } = 2.00m;
    public bool RequirePriorAuthorizationForReeferFuel { get; set; } = false;
    public bool EnforceStrictOdometerValidation { get; set; } = false;
    public bool BlockNewVouchersIfUnresolvedDiscrepanciesExist { get; set; } = false;
    public string SecurityHashAlgorithm { get; set; } = "SHA256";

    public FuelVoucherValidationResult ValidateFuelVoucher(ElectronicDieselVoucher voucher, bool hasUnresolvedDiscrepancies)
    {
        if (voucher == null)
            return new FuelVoucherValidationResult(false, "El vale de combustible no puede ser nulo.", string.Empty, 0m);

        if (voucher.AuthorizedLiters <= 0)
            return new FuelVoucherValidationResult(false, "El volumen de combustible autorizado debe ser mayor a 0 litros.", string.Empty, 0m);

        if (voucher.AuthorizedLiters > MaxLitersWithoutPriorAuthorization && string.IsNullOrWhiteSpace(voucher.AuthorizationToken))
            return new FuelVoucherValidationResult(false, $"Volumen ({voucher.AuthorizedLiters:N2} L) excede el límite operativo de {MaxLitersWithoutPriorAuthorization:N2} L sin token de autorización corporativa.", string.Empty, 0m);

        decimal yield = 0m;
        if (voucher.CurrentOdometerKm > voucher.PreviousOdometerKm && voucher.AuthorizedLiters > 0)
        {
            decimal distanceKm = voucher.CurrentOdometerKm - voucher.PreviousOdometerKm;
            yield = Math.Round(distanceKm / voucher.AuthorizedLiters, 2);

            if (yield < AcceptableYieldKmPerLiterRange.MinYield)
            {
                if (yield < 1.20m)
                    return new FuelVoucherValidationResult(false, $"Rendimiento crítico de {yield:N2} km/L por debajo del piso absoluto (1.20 km/L). Posible error de odómetro o consumo anómalo.", string.Empty, yield);
            }
        }

        string digest = GenerateFuelSecurityDigest(voucher);
        return new FuelVoucherValidationResult(true, "Vale de diesel autorizado bajo política estándar.", digest, yield);
    }

    public DispensationReconciliationResult EvaluateDispensationReconciliation(ElectronicDieselVoucher voucher, decimal invoicedLiters, decimal invoicedAmount)
    {
        if (voucher == null)
            return new DispensationReconciliationResult(false, "RECHAZADO", 0m, 0m, "Vale de combustible inválido.");

        decimal volumeDiff = invoicedLiters - voucher.DispatchedLiters;
        decimal volumeVariancePct = voucher.DispatchedLiters > 0 ? Math.Abs(Math.Round((volumeDiff / voucher.DispatchedLiters) * 100m, 2)) : 0m;
        decimal amountVariance = invoicedAmount - voucher.TotalAmount;

        if (volumeVariancePct <= MaxVolumeVariancePercentageForAutoReconciliation)
        {
            return new DispensationReconciliationResult(true, "CONCILIADO", volumeVariancePct, amountVariance, "Conciliación automática exitosa dentro del umbral del 2.0%.");
        }

        if (volumeDiff > 0)
        {
            return new DispensationReconciliationResult(false, "DISCREPANCIA_VOLUMEN", volumeVariancePct, amountVariance, $"Exceso de facturación: {volumeDiff:N2} L ({volumeVariancePct:N2}% de varianza).");
        }

        return new DispensationReconciliationResult(false, "DISCREPANCIA_PRECIO", volumeVariancePct, amountVariance, $"Diferencia financiera de ${amountVariance:N2} MXN en despacho de combustible.");
    }

    public string GenerateFuelSecurityDigest(ElectronicDieselVoucher voucher)
    {
        string raw = $"VTX-FUEL|{voucher.CompanyId}|{voucher.Folio}|{voucher.OperatorName}|{voucher.TractorUnitCode}|{voucher.AuthorizedLiters:F2}|{voucher.TotalAmount:F2}|{voucher.VoucherDateUtc:yyyyMMddHHmmss}";
        using var sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash);
    }

    public string GenerateCardSecurityToken(ElectronicFuelCard card)
    {
        string raw = $"VTX-CARD|{card.CompanyId}|{card.CardNumber}|{card.CardProvider}|{card.CreditLimit:F2}|{card.CreatedAtUtc:yyyyMMddHHmmss}";
        using var sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash);
    }
}

public class StrictProfileFuelCardAndDieselVoucherPolicy : IFuelCardAndDieselVoucherPolicy
{
    public string PolicyCode { get; set; } = "VTX-FUEL-SPECIALIZED";
    public decimal MaxLitersWithoutPriorAuthorization { get; set; } = 800.00m;
    public (decimal MinYield, decimal MaxYield) AcceptableYieldKmPerLiterRange { get; set; } = (2.10m, 3.10m);
    public decimal MaxVolumeVariancePercentageForAutoReconciliation { get; set; } = 0.50m;
    public bool RequirePriorAuthorizationForReeferFuel { get; set; } = true;
    public bool EnforceStrictOdometerValidation { get; set; } = true;
    public bool BlockNewVouchersIfUnresolvedDiscrepanciesExist { get; set; } = true;
    public string SecurityHashAlgorithm { get; set; } = "HMACSHA256";

    public string SecuritySecret { get; set; } = "FUEL_VOUCHER_SECURITY_KEY";

    public FuelVoucherValidationResult ValidateFuelVoucher(ElectronicDieselVoucher voucher, bool hasUnresolvedDiscrepancies)
    {
        if (voucher == null)
            return new FuelVoucherValidationResult(false, "El vale de combustible no puede ser nulo.", string.Empty, 0m);

        if (BlockNewVouchersIfUnresolvedDiscrepanciesExist && hasUnresolvedDiscrepancies)
            return new FuelVoucherValidationResult(false, "Operación bloqueada: La unidad u operador tiene discrepancias de combustible pendientes de conciliar.", string.Empty, 0m);

        if (voucher.AuthorizedLiters <= 0)
            return new FuelVoucherValidationResult(false, "El litraje solicitado debe ser mayor a cero.", string.Empty, 0m);

        if (voucher.AuthorizedLiters > MaxLitersWithoutPriorAuthorization && string.IsNullOrWhiteSpace(voucher.AuthorizationToken))
            return new FuelVoucherValidationResult(false, $"Volumen superior al umbral de seguridad ({MaxLitersWithoutPriorAuthorization:N2} L). Requiere autorización gerencial.", string.Empty, 0m);

        if (RequirePriorAuthorizationForReeferFuel && voucher.VoucherType == "TERMO_REEFER" && string.IsNullOrWhiteSpace(voucher.ReeferUnitCode))
            return new FuelVoucherValidationResult(false, "Para vales de combustible de Termo / Reefer es obligatorio registrar el código de remolque refrigerado.", string.Empty, 0m);

        if (EnforceStrictOdometerValidation && voucher.CurrentOdometerKm <= voucher.PreviousOdometerKm)
            return new FuelVoucherValidationResult(false, $"Lectura de odómetro inválida ({voucher.CurrentOdometerKm} km <= {voucher.PreviousOdometerKm} km). No se permite retroceso de odómetro.", string.Empty, 0m);

        decimal yield = 0m;
        if (voucher.CurrentOdometerKm > voucher.PreviousOdometerKm && voucher.AuthorizedLiters > 0)
        {
            decimal distanceKm = voucher.CurrentOdometerKm - voucher.PreviousOdometerKm;
            yield = Math.Round(distanceKm / voucher.AuthorizedLiters, 2);

            if (yield < AcceptableYieldKmPerLiterRange.MinYield || yield > AcceptableYieldKmPerLiterRange.MaxYield)
            {
                return new FuelVoucherValidationResult(false, $"Rendimiento estimado de {yield:N2} km/L fuera del rango admisible ({AcceptableYieldKmPerLiterRange.MinYield:N2} - {AcceptableYieldKmPerLiterRange.MaxYield:N2} km/L).", string.Empty, yield);
            }
        }

        string digest = GenerateFuelSecurityDigest(voucher);
        return new FuelVoucherValidationResult(true, "Vale de diesel certificado bajo protocolo de seguridad.", digest, yield);
    }

    public DispensationReconciliationResult EvaluateDispensationReconciliation(ElectronicDieselVoucher voucher, decimal invoicedLiters, decimal invoicedAmount)
    {
        if (voucher == null)
            return new DispensationReconciliationResult(false, "RECHAZADO", 0m, 0m, "Vale de combustible inválido.");

        decimal volumeDiff = invoicedLiters - voucher.DispatchedLiters;
        decimal volumeVariancePct = voucher.DispatchedLiters > 0 ? Math.Abs(Math.Round((volumeDiff / voucher.DispatchedLiters) * 100m, 2)) : 0m;
        decimal amountVariance = invoicedAmount - voucher.TotalAmount;

        if (volumeVariancePct <= MaxVolumeVariancePercentageForAutoReconciliation && Math.Abs(amountVariance) <= 5.00m)
        {
            return new DispensationReconciliationResult(true, "CONCILIADO", volumeVariancePct, amountVariance, "Conciliación exitosa: Varianza volumétrica dentro de tolerancia estricta (<= 0.5%).");
        }

        if (volumeVariancePct > MaxVolumeVariancePercentageForAutoReconciliation)
        {
            return new DispensationReconciliationResult(false, "DISCREPANCIA_VOLUMEN", volumeVariancePct, amountVariance, $"Varianza del {volumeVariancePct:N2}% supera el límite permitido de {MaxVolumeVariancePercentageForAutoReconciliation:N2}%. Posible ordeña o error de dispensador.");
        }

        return new DispensationReconciliationResult(false, "DISCREPANCIA_PRECIO", volumeVariancePct, amountVariance, $"Discrepancia en precio unitario o monto facturado (${amountVariance:N2} MXN).");
    }

    public string GenerateFuelSecurityDigest(ElectronicDieselVoucher voucher)
    {
        var key = string.IsNullOrWhiteSpace(SecuritySecret) ? "FUEL_VOUCHER_SECURITY_KEY" : SecuritySecret;
        string raw = $"SECURE-FUEL|{voucher.CompanyId}|{voucher.Folio}|{voucher.OperatorName}|{voucher.TractorUnitCode}|{voucher.AuthorizedLiters:F2}|{voucher.TotalAmount:F2}|{voucher.CurrentOdometerKm:F0}|{voucher.VoucherDateUtc:yyyyMMddHHmmss}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash);
    }

    public string GenerateCardSecurityToken(ElectronicFuelCard card)
    {
        var key = string.IsNullOrWhiteSpace(SecuritySecret) ? "FUEL_VOUCHER_SECURITY_KEY" : SecuritySecret;
        string raw = $"SECURE-CARD|{card.CompanyId}|{card.CardNumber}|{card.CardProvider}|{card.CreditLimit:F2}|{card.DedicatedAccountName}|{card.CreatedAtUtc:yyyyMMddHHmmss}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash);
    }
}
