using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITireManagementPolicy
{
    int CompanyId { get; }

        decimal MinimumTreadDepthMmForRetirement { get; }

        decimal WarningTreadDepthMmForRotation { get; }

        int MaxRetreadCyclesAllowedForDriveAxles { get; }

        int MaxRetreadCyclesAllowedForTrailerAxles { get; }

        bool ProhibitRetreadOnSteerAxles { get; }

        decimal TargetNominalPressurePsi { get; }

        decimal LowPressureWarningThresholdPsi { get; }

        decimal CriticalLowPressureLockoutThresholdPsi { get; }

        decimal HighTemperatureWarningThresholdCelsius { get; }

        (bool IsAllowed, string Reason) ValidateMountingEligibility(VehicleTireAsset tire, string targetAxleType);

        (string AlertStatus, bool RequiresLockout) EvaluateTpmsTelemetry(decimal pressurePsi, decimal temperatureCelsius, bool rapidLeak);
}

public class DefaultTireManagementPolicy : ITireManagementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public decimal MinimumTreadDepthMmForRetirement => 3.0m;
    public decimal WarningTreadDepthMmForRotation => 4.5m;
    public int MaxRetreadCyclesAllowedForDriveAxles => 2;
    public int MaxRetreadCyclesAllowedForTrailerAxles => 2;
    public bool ProhibitRetreadOnSteerAxles => true;

    public decimal TargetNominalPressurePsi => 105.0m;
    public decimal LowPressureWarningThresholdPsi => 90.0m;
    public decimal CriticalLowPressureLockoutThresholdPsi => 80.0m;
    public decimal HighTemperatureWarningThresholdCelsius => 88.0m;

    public (bool IsAllowed, string Reason) ValidateMountingEligibility(VehicleTireAsset tire, string targetAxleType)
    {
        var normalizedAxle = targetAxleType.ToUpperInvariant();
        if (normalizedAxle.Contains("DIRECCIONAL") || normalizedAxle.Contains("STEER"))
        {
            if (tire.RetreadCycleCount > 0)
            {
                return (false, "Queda estrictamente prohibido montar neumáticos renovados en eje direccional. Solo se autorizan neumáticos 100% nuevos de fábrica.");
            }
        }
        else if (normalizedAxle.Contains("TRACCION") || normalizedAxle.Contains("DRIVE"))
        {
            if (tire.RetreadCycleCount > MaxRetreadCyclesAllowedForDriveAxles)
            {
                return (false, $"El neumático ha alcanzado {tire.RetreadCycleCount} ciclos de renovado, superando el límite máximo permitido de {MaxRetreadCyclesAllowedForDriveAxles} para ejes de tracción.");
            }
        }
        else if (normalizedAxle.Contains("REMOLQUE") || normalizedAxle.Contains("TRAILER"))
        {
            if (tire.RetreadCycleCount > MaxRetreadCyclesAllowedForTrailerAxles)
            {
                return (false, $"El neumático supera el límite de {MaxRetreadCyclesAllowedForTrailerAxles} renovados para remolques.");
            }
        }

        if (tire.CurrentTreadDepthMm < MinimumTreadDepthMmForRetirement)
        {
            return (false, $"Neumático con dibujo desgastado ({tire.CurrentTreadDepthMm} mm). Está por debajo del mínimo reglamentario ({MinimumTreadDepthMmForRetirement} mm) y debe enviarse a planta de renovado.");
        }

        return (true, "Neumático elegible para montaje.");
    }

    public (string AlertStatus, bool RequiresLockout) EvaluateTpmsTelemetry(decimal pressurePsi, decimal temperatureCelsius, bool rapidLeak)
    {
        if (rapidLeak)
        {
            return ("FUGA_RAPIDA", true);
        }

        if (pressurePsi <= CriticalLowPressureLockoutThresholdPsi)
        {
            return ("BAJA_PRESION_CRITICA", true);
        }

        if (temperatureCelsius >= 98.0m)
        {
            return ("SOBRECALENTAMIENTO", true);
        }

        if (pressurePsi <= LowPressureWarningThresholdPsi)
        {
            return ("BAJA_PRESION_LEVE", false);
        }

        if (temperatureCelsius >= HighTemperatureWarningThresholdCelsius)
        {
            return ("ALTA_TEMPERATURA", false);
        }

        if (pressurePsi >= 130.0m)
        {
            return ("SOBREPRESION", false);
        }

        return ("NORMAL", false);
    }
}

