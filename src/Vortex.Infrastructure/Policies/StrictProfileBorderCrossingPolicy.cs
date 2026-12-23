using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileBorderCrossingPolicy : IBorderCrossingPolicy
{
    public const double StrictTargetMarginPercent = 22.0;
    public const double StrictDryRunChargePercent = 100.0;

    public DryRunChargeResult CalculateDryRunCharge(BorderCrossingTransfer transfer, string reason)
    {
        decimal baseCostMxn = transfer.CrossingCostMxn;
        decimal charge = baseCostMxn * 1.00m; 

        return new DryRunChargeResult(
            IsChargeable: true,
            ChargeAmountMxn: charge,
            ChargePercentage: StrictDryRunChargePercent,
            Message: $"Cargo total por movimiento en falso (100% tarifa Vortex Logistics): ${charge:N2} MXN por concepto de '{reason}'.");
    }

    public TripProfitabilityEvaluationResult EvaluateTripProfitability(
        decimal totalRevenueMxn,
        decimal totalDirectCostsMxn,
        double totalDistanceKm)
    {
        decimal profit = totalRevenueMxn - totalDirectCostsMxn;
        double margin = totalRevenueMxn > 0 ? (double)(profit / totalRevenueMxn) * 100.0 : 0.0;
        decimal marginPerKm = totalDistanceKm > 0 ? profit / (decimal)totalDistanceKm : 0.0m;

        string category = margin >= 28.0 ? "ALTAMENTE_RENTABLE"
            : margin >= StrictTargetMarginPercent ? "RENTABLE"
            : margin >= 10.0 ? "MARGEN_BAJO"
            : "DEFICITARIO";

        bool meetsTarget = margin >= StrictTargetMarginPercent;
        string message = meetsTarget
            ? $"Viaje con margen Green Fleet óptimo: {margin:F1}% (Supera la meta corporativa Vortex de {StrictTargetMarginPercent:F1}%)."
            : $"Alerta de rentabilidad: Margen de {margin:F1}% por debajo del umbral corporativo Vortex ({StrictTargetMarginPercent:F1}% requerido).";

        return new TripProfitabilityEvaluationResult(
            GrossProfitMxn: profit,
            ProfitMarginPercent: margin,
            MarginPerKm: marginPerKm,
            EvaluationCategory: category,
            MeetsCompanyTarget: meetsTarget,
            Message: message);
    }

    public BorderSecurityComplianceResult ValidateCrossingReadiness(BorderCrossingTransfer transfer)
    {
        var missing = new List<string>();

        if (string.IsNullOrWhiteSpace(transfer.TractorEconomicNumber))
            missing.Add("Tractocamión certificado Seguridad requerido.");

        if (string.IsNullOrWhiteSpace(transfer.TrailerEconomicNumber))
            missing.Add("Remolque con sellos de alta seguridad ISO 17712 requerido.");

        if (string.IsNullOrWhiteSpace(transfer.OperatorName))
            missing.Add("Operador transfer con gafete FAST/Seguridad vigente requerido.");

        if (string.IsNullOrWhiteSpace(transfer.EntryNumberOrPedimento))
            missing.Add("Pedimento validado ante VUCEM / CBP Entry summary requerido.");

        if (string.IsNullOrWhiteSpace(transfer.CustomsBrokerName))
            missing.Add("Agente aduanal binacional no registrado.");

        return new BorderSecurityComplianceResult(
            CanCross: missing.Count == 0,
            MissingRequirements: missing,
            SecurityLevel: "STRICT_VTXSEC_OEA");
    }
}
