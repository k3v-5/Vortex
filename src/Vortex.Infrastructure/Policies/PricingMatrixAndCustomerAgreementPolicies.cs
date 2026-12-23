using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPricingMatrixAndCustomerAgreementPolicy : IPricingMatrixAndCustomerAgreementPolicy
{
    public virtual int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public virtual decimal MinimumTargetProfitMarginPercentage => 12.0m;
    public virtual decimal MinimumKmChargeThreshold => 50.0m;
    public virtual decimal MaxUnauthorizedDiscountPercentage => 5.0m;
    public virtual int MaxDefaultCreditDays => 45;
    public virtual decimal DefaultBasePricePerKm => 26.00m;

    public virtual (bool IsValid, string? ErrorMessage) ValidateRateMargin(decimal pricePerKm, decimal driverCostPerKm, decimal expectedMarginPct)
    {
        if (pricePerKm <= 0)
            return (false, "El precio por kilómetro debe ser estrictamente mayor a cero.");

        if (pricePerKm <= driverCostPerKm)
            return (false, "El precio por kilómetro no puede ser menor o igual al costo directo de operador por km.");

        var grossMargin = ((pricePerKm - driverCostPerKm) / pricePerKm) * 100m;
        if (grossMargin < MinimumTargetProfitMarginPercentage)
        {
            return (false, $"El margen bruto estimado ({grossMargin:F2}%) es inferior al mínimo institucional permitido ({MinimumTargetProfitMarginPercentage}%).");
        }

        return (true, null);
    }

    public virtual (bool RequiresDualApproval, string? Justification) EvaluateDiscountAuthorization(decimal requestedDiscountPct, decimal userMaxDiscountPct)
    {
        if (requestedDiscountPct <= 0)
            return (false, null);

        if (requestedDiscountPct > userMaxDiscountPct)
        {
            return (true, $"El descuento solicitado ({requestedDiscountPct}%) excede el límite asignado al ejecutivo ({userMaxDiscountPct}%). Requiere autorización de Gerencia.");
        }

        if (requestedDiscountPct > MaxUnauthorizedDiscountPercentage)
        {
            return (true, $"El descuento ({requestedDiscountPct}%) excede el umbral estándar institucional ({MaxUnauthorizedDiscountPercentage}%).");
        }

        return (false, null);
    }

    public virtual decimal CalculateFuelSurcharge(decimal baseFreightAmount, decimal fuelSurchargePercentage)
    {
        if (baseFreightAmount <= 0 || fuelSurchargePercentage <= 0)
            return 0m;

        return Math.Round(baseFreightAmount * (fuelSurchargePercentage / 100m), 2);
    }

    public virtual decimal CalculateQuoteTotal(decimal distanceKm, decimal pricePerKm, decimal loadingCost, decimal unloadingCost, decimal fuelSurchargePct, decimal discountPct)
    {
        var effectiveKm = Math.Max(distanceKm, MinimumKmChargeThreshold);
        var baseDistanceCost = effectiveKm * pricePerKm;
        var subtotalBeforeExtras = baseDistanceCost + loadingCost + unloadingCost;

        var fuelSurcharge = CalculateFuelSurcharge(subtotalBeforeExtras, fuelSurchargePct);
        var subtotal = subtotalBeforeExtras + fuelSurcharge;

        var discount = subtotal * (Math.Max(0m, discountPct) / 100m);
        var subtotalAfterDiscount = subtotal - discount;

        var iva = subtotalAfterDiscount * 0.16m;
        return Math.Round(subtotalAfterDiscount + iva, 2);
    }
}

public class StrictProfilePricingMatrixAndCustomerAgreementPolicy : DefaultPricingMatrixAndCustomerAgreementPolicy
{
    public override int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public override decimal MinimumTargetProfitMarginPercentage => 18.0m;
    public override decimal MinimumKmChargeThreshold => 100.0m;
    public override decimal MaxUnauthorizedDiscountPercentage => 3.0m;
    public override int MaxDefaultCreditDays => 30;
    public override decimal DefaultBasePricePerKm => 34.50m;

    public override (bool IsValid, string? ErrorMessage) ValidateRateMargin(decimal pricePerKm, decimal driverCostPerKm, decimal expectedMarginPct)
    {
        var baseValidation = base.ValidateRateMargin(pricePerKm, driverCostPerKm, expectedMarginPct);
        if (!baseValidation.IsValid)
            return baseValidation;

        if (pricePerKm < 32.0m)
        {
            return (false, "En operaciones especializadas (Seguridad / Cadena de Frío) la tarifa base no puede ser inferior a $32.00 MXN/km.");
        }

        return (true, null);
    }

    public override (bool RequiresDualApproval, string? Justification) EvaluateDiscountAuthorization(decimal requestedDiscountPct, decimal userMaxDiscountPct)
    {
        if (requestedDiscountPct > 3.0m)
        {
            return (true, "En logística especializada de alto valor, cualquier descuento superior al 3% requiere dictamen dual de Dirección Comercial y Finanzas.");
        }

        return base.EvaluateDiscountAuthorization(requestedDiscountPct, userMaxDiscountPct);
    }
}
