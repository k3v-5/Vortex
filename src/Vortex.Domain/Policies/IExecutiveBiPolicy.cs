using System;

namespace Vortex.Domain.Policies
{
    public interface IExecutiveBiPolicy
    {
        string PolicyDescription { get; }
        string DefaultCompanyName { get; }

        decimal TargetOtdPercentage { get; }
        decimal MaxEmptyKilometerPercentage { get; }
        decimal TargetDieselEfficiencyKmPerLiter { get; }
        decimal MinimumGrossMarginPercentage { get; }
        decimal MinimumCurrentRatio { get; }
        decimal HighRiskCorridorMaxSpeed { get; }

        decimal BaselineCurrentAssets { get; }
        decimal BaselineCurrentLiabilities { get; }
        decimal BaselineInventory { get; }
        decimal BaselineTotalAssets { get; }
        decimal BaselineTotalLiabilities { get; }
        decimal BaselineRevenue { get; }
        decimal BaselineNetIncome { get; }

        int BaselineFleetTotal { get; }
        int BaselineFleetInTrip { get; }
        int BaselineFleetInYard { get; }
        int BaselineFleetInMaint { get; }

        decimal BaselineOtdActual { get; }
        decimal BaselineDieselActual { get; }
        decimal BaselineEmptyKmActual { get; }
        decimal BaselineGrossMarginActual { get; }
        decimal BaselineFleetUtilizationActual { get; }

        string EvaluateKpiHealth(string kpiCode, decimal actualValue, decimal targetValue);
        string EvaluateControlTowerAlertSeverity(string alertCategory, string alertCode, decimal observedValue);
    }

    public class DefaultExecutiveBiPolicy : IExecutiveBiPolicy
    {
        public string PolicyDescription { get; set; } = "DefaultExecutiveBiPolicy (Operación Nacional)";
        public string DefaultCompanyName { get; set; } = string.Empty;

        public decimal TargetOtdPercentage { get; set; } = 92.0m;
        public decimal MaxEmptyKilometerPercentage { get; set; } = 15.0m;
        public decimal TargetDieselEfficiencyKmPerLiter { get; set; } = 2.45m;
        public decimal MinimumGrossMarginPercentage { get; set; } = 15.0m;
        public decimal MinimumCurrentRatio { get; set; } = 1.10m;
        public decimal HighRiskCorridorMaxSpeed { get; set; } = 80.0m;

        public decimal BaselineCurrentAssets { get; set; } = 24600000m;
        public decimal BaselineCurrentLiabilities { get; set; } = 18900000m;
        public decimal BaselineInventory { get; set; } = 2400000m;
        public decimal BaselineTotalAssets { get; set; } = 58000000m;
        public decimal BaselineTotalLiabilities { get; set; } = 31000000m;
        public decimal BaselineRevenue { get; set; } = 19400000m;
        public decimal BaselineNetIncome { get; set; } = 2150000m;

        public int BaselineFleetTotal { get; set; } = 120;
        public int BaselineFleetInTrip { get; set; } = 88;
        public int BaselineFleetInYard { get; set; } = 14;
        public int BaselineFleetInMaint { get; set; } = 11;

        public decimal BaselineOtdActual { get; set; } = 93.4m;
        public decimal BaselineDieselActual { get; set; } = 2.48m;
        public decimal BaselineEmptyKmActual { get; set; } = 13.8m;
        public decimal BaselineGrossMarginActual { get; set; } = 16.5m;
        public decimal BaselineFleetUtilizationActual { get; set; } = 78.2m;

        public string EvaluateKpiHealth(string kpiCode, decimal actualValue, decimal targetValue)
        {
            var code = (kpiCode ?? string.Empty).ToUpperInvariant();

            if (code.Contains("OTD") || code.Contains("DIESEL") || code.Contains("MARGIN") || code.Contains("REVENUE") || code.Contains("UTILIZATION"))
            {
                if (actualValue >= targetValue * 1.05m) return "OPTIMO";
                if (actualValue >= targetValue) return "EN_META";
                if (actualValue >= targetValue * 0.90m) return "ALERTA_PREVENTIVA";
                return "CRITICO";
            }

            if (code.Contains("EMPTY") || code.Contains("SINIESTRO") || code.Contains("DWELL") || code.Contains("EXPENSE") || code.Contains("AGING"))
            {
                if (actualValue <= targetValue * 0.85m) return "OPTIMO";
                if (actualValue <= targetValue) return "EN_META";
                if (actualValue <= targetValue * 1.15m) return "ALERTA_PREVENTIVA";
                return "CRITICO";
            }

            return actualValue >= targetValue ? "EN_META" : "ALERTA_PREVENTIVA";
        }

