using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTireLifecycleAndRetreadPolicy : ITireLifecycleAndRetreadPolicy
{
    public (TireWearSemaphoreStatus Status, bool CanContinueRunning, string? AlertMessage) EvaluateTireSafetyThreshold(
        decimal currentDepthMm, decimal pressurePsi, string position)
    {
        var isSteer = position.StartsWith("D", StringComparison.OrdinalIgnoreCase);
        var minAllowedDepth = isSteer ? 4.0m : 3.0m;
        var warningDepth = isSteer ? 6.0m : 4.5m;

        if (currentDepthMm <= minAllowedDepth)
        {
            return (TireWearSemaphoreStatus.ROJO_CAMBIO_URGENTE, false,
                $"Profundidad crítica ({currentDepthMm} mm). No cumple con el mínimo reglamentario Físico-Mecánica-SCT ({minAllowedDepth} mm). Retiro inmediato requerido.");
        }

        if (currentDepthMm <= warningDepth || pressurePsi < 90.0m || pressurePsi > 125.0m)
        {
            return (TireWearSemaphoreStatus.AMARILLO_PREVENCION, true,
                $"Alerta de desgaste preventivo ({currentDepthMm} mm) o presión fuera de rango ({pressurePsi} PSI). Programar retiro o calibración.");
        }

        return (TireWearSemaphoreStatus.VERDE_OPTIMO, true, null);
    }

    public (bool IsEligible, string? Reason) ValidateRetreadEligibility(
        int currentRetreadCycles, decimal casingAgeYears, bool hasCrownOrSidewallDamage)
    {
        if (hasCrownOrSidewallDamage)
        {
            return (false, "El casco presenta daño estructural en cuerdas o costado irreparable.");
        }

        if (currentRetreadCycles >= 2)
        {
            return (false, $"Límite máximo de ciclos alcanzado para flota nacional (Máximo 2 renovados, actual: {currentRetreadCycles}).");
        }

        if (casingAgeYears > 6.0m)
        {
            return (false, $"Antigüedad del casco ({casingAgeYears:F1} años) excede el límite máximo de 6 años para renovado seguro.");
        }

        return (true, null);
    }

    public decimal CalculateScrapSalvageValue(decimal initialCost, int lifecyclesCompleted)
    {
        if (lifecyclesCompleted <= 1) return Math.Round(initialCost * 0.10m, 2);
        if (lifecyclesCompleted == 2) return Math.Round(initialCost * 0.05m, 2);
        return 0m;
    }

    public decimal GetRecommendedPressurePsi(string axleType)
    {
        if (axleType.Contains("DIRECCION", StringComparison.OrdinalIgnoreCase)) return 110.0m;
        return 100.0m;
    }
}

public class StrictProfileTireLifecycleAndRetreadPolicy : ITireLifecycleAndRetreadPolicy
{
    public (TireWearSemaphoreStatus Status, bool CanContinueRunning, string? AlertMessage) EvaluateTireSafetyThreshold(
        decimal currentDepthMm, decimal pressurePsi, string position)
    {
        var isSteer = position.StartsWith("D", StringComparison.OrdinalIgnoreCase);
        var minAllowedDepth = isSteer ? 5.0m : 4.0m; 
        var warningDepth = isSteer ? 7.0m : 5.5m;

        if (currentDepthMm <= minAllowedDepth)
        {
            return (TireWearSemaphoreStatus.ROJO_CAMBIO_URGENTE, false,
                $"Política Seguridad / Rutas Críticas: Profundidad insuficiente ({currentDepthMm} mm, mínimo corporativo {minAllowedDepth} mm). Retiro inmediato para evitar fallas en tránsito.");
        }

        if (currentDepthMm <= warningDepth || pressurePsi < 95.0m || pressurePsi > 120.0m)
        {
            return (TireWearSemaphoreStatus.AMARILLO_PREVENCION, true,
                $"Umbral preventivo alcanzado ({currentDepthMm} mm, presión {pressurePsi} PSI). Programar cambio preventivo en siguiente escala.");
        }

        return (TireWearSemaphoreStatus.VERDE_OPTIMO, true, null);
    }

    public (bool IsEligible, string? Reason) ValidateRetreadEligibility(
        int currentRetreadCycles, decimal casingAgeYears, bool hasCrownOrSidewallDamage)
    {
        if (hasCrownOrSidewallDamage)
        {
            return (false, "Política de Seguridad Binacional: Daño en corona o flanco descalifica automáticamente el casco.");
        }

        if (currentRetreadCycles >= 3)
        {
            return (false, $"Límite corporativo de renovados alcanzado (Máximo 3 ciclos, actual: {currentRetreadCycles}).");
        }

        if (casingAgeYears > 5.0m)
        {
            return (false, $"Casco con más de 5 años de fabricación ({casingAgeYears:F1} años). Prohibido para operaciones premium.");
        }

        return (true, null);
    }

    public decimal CalculateScrapSalvageValue(decimal initialCost, int lifecyclesCompleted)
    {
        if (lifecyclesCompleted <= 1) return Math.Round(initialCost * 0.15m, 2);
        if (lifecyclesCompleted <= 2) return Math.Round(initialCost * 0.08m, 2);
        return Math.Round(initialCost * 0.03m, 2);
    }

    public decimal GetRecommendedPressurePsi(string axleType)
    {
        if (axleType.Contains("DIRECCION", StringComparison.OrdinalIgnoreCase)) return 115.0m;
        return 105.0m;
    }
}
