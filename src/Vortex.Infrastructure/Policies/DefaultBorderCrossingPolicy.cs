using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultBorderCrossingPolicy : IBorderCrossingPolicy
{
    public const double StandardTargetMarginPercent = 18.0;
    public const double StandardDryRunChargePercent = 50.0;

    public DryRunChargeResult CalculateDryRunCharge(BorderCrossingTransfer transfer, string reason)
    {
        decimal baseCostMxn = transfer.CrossingCostMxn;
        decimal charge = baseCostMxn * 0.50m; 

        return new DryRunChargeResult(
            IsChargeable: true,
            ChargeAmountMxn: charge,
            ChargePercentage: StandardDryRunChargePercent,
            Message: $"Cargo por movimiento en falso (50% de tarifa transfer): ${charge:N2} MXN por concepto de '{reason}'.");
    }

    public TripProfitabilityEvaluationResult EvaluateTripProfitability(
        decimal totalRevenueMxn,
        decimal totalDirectCostsMxn,
        double totalDistanceKm)
    {
        decimal profit = totalRevenueMxn - totalDirectCostsMxn;
        double margin = totalRevenueMxn > 0 ? (double)(profit / totalRevenueMxn) * 100.0 : 0.0;
        decimal marginPerKm = totalDistanceKm > 0 ? profit / (decimal)totalDistanceKm : 0.0m;

        string category = margin >= 25.0 ? "ALTAMENTE_RENTABLE"
            : margin >= StandardTargetMarginPercent ? "RENTABLE"
            : margin >= 8.0 ? "MARGEN_BAJO"
            : "DEFICITARIO";

        bool meetsTarget = margin >= StandardTargetMarginPercent;
        string message = meetsTarget
            ? $"Viaje rentable con {margin:F1}% de margen bruto (Meta: {StandardTargetMarginPercent:F1}%)."
            : $"Margen inferior a la meta corporativa ({margin:F1}% vs {StandardTargetMarginPercent:F1}% requerido).";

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
            missing.Add("Tractocamión no asignado.");

        if (string.IsNullOrWhiteSpace(transfer.TrailerEconomicNumber))
            missing.Add("Remolque/Caja no asignado.");

        if (string.IsNullOrWhiteSpace(transfer.OperatorName))
            missing.Add("Operador transfer no asignado.");

        if (string.IsNullOrWhiteSpace(transfer.EntryNumberOrPedimento))
            missing.Add("Falta número de pedimento o Entry fiscal.");

        return new BorderSecurityComplianceResult(
            CanCross: missing.Count == 0,
            MissingRequirements: missing,
            SecurityLevel: "STANDARD_SICT");
    }
}
