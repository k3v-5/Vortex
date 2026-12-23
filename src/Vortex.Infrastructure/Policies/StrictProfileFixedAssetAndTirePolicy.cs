using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileFixedAssetAndTirePolicy : IFixedAssetAndTirePolicy
{
    public string PolicyName => "Estrategia Especializada Seguridad / Nivel Operativo (Vortex Logistics)";

    public decimal GetAnnualDepreciationRate(string assetType)
    {
        return assetType?.ToUpperInvariant() switch
        {
            "TRACTOCAMION" => 25.00m,
            "REMOLQUE" => 10.00m,
            "DOLLY" => 10.00m,
            "VEHICULO_UTILITARIO" => 25.00m,
            "EQUIPO_COMPUTO" => 30.00m,
            "EQUIPO_SEGURIDAD_VTXSEC" => 33.33m, 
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
        const decimal minAllowed = 4.00m; 
        const decimal alertThreshold = 5.50m;

        var isDriveAxle = axlePosition != null && axlePosition.StartsWith("TRACCION", StringComparison.OrdinalIgnoreCase);

        if (isSteerAxle && retreadCount > 0)
        {
            return new TireSafetyEvaluationResult(
                false,
                true,
                "FUERA_DE_PARAMETRO_RENOVADOS",
                minAllowed,
                alertThreshold,
                "Incumplimiento Crítico Seguridad: Neumático renovado detectado en eje direccional. Despacho bloqueado."
            );
        }

        if (isDriveAxle && retreadCount > 0)
        {
            return new TireSafetyEvaluationResult(
                false,
                true,
                "FUERA_DE_PARAMETRO_RENOVADOS",
                minAllowed,
                alertThreshold,
                "Norma Vortex Logistics: Prohibidos neumáticos renovados en ejes de tracción para rutas de exportación."
            );
        }

        if (retreadCount > 1)
        {
            return new TireSafetyEvaluationResult(
                false,
                true,
                "FUERA_DE_PARAMETRO_RENOVADOS",
                minAllowed,
                alertThreshold,
                $"Casco no apto para flota Seguridad: Supera el límite máximo de 1 renovado ({retreadCount}). Destinar a desecho."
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
                $"Violación de Seguridad Vial Seguridad: Profundidad ({currentTreadDepthMm} mm < {minAllowed} mm). Retiro obligatorio inmediato de la unidad."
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
                $"Alerta Temprana Vortex ({currentTreadDepthMm} mm). Programar rotación técnica antes de cruce internacional."
            );
        }

        return new TireSafetyEvaluationResult(
            true,
            false,
            "APTO_CIRCULACION",
            minAllowed,
            alertThreshold,
            $"Neumático certificado Seguridad en condiciones óptimas ({currentTreadDepthMm} mm)."
        );
    }

    public TireMountingEligibilityResult ValidateTireMounting(
        string axlePosition,
        bool isSteerAxle,
        int retreadCount,
        string tireType)
    {
        var isDriveAxle = axlePosition != null && axlePosition.StartsWith("TRACCION", StringComparison.OrdinalIgnoreCase);

        if (isSteerAxle)
        {
            if (retreadCount > 0 || string.Equals(tireType, "RENOVADA", StringComparison.OrdinalIgnoreCase))
            {
                return new TireMountingEligibilityResult(
                    false,
                    "Rechazo Seguridad: Eje direccional requiere llantas nuevas originales exclusivamente.",
                    "NO_AUTORIZADO"
                );
            }

            return new TireMountingEligibilityResult(
                true,
                "Aprobado para eje direccional de flota transfronteriza.",
                "TODO_EJE"
            );
        }

        if (isDriveAxle)
        {
            if (retreadCount > 0 || string.Equals(tireType, "RENOVADA", StringComparison.OrdinalIgnoreCase))
            {
                return new TireMountingEligibilityResult(
                    false,
                    "Rechazo Vortex: Ejes de tracción exigen neumáticos nuevos vírgenes para garantizar torque sin desprendimiento de banda.",
                    "NO_AUTORIZADO"
                );
            }

            return new TireMountingEligibilityResult(
                true,
                "Aprobado para eje de tracción (neumático nuevo).",
                "SOLO_TRACCION_O_REMOLQUE"
            );
        }

        if (retreadCount > 1)
        {
            return new TireMountingEligibilityResult(
                false,
                $"Rechazo Seguridad: Los remolques solo admiten cascos con 1 solo ciclo de renovado (registra {retreadCount}).",
                "NO_AUTORIZADO"
            );
        }

        return new TireMountingEligibilityResult(
            true,
            "Aprobado para eje de arrastre / remolque.",
            "SOLO_REMOLQUE"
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
                $"Póliza de seguro VENCIDA hace {Math.Abs(daysRemaining)} días. Despacho bloqueado por auditoría Seguridad."
            );
        }

        if (daysRemaining <= 15)
        {
            return new InsuranceAlertEvaluationResult(
                false,
                true,
                daysRemaining,
                "VENCIDO_CRITICO",
                $"Riesgo Inminente Vortex Logistics: Póliza vence en {daysRemaining} días (menor a margen mínimo de 15 días). Viajes transfronterizos no autorizados."
            );
        }

        if (daysRemaining <= 45)
        {
            return new InsuranceAlertEvaluationResult(
                true,
                true,
                daysRemaining,
                "ALERTA_POR_VENCER",
                $"Alerta de Renovación Seguridad: Faltan {daysRemaining} días para expiración de la póliza. Iniciar gestión con broker."
            );
        }

        return new InsuranceAlertEvaluationResult(
            true,
            false,
            daysRemaining,
            "VIGENTE_OPTIMO",
            $"Póliza vigente con cobertura asegurada ({daysRemaining} días restantes)."
        );
    }
}
