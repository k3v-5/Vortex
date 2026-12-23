using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFixedAssetAndTirePolicy : IFixedAssetAndTirePolicy
{
    public string PolicyName => "Estrategia Estándar de Activos Fijos y Neumáticos (LISR / Vortex Transportes)";

    public decimal GetAnnualDepreciationRate(string assetType)
    {
        return assetType?.ToUpperInvariant() switch
        {
            "TRACTOCAMION" => 25.00m,
            "REMOLQUE" => 10.00m,
            "DOLLY" => 10.00m,
            "VEHICULO_UTILITARIO" => 20.00m,
            "EQUIPO_COMPUTO" => 30.00m,
            "MAQUINARIA_TALLER" => 10.00m,
            "MOBILIARIO" => 10.00m,
            _ => 10.00m
        };
    }

    public AssetDepreciationCalculationResult CalculateMonthlyDepreciation(
        decimal moi,
        decimal residualValue,
        decimal accumulatedDepreciation,
        string assetType)
    {
        var rate = GetAnnualDepreciationRate(assetType);
        var depreciableBase = Math.Max(0m, moi - residualValue);
        var monthlyRate = (rate / 100m) / 12m;
        var theoreticalMonthly = Math.Round(depreciableBase * monthlyRate, 2);

        var remainingToDepreciate = Math.Max(0m, depreciableBase - accumulatedDepreciation);
        var actualMonthly = Math.Min(theoreticalMonthly, remainingToDepreciate);
        var newAccumulated = accumulatedDepreciation + actualMonthly;
        var newBookValue = Math.Max(residualValue, moi - newAccumulated);
        var isFullyDepreciated = newAccumulated >= depreciableBase;

        return new AssetDepreciationCalculationResult(
            rate,
            actualMonthly,
            newAccumulated,
            newBookValue,
            isFullyDepreciated
        );
    }

    public TireSafetyEvaluationResult EvaluateTireSafety(
        decimal currentTreadDepthMm,
        string axlePosition,
        int retreadCount,
        bool isSteerAxle)
    {
        const decimal minAllowed = 3.00m;
        const decimal alertThreshold = 4.00m;

        if (isSteerAxle && retreadCount > 0)
        {
            return new TireSafetyEvaluationResult(
                false,
                true,
                "FUERA_DE_PARAMETRO_RENOVADOS",
                minAllowed,
                alertThreshold,
                "Infracción de Seguridad: Se prohíben neumáticos renovados en eje direccional."
            );
        }

        if (retreadCount > 2)
        {
            return new TireSafetyEvaluationResult(
                false,
                true,
                "FUERA_DE_PARAMETRO_RENOVADOS",
                minAllowed,
                alertThreshold,
                $"Casco agotado: El neumático supera el máximo permitido de 2 renovados ({retreadCount}). Requiere desecho."
            );
        }

        if (currentTreadDepthMm < minAllowed)
        {
            return new TireSafetyEvaluationResult(
                false,
                true,
                "RETIRO_OBLIGATORIO_DESGASTE",
                minAllowed,
                alertThreshold,
                $"Profundidad crítica ({currentTreadDepthMm} mm < {minAllowed} mm). Retiro inmediato para renovado o desecho."
            );
        }

        if (currentTreadDepthMm <= alertThreshold)
        {
            return new TireSafetyEvaluationResult(
                true,
                false,
                "ALERTA_ROTACION_PREVENTIVA",
                minAllowed,
                alertThreshold,
                $"Profundidad en rango de alerta preventiva ({currentTreadDepthMm} mm). Programar rotación o inspección próxima."
            );
        }

        return new TireSafetyEvaluationResult(
            true,
            false,
            "APTO_CIRCULACION",
            minAllowed,
            alertThreshold,
            $"Neumático con dibujo óptimo ({currentTreadDepthMm} mm). Apto para circulación regular."
        );
    }

    public TireMountingEligibilityResult ValidateTireMounting(
        string axlePosition,
        bool isSteerAxle,
        int retreadCount,
        string tireType)
    {
        if (isSteerAxle)
        {
            if (retreadCount > 0 || string.Equals(tireType, "RENOVADA", StringComparison.OrdinalIgnoreCase))
            {
                return new TireMountingEligibilityResult(
                    false,
                    "Rechazado: El eje direccional exige exclusivamente neumáticos originales nuevos sin renovados.",
                    "NO_AUTORIZADO"
                );
            }

            return new TireMountingEligibilityResult(
                true,
                "Aprobado para eje direccional.",
                "TODO_EJE"
            );
        }

        if (retreadCount > 2)
        {
            return new TireMountingEligibilityResult(
                false,
                $"Rechazado: El casco ha alcanzado {retreadCount} renovados (límite máximo 2).",
                "NO_AUTORIZADO"
            );
        }

        return new TireMountingEligibilityResult(
            true,
            "Aprobado para eje de tracción o remolque.",
            "SOLO_TRACCION_O_REMOLQUE"
        );
    }

    public InsuranceAlertEvaluationResult EvaluateInsurancePolicyValidity(
        DateTime expirationDateUtc,
        DateTime currentDateUtc)
    {
        var daysRemaining = (int)(expirationDateUtc.Date - currentDateUtc.Date).TotalDays;

        if (daysRemaining < 0)
        {
            return new InsuranceAlertEvaluationResult(
                false,
                true,
                daysRemaining,
                "VENCIDO_CRITICO",
                $"Póliza de seguro VENCIDA hace {Math.Abs(daysRemaining)} días. Unidad inhabilitada para circular."
            );
        }

        if (daysRemaining <= 30)
        {
            return new InsuranceAlertEvaluationResult(
                true,
                true,
                daysRemaining,
                "ALERTA_POR_VENCER",
                $"Póliza próxima a vencer en {daysRemaining} días. Requiere renovación con la aseguradora."
            );
        }

        return new InsuranceAlertEvaluationResult(
            true,
            false,
            daysRemaining,
            "VIGENTE_OPTIMO",
            $"Póliza vigente con {daysRemaining} días de cobertura activa."
        );
    }
}