        public string EvaluateControlTowerAlertSeverity(string alertCategory, string alertCode, decimal observedValue)
        {
            var code = (alertCode ?? string.Empty).ToUpperInvariant();
            var cat = (alertCategory ?? string.Empty).ToUpperInvariant();

            if (code.Contains("JAMMER") || code.Contains("PARO_MOTOR") || code.Contains("EFOS_69B_DEFINITIVO"))
                return "CRITICA";

            if (code.Contains("DESVIO_RUTA") || code.Contains("CANCELADO_SAT") || code.Contains("EXCESO_VELOCIDAD"))
                return observedValue > HighRiskCorridorMaxSpeed + 15.0m ? "CRITICA" : "ADVERTENCIA";

            if (cat.Contains("SEGURIDAD") || cat.Contains("FISCAL"))
                return "ADVERTENCIA";

            return "INFORMATIVA";
        }
    }

    public class StrictProfileExecutiveBiPolicy : IExecutiveBiPolicy
    {
        public string PolicyDescription { get; set; } = "StrictProfileExecutiveBiPolicy (Seguridad / Nivel Operativo)";
        public string DefaultCompanyName { get; set; } = string.Empty;

        public decimal TargetOtdPercentage { get; set; } = 98.5m;
        public decimal MaxEmptyKilometerPercentage { get; set; } = 8.0m;
        public decimal TargetDieselEfficiencyKmPerLiter { get; set; } = 2.85m;
        public decimal MinimumGrossMarginPercentage { get; set; } = 22.0m;
        public decimal MinimumCurrentRatio { get; set; } = 1.50m;
        public decimal HighRiskCorridorMaxSpeed { get; set; } = 70.0m;

        public decimal BaselineCurrentAssets { get; set; } = 48500000m;
        public decimal BaselineCurrentLiabilities { get; set; } = 26200000m;
        public decimal BaselineInventory { get; set; } = 3800000m;
        public decimal BaselineTotalAssets { get; set; } = 112000000m;
        public decimal BaselineTotalLiabilities { get; set; } = 44000000m;
        public decimal BaselineRevenue { get; set; } = 36800000m;
        public decimal BaselineNetIncome { get; set; } = 5850000m;

        public int BaselineFleetTotal { get; set; } = 85;
        public int BaselineFleetInTrip { get; set; } = 68;
        public int BaselineFleetInYard { get; set; } = 8;
        public int BaselineFleetInMaint { get; set; } = 5;

        public decimal BaselineOtdActual { get; set; } = 98.8m;
        public decimal BaselineDieselActual { get; set; } = 2.88m;
        public decimal BaselineEmptyKmActual { get; set; } = 7.5m;
        public decimal BaselineGrossMarginActual { get; set; } = 24.2m;
        public decimal BaselineFleetUtilizationActual { get; set; } = 84.5m;

        public string EvaluateKpiHealth(string kpiCode, decimal actualValue, decimal targetValue)
        {
            var code = (kpiCode ?? string.Empty).ToUpperInvariant();

            if (code.Contains("OTD") || code.Contains("DIESEL") || code.Contains("MARGIN") || code.Contains("REVENUE") || code.Contains("UTILIZATION"))
            {
                if (actualValue >= targetValue * 1.02m) return "OPTIMO";
                if (actualValue >= targetValue) return "EN_META";
                if (actualValue >= targetValue * 0.95m) return "ALERTA_PREVENTIVA";
                return "CRITICO";
            }

            if (code.Contains("EMPTY") || code.Contains("SINIESTRO") || code.Contains("DWELL") || code.Contains("EXPENSE") || code.Contains("AGING"))
            {
                if (actualValue <= targetValue * 0.90m) return "OPTIMO";
                if (actualValue <= targetValue) return "EN_META";
                if (actualValue <= targetValue * 1.05m) return "ALERTA_PREVENTIVA";
                return "CRITICO";
            }

            return actualValue >= targetValue ? "EN_META" : "CRITICO";
        }

        public string EvaluateControlTowerAlertSeverity(string alertCategory, string alertCode, decimal observedValue)
        {
            var code = (alertCode ?? string.Empty).ToUpperInvariant();
            var cat = (alertCategory ?? string.Empty).ToUpperInvariant();

            if (code.Contains("JAMMER") || code.Contains("PARO_MOTOR") || code.Contains("PANICO") ||
                code.Contains("EFOS") || code.Contains("DESVIO_RUTA") || code.Contains("SELLO_ROTO") ||
                code.Contains("CUARENTENA_PATIO"))
            {
                return "CRITICA";
            }

            if (code.Contains("EXCESO_VELOCIDAD") && observedValue > HighRiskCorridorMaxSpeed)
                return "CRITICA";

            if (cat.Contains("SEGURIDAD") || cat.Contains("FISCAL") || cat.Contains("PATIOS"))
                return "ADVERTENCIA";

            return "INFORMATIVA";
        }
    }
}
