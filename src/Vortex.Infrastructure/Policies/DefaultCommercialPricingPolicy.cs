using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCommercialPricingPolicy : ICommercialPricingPolicy
{
    private readonly IServiceProvider? _serviceProvider;

    public DefaultCommercialPricingPolicy(IServiceProvider? serviceProvider = null)
    {
        _serviceProvider = serviceProvider;
    }

    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "DefaultCommercialPricingPolicy (Tarifa Estándar Nacional MXN)";

    private IReadOnlyDictionary<string, string> LoadMap() => TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);

    public decimal GetDefaultHourlyLayoverRate() =>
        TenantPolicyConfigReader.GetDecimal(LoadMap(), 450.00m, "Pricing.HourlyLayoverRateMxn", "Commercial.HourlyLayoverRateMxn");

    public int GetFreeGraceHours() =>
        TenantPolicyConfigReader.GetInt(LoadMap(), 4, "Pricing.FreeGraceHours", "Commercial.FreeGraceHours");

    public decimal GetBaseDieselReferencePrice() =>
        TenantPolicyConfigReader.GetDecimal(LoadMap(), 24.00m, "Pricing.BaseDieselPrice", "Commercial.BaseDieselPrice");

    public decimal GetArmedEscortSurcharge(string corridorOrRoute, bool isHighRiskCorridor) =>
        TenantPolicyConfigReader.GetDecimal(LoadMap(), 2500.00m, "Pricing.ArmedEscortRateMxn", "Commercial.ArmedEscortRateMxn");

    public FuelSurchargeCalculationResult CalculateFuelSurcharge(decimal currentDieselPrice, decimal baseDieselPrice)
    {
        var map = LoadMap();
        var defaultBase = TenantPolicyConfigReader.GetDecimal(map, 24.00m, "Pricing.BaseDieselPrice", "Commercial.BaseDieselPrice");
        var step = TenantPolicyConfigReader.GetDecimal(map, 0.80m, "Pricing.FscPercentageStep", "Commercial.FscPercentageStep");

        var effectiveBase = baseDieselPrice > 0 ? baseDieselPrice : defaultBase;
        var priceDelta = currentDieselPrice - effectiveBase;
        var surchargePercentage = priceDelta > 0 ? Math.Round(priceDelta * step, 2) : 0.00m;

        var description = priceDelta > 0
            ? $"Recargo FSC Mensual: +{surchargePercentage}% por diferencial de ${priceDelta:F2} MXN sobre diésel base ${effectiveBase:F2}"
            : $"Diésel vigente (${currentDieselPrice:F2}) en rango contratado base (${effectiveBase:F2}). FSC 0.0%";

        return new FuelSurchargeCalculationResult(effectiveBase, currentDieselPrice, priceDelta, surchargePercentage, "MENSUAL", description);
    }

    public LayoverCalculationResult CalculateLayoverCharge(int layoverHours, decimal customHourlyRate = 0)
    {
        var map = LoadMap();
        var graceHours = TenantPolicyConfigReader.GetInt(map, 4, "Pricing.FreeGraceHours", "Commercial.FreeGraceHours");
        var defaultRate = TenantPolicyConfigReader.GetDecimal(map, 450.00m, "Pricing.HourlyLayoverRateMxn", "Commercial.HourlyLayoverRateMxn");

        var rate = customHourlyRate > 0 ? customHourlyRate : defaultRate;
        var billableHours = Math.Max(0, layoverHours - graceHours);
        var totalAmount = Math.Round(billableHours * rate, 2);

        var notes = billableHours > 0
            ? $"Estadía de {layoverHours} hrs: {graceHours} hrs de cortesía libres, {billableHours} hrs cobrables a ${rate:F2}/hr = ${totalAmount:F2}"
            : $"Estadía dentro de las {graceHours} hrs de cortesía contractual. Costo $0.00";

        return new LayoverCalculationResult(layoverHours, graceHours, billableHours, rate, totalAmount, notes);
    }

    public MarginAuthorizationResult ValidateRateAuthorization(decimal profitMarginPercentage)
    {
        var minMargin = MinimumTargetMarginPercent;
        var isAuthorized = profitMarginPercentage >= minMargin;
        var reason = isAuthorized
            ? $"Margen proyectado de {profitMarginPercentage:F2}% cumple con la política comercial mínima ({minMargin:F2}%)."
            : $"Margen proyectado de {profitMarginPercentage:F2}% es inferior al umbral mínimo del {minMargin:F2}%. Requiere autorización expresa de Gerencia de Pricing.";

        return new MarginAuthorizationResult(isAuthorized, !isAuthorized, minMargin, profitMarginPercentage, reason);
    }

    public FreightQuotationResult CalculateQuotation(CommercialQuotationRequest request)
    {
        var map = LoadMap();
        var vatRate = TenantPolicyConfigReader.GetRate(map, 0.16m, "Pricing.VatRate", "Tax.VatRate", "Fiscal.VatRate");
        var vatWithholdingRate = TenantPolicyConfigReader.GetRate(map, 0.04m, "Pricing.VatWithholdingRate", "Tax.FreightVatRetentionRate");
        var escortRate = TenantPolicyConfigReader.GetDecimal(map, 2500.00m, "Pricing.ArmedEscortRateMxn", "Commercial.ArmedEscortRateMxn");
        var minMargin = TenantPolicyConfigReader.GetDecimal(map, 15.00m, "Pricing.MinimumProfitMarginPercent", "Commercial.MinimumProfitMarginPercent");

        var baseRate = request.BaseFreightRate;
        var tollsBillable = request.TollsIncludedInBaseRate ? 0.00m : request.TollsAmount;
        var fscResult = CalculateFuelSurcharge(request.CurrentDieselPrice, request.BaseDieselPrice);
        var fscAmount = Math.Round(baseRate * (fscResult.SurchargePercentage / 100.0m), 2);
        var layoverResult = CalculateLayoverCharge(request.LayoverHours);
        var armedEscortCharge = request.RequiresArmedEscort ? escortRate : 0.00m;

        var subtotal = baseRate + tollsBillable + fscAmount + layoverResult.TotalLayoverCharge + armedEscortCharge + request.AdditionalAccessorials;
        var vatAmount = Math.Round(subtotal * vatRate, 2);
        var vatWithholdingAmount = Math.Round(subtotal * vatWithholdingRate, 2);
        var total = subtotal + vatAmount - vatWithholdingAmount;

        var operatingCost = request.EstimatedOperatingCost > 0 ? request.EstimatedOperatingCost : Math.Round(baseRate * 0.75m, 2);
        var profitAmount = subtotal - operatingCost;
        var profitMargin = subtotal > 0 ? Math.Round((profitAmount / subtotal) * 100.0m, 2) : 0.00m;
        var authValidation = ValidateRateAuthorization(profitMargin);

        return new FreightQuotationResult(
            baseRate, request.Currency, request.DistanceKm, request.VehicleConfiguration,
            request.TollsAmount, request.TollsIncludedInBaseRate, tollsBillable,
            fscResult.SurchargePercentage, fscAmount,
            request.LayoverHours, layoverResult.FreeGraceHours, layoverResult.BillableHours, layoverResult.HourlyRate, layoverResult.TotalLayoverCharge,
            armedEscortCharge, false, request.AdditionalAccessorials,
            subtotal, vatRate, vatAmount, vatWithholdingRate, vatWithholdingAmount, total,
            operatingCost, profitMargin, minMargin,
            authValidation.RequiresSpecialApproval,
            authValidation.IsAuthorized ? "AUTORIZADA_AUTOMATICA" : "PENDIENTE_AUTORIZACION_GERENCIA",
            PolicyName, $"Cotización calculada bajo política nacional estándar. {authValidation.Reason}");
    }

    public decimal MinimumTargetMarginPercent => TenantPolicyConfigReader.GetDecimal(LoadMap(), 15.0m, "Pricing.MinimumProfitMarginPercent", "Commercial.MinimumProfitMarginPercent");
    public int DefaultQuotationValidityDays => TenantPolicyConfigReader.GetInt(LoadMap(), 30, "Pricing.QuotationValidityDays", "Commercial.QuotationValidityDays");
    public bool RequiresDualApprovalForLowMargin => TenantPolicyConfigReader.GetBool(LoadMap(), false, "Pricing.RequiresDualApprovalForLowMargin");
    public decimal HazmatSurchargePercent => TenantPolicyConfigReader.GetDecimal(LoadMap(), 10.0m, "Pricing.HazmatSurchargePercent");
    public decimal ReeferSurchargePercent => TenantPolicyConfigReader.GetDecimal(LoadMap(), 8.0m, "Pricing.ReeferSurchargePercent");
    public bool RequiresTaxComplianceCheckForAgreement => TenantPolicyConfigReader.GetBool(LoadMap(), false, "Pricing.RequiresTaxComplianceCheckForAgreement");

    public bool ValidateQuotationMargin(CommercialPricingQuotation quotation, out string validationError)
    {
        validationError = string.Empty;
        if (quotation.TotalFreightOffered <= 0)
        {
            validationError = "El flete total ofertado debe ser mayor a cero.";
            return false;
        }

        var minMargin = MinimumTargetMarginPercent;
        if (quotation.QuotedMarginPercent < minMargin)
        {
            validationError = $"El margen cotizado ({quotation.QuotedMarginPercent:F2}%) está por debajo del umbral estándar ({minMargin:F2}%). Requiere autorización de Pricing.";
            return false;
        }

        return true;
    }

    public bool ValidateAgreementConversion(CommercialPricingQuotation quotation, out string validationError)
    {
        validationError = string.Empty;
        if (quotation.Status != PricingQuotationStatus.Approved && quotation.Status != PricingQuotationStatus.AcceptedByCustomer)
        {
            validationError = "Solo cotizaciones aprobadas o aceptadas por el cliente pueden convertirse en convenios de ruta.";
            return false;
        }

        if (quotation.ExpirationDateUtc < DateTime.UtcNow)
        {
            validationError = "La cotización ha expirado y no puede convertirse directamente en convenio.";
            return false;
        }

        return true;
    }

    public decimal CalculateFuelSurcharge(decimal distanceKm, decimal currentFuelPrice, decimal baseFuelPrice)
    {
        if (currentFuelPrice <= baseFuelPrice || distanceKm <= 0) return 0m;
        var diff = currentFuelPrice - baseFuelPrice;
        var liters = distanceKm / 2.3m;
        return Math.Round(liters * diff, 2);
    }
}
