using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileCommercialPricingPolicy : ICommercialPricingPolicy
{
    private readonly IServiceProvider? _serviceProvider;

    private static readonly string[] DefaultHighRiskCorridors =
    [
        "LAREDO", "NUEVO LAREDO", "REYNOSA", "MATAMOROS", "CELAYA", "ZACATECAS",
        "MICHOACAN", "TAMAULIPAS", "GUANAJUATO", "JUAREZ", "CIUDAD JUAREZ"
    ];

    public StrictProfileCommercialPricingPolicy(IServiceProvider? serviceProvider = null)
    {
        _serviceProvider = serviceProvider;
    }

    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "StrictProfileCommercialPricingPolicy (Vortex Logistics - Política Comercial Especializada)";

    private IReadOnlyDictionary<string, string> LoadMap() => TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);

    public decimal GetDefaultHourlyLayoverRate() =>
        TenantPolicyConfigReader.GetDecimal(LoadMap(), 1300.00m, "Pricing.HourlyLayoverRateMxn", "Commercial.HourlyLayoverRateMxn");

    public int GetFreeGraceHours() =>
        TenantPolicyConfigReader.GetInt(LoadMap(), 2, "Pricing.FreeGraceHours", "Commercial.FreeGraceHours");

    public decimal GetBaseDieselReferencePrice() =>
        TenantPolicyConfigReader.GetDecimal(LoadMap(), 25.50m, "Pricing.BaseDieselPrice", "Commercial.BaseDieselPrice");

    public bool IsHighRiskCorridor(string corridorOrRoute)
    {
        if (string.IsNullOrWhiteSpace(corridorOrRoute)) return false;
        var corridors = TenantPolicyConfigReader.GetCsv(LoadMap(), DefaultHighRiskCorridors, "Pricing.HighRiskCorridors");
        var upper = corridorOrRoute.ToUpperInvariant();
        return corridors.Any(risk => upper.Contains(risk, StringComparison.OrdinalIgnoreCase));
    }

    public decimal GetArmedEscortSurcharge(string corridorOrRoute, bool isHighRiskCorridor)
    {
        var isRisk = isHighRiskCorridor || IsHighRiskCorridor(corridorOrRoute);
        return isRisk
            ? TenantPolicyConfigReader.GetDecimal(LoadMap(), 3500.00m, "Pricing.ArmedEscortRateMxn", "Commercial.ArmedEscortRateMxn")
            : 0.00m;
    }

    public FuelSurchargeCalculationResult CalculateFuelSurcharge(decimal currentDieselPrice, decimal baseDieselPrice)
    {
        var map = LoadMap();
        var defaultBase = TenantPolicyConfigReader.GetDecimal(map, 25.50m, "Pricing.BaseDieselPrice", "Commercial.BaseDieselPrice");
        var step = TenantPolicyConfigReader.GetDecimal(map, 1.20m, "Pricing.FscPercentageStep", "Commercial.FscPercentageStep");

        var effectiveBase = baseDieselPrice > 0 ? baseDieselPrice : defaultBase;
        var priceDelta = currentDieselPrice - effectiveBase;
        var surchargePercentage = Math.Round(priceDelta * step, 2);

        var description = $"FSC Dinámico Semanal Seguridad (EIA/CRE): {surchargePercentage:F2}% (Delta ${priceDelta:F2} MXN sobre base ${effectiveBase:F2} con factor {step:F2}%/unidad)";

        return new FuelSurchargeCalculationResult(effectiveBase, currentDieselPrice, priceDelta, surchargePercentage, "SEMANAL", description);
    }

    public LayoverCalculationResult CalculateLayoverCharge(int layoverHours, decimal customHourlyRate = 0)
    {
        var map = LoadMap();
        var graceHours = TenantPolicyConfigReader.GetInt(map, 2, "Pricing.FreeGraceHours", "Commercial.FreeGraceHours");
        var defaultRate = TenantPolicyConfigReader.GetDecimal(map, 1300.00m, "Pricing.HourlyLayoverRateMxn", "Commercial.HourlyLayoverRateMxn");

        var rate = customHourlyRate > 0 ? customHourlyRate : defaultRate;
        var billableHours = Math.Max(0, layoverHours - graceHours);
        var totalAmount = Math.Round(billableHours * rate, 2);

        var notes = billableHours > 0
            ? $"Estadía Seguridad ({layoverHours} hrs): Ventana estricta {graceHours} hrs gratis, {billableHours} hrs excedentes a ${rate:F2}/hr = ${totalAmount:F2}"
            : $"Estadía dentro del estándar de despacho expedito Seguridad ({graceHours} hrs libres, Costo $0.00)";

        return new LayoverCalculationResult(layoverHours, graceHours, billableHours, rate, totalAmount, notes);
    }

    public MarginAuthorizationResult ValidateRateAuthorization(decimal profitMarginPercentage)
    {
        var minMargin = MinimumTargetMarginPercent;
        var isAuthorized = profitMarginPercentage >= minMargin;
        var reason = isAuthorized
            ? $"Margen proyectado de {profitMarginPercentage:F2}% cumple con el estándar de rentabilidad transfronteriza Seguridad (Mínimo {minMargin:F2}%)."
            : $"BLOQUEO COMERCIAL Seguridad: Margen proyectado de {profitMarginPercentage:F2}% no alcanza el mínimo corporativo de {minMargin:F2}%. Requiere autorización expresa de Vicepresidencia de Operaciones.";

        return new MarginAuthorizationResult(isAuthorized, !isAuthorized, minMargin, profitMarginPercentage, reason);
    }

    public FreightQuotationResult CalculateQuotation(CommercialQuotationRequest request)
    {
        var map = LoadMap();
        var isUsd = string.Equals(request.Currency, "USD", StringComparison.OrdinalIgnoreCase);
        var vatRate = isUsd ? 0.00m : TenantPolicyConfigReader.GetRate(map, 0.16m, "Pricing.VatRate", "Tax.VatRate", "Fiscal.VatRate");
        var vatWithholdingRate = isUsd ? 0.00m : TenantPolicyConfigReader.GetRate(map, 0.04m, "Pricing.VatWithholdingRate", "Tax.FreightVatRetentionRate");
        var hourlyRateMxn = TenantPolicyConfigReader.GetDecimal(map, 1300.00m, "Pricing.HourlyLayoverRateMxn", "Commercial.HourlyLayoverRateMxn");
        var hourlyRateUsd = TenantPolicyConfigReader.GetDecimal(map, 65.00m, "Pricing.HourlyLayoverRateUsd", "Commercial.HourlyLayoverRateUsd");
        var escortRateMxn = TenantPolicyConfigReader.GetDecimal(map, 3500.00m, "Pricing.ArmedEscortRateMxn", "Commercial.ArmedEscortRateMxn");
        var escortRateUsd = TenantPolicyConfigReader.GetDecimal(map, 175.00m, "Pricing.ArmedEscortRateUsd", "Commercial.ArmedEscortRateUsd");
        var minMargin = TenantPolicyConfigReader.GetDecimal(map, 22.00m, "Pricing.MinimumProfitMarginPercent", "Commercial.MinimumProfitMarginPercent");

        var baseRate = request.BaseFreightRate;
        var tollsBillable = request.TollsIncludedInBaseRate ? 0.00m : request.TollsAmount;
        var fscResult = CalculateFuelSurcharge(request.CurrentDieselPrice, request.BaseDieselPrice);
        var fscAmount = Math.Round(baseRate * (fscResult.SurchargePercentage / 100.0m), 2);
        var layoverResult = CalculateLayoverCharge(request.LayoverHours, isUsd ? hourlyRateUsd : hourlyRateMxn);

        var highRisk = IsHighRiskCorridor(request.CorridorOrRoute);
        var armedMandatory = highRisk || request.RequiresArmedEscort;
        var armedEscortCharge = armedMandatory ? (isUsd ? escortRateUsd : escortRateMxn) : 0.00m;

        var subtotal = baseRate + tollsBillable + fscAmount + layoverResult.TotalLayoverCharge + armedEscortCharge + request.AdditionalAccessorials;
        var vatAmount = Math.Round(subtotal * vatRate, 2);
        var vatWithholdingAmount = Math.Round(subtotal * vatWithholdingRate, 2);
        var total = subtotal + vatAmount - vatWithholdingAmount;

        var operatingCost = request.EstimatedOperatingCost > 0 ? request.EstimatedOperatingCost : Math.Round(baseRate * 0.70m, 2);
        var profitAmount = subtotal - operatingCost;
        var profitMargin = subtotal > 0 ? Math.Round((profitAmount / subtotal) * 100.0m, 2) : 0.00m;
        var authValidation = ValidateRateAuthorization(profitMargin);

        return new FreightQuotationResult(
            baseRate, request.Currency, request.DistanceKm, request.VehicleConfiguration,
            request.TollsAmount, request.TollsIncludedInBaseRate, tollsBillable,
            fscResult.SurchargePercentage, fscAmount,
            request.LayoverHours, layoverResult.FreeGraceHours, layoverResult.BillableHours, layoverResult.HourlyRate, layoverResult.TotalLayoverCharge,
            armedEscortCharge, armedMandatory, request.AdditionalAccessorials,
            subtotal, vatRate, vatAmount, vatWithholdingRate, vatWithholdingAmount, total,
            operatingCost, profitMargin, minMargin,
            authValidation.RequiresSpecialApproval,
            authValidation.IsAuthorized ? "AUTORIZADA_AUTOMATICA" : "PENDIENTE_AUTORIZACION_DIRECCION",
            PolicyName,
            $"Cotización transfronteriza Seguridad Nivel 4. {authValidation.Reason}" +
            (armedMandatory ? " [Custodia armada preventiva requerida por protocolo de seguridad en corredor de riesgo]." : ""));
    }

    public decimal MinimumTargetMarginPercent => TenantPolicyConfigReader.GetDecimal(LoadMap(), 22.0m, "Pricing.MinimumProfitMarginPercent", "Commercial.MinimumProfitMarginPercent");
    public int DefaultQuotationValidityDays => TenantPolicyConfigReader.GetInt(LoadMap(), 15, "Pricing.QuotationValidityDays", "Commercial.QuotationValidityDays");
    public bool RequiresDualApprovalForLowMargin => TenantPolicyConfigReader.GetBool(LoadMap(), true, "Pricing.RequiresDualApprovalForLowMargin");
    public decimal HazmatSurchargePercent => TenantPolicyConfigReader.GetDecimal(LoadMap(), 15.0m, "Pricing.HazmatSurchargePercent");
    public decimal ReeferSurchargePercent => TenantPolicyConfigReader.GetDecimal(LoadMap(), 12.0m, "Pricing.ReeferSurchargePercent");
    public bool RequiresTaxComplianceCheckForAgreement => TenantPolicyConfigReader.GetBool(LoadMap(), true, "Pricing.RequiresTaxComplianceCheckForAgreement");

    public bool ValidateQuotationMargin(CommercialPricingQuotation quotation, out string validationError)
    {
        validationError = string.Empty;
        if (quotation.TotalFreightOffered <= 0)
        {
            validationError = "El flete total ofertado debe ser estrictamente positivo.";
            return false;
        }

        var minMargin = MinimumTargetMarginPercent;
        if (quotation.QuotedMarginPercent < minMargin)
        {
            validationError = $"[REGLA_MARGEN_MINIMO_ESTRICTO_PRICING] El margen cotizado ({quotation.QuotedMarginPercent:F2}%) no cumple con el {minMargin:F1}% mínimo requerido por política corporativa. Requiere doble autorización (Comercial y Finanzas).";
            return false;
        }

        return true;
    }

    public bool ValidateAgreementConversion(CommercialPricingQuotation quotation, out string validationError)
    {
        validationError = string.Empty;
        if (quotation.Status != PricingQuotationStatus.Approved && quotation.Status != PricingQuotationStatus.AcceptedByCustomer)
        {
            validationError = "No se puede convertir a convenio una cotización que no esté formalmente aprobada o aceptada.";
            return false;
        }

        var days = DefaultQuotationValidityDays;
        if (quotation.ExpirationDateUtc < DateTime.UtcNow)
        {
            validationError = $"Cotización vencida. La vigencia comercial es improrrogable ({days} días).";
            return false;
        }

        return true;
    }

    public decimal CalculateFuelSurcharge(decimal distanceKm, decimal currentFuelPrice, decimal baseFuelPrice)
    {
        if (currentFuelPrice <= baseFuelPrice || distanceKm <= 0) return 0m;
        var diff = currentFuelPrice - baseFuelPrice;
        var liters = distanceKm / 2.2m;
        return Math.Round(liters * diff * 1.05m, 2);
    }
}