public class StrictProfileTireManagementPolicy : ITireManagementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public decimal MinimumTreadDepthMmForRetirement => 4.0m; 
    public decimal WarningTreadDepthMmForRotation => 5.5m;
    public int MaxRetreadCyclesAllowedForDriveAxles => 0; 
    public int MaxRetreadCyclesAllowedForTrailerAxles => 1; 
    public bool ProhibitRetreadOnSteerAxles => true;

    public decimal TargetNominalPressurePsi => 110.0m;
    public decimal LowPressureWarningThresholdPsi => 98.0m;
    public decimal CriticalLowPressureLockoutThresholdPsi => 88.0m;
    public decimal HighTemperatureWarningThresholdCelsius => 82.0m;

    public (bool IsAllowed, string Reason) ValidateMountingEligibility(VehicleTireAsset tire, string targetAxleType)
    {
        var normalizedAxle = targetAxleType.ToUpperInvariant();
        if (normalizedAxle.Contains("DIRECCIONAL") || normalizedAxle.Contains("STEER"))
        {
            if (tire.RetreadCycleCount > 0)
            {
                return (false, "Política Vortex Logistics Seguridad: Terminantemente prohibido neumático renovado en eje direccional.");
            }
        }
        else if (normalizedAxle.Contains("TRACCION") || normalizedAxle.Contains("DRIVE"))
        {
            if (tire.RetreadCycleCount > 0)
            {
                return (false, "Política Vortex Logistics Seguridad: Para garantizar torque y frenado seguro en autopistas de exportación, se prohíbe el uso de neumáticos renovados en ejes de tracción motriz. Solo neumáticos originales.");
            }
        }
        else if (normalizedAxle.Contains("REMOLQUE") || normalizedAxle.Contains("TRAILER"))
        {
            if (tire.RetreadCycleCount > MaxRetreadCyclesAllowedForTrailerAxles)
            {
                return (false, $"Política Vortex Logistics: Máximo {MaxRetreadCyclesAllowedForTrailerAxles} ciclo de renovado en remolques.");
            }
        }

        if (tire.CurrentTreadDepthMm < MinimumTreadDepthMmForRetirement)
        {
            return (false, $"Neumático rechazado por protocolo Seguridad: Profundidad ({tire.CurrentTreadDepthMm} mm) inferior al límite de seguridad binacional ({MinimumTreadDepthMmForRetirement} mm).");
        }

        return (true, "Neumático certificado bajo protocolo Seguridad / Eficiencia.");
    }

    public (string AlertStatus, bool RequiresLockout) EvaluateTpmsTelemetry(decimal pressurePsi, decimal temperatureCelsius, bool rapidLeak)
    {
        if (rapidLeak)
        {
            return ("FUGA_RAPIDA", true);
        }

        if (pressurePsi <= CriticalLowPressureLockoutThresholdPsi)
        {
            return ("BAJA_PRESION_CRITICA", true);
        }

        if (temperatureCelsius >= 90.0m)
        {
            return ("SOBRECALENTAMIENTO", true);
        }

        if (pressurePsi <= LowPressureWarningThresholdPsi)
        {
            return ("BAJA_PRESION_LEVE", false);
        }

        if (temperatureCelsius >= HighTemperatureWarningThresholdCelsius)
        {
            return ("ALTA_TEMPERATURA", false);
        }

        if (pressurePsi >= 125.0m)
        {
            return ("SOBREPRESION", false);
        }

        return ("NORMAL", false);
    }
}
