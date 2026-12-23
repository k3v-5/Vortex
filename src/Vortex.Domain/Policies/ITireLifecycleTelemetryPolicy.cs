using System;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public interface ITireLifecycleTelemetryPolicy
{
    decimal GetMinimumSteerTreadDepthMm();
    decimal GetMinimumDriveTreadDepthMm();
    int GetMaxAllowedRetreads();
    bool IsSteerRetreadAllowed();
    decimal GetPressureTolerancePsi();
    int GetPlannedRotationKmInterval();
    bool RequiresCtpatCavityInspection();
    bool RequiresCryptographicDigitalSeal();

    string ValidateMounting(string positionCode, string axleFunction, string conditionStatus, decimal treadDepthMm, decimal currentPressurePsi, decimal nominalPressurePsi, bool isCtpatCleared);
    string EvaluateRetreadEligibility(int currentRetreadCount, int tireAgeYears, string casingInspectionResult);
    string GenerateTireDigitalSeal(string tireCode, string unitPlate, string positionCode, decimal treadDepthMm, decimal pressurePsi, string technicianUsername, int companyId);
}

public class DefaultTireLifecycleTelemetryPolicy : ITireLifecycleTelemetryPolicy
{
    public decimal GetMinimumSteerTreadDepthMm() => 3.0m;
    public decimal GetMinimumDriveTreadDepthMm() => 2.0m;
    public int GetMaxAllowedRetreads() => 3;
    public bool IsSteerRetreadAllowed() => false;
    public decimal GetPressureTolerancePsi() => 10.0m;
    public int GetPlannedRotationKmInterval() => 30000;
    public bool RequiresCtpatCavityInspection() => false;
    public bool RequiresCryptographicDigitalSeal() => false;

    public string ValidateMounting(string positionCode, string axleFunction, string conditionStatus, decimal treadDepthMm, decimal currentPressurePsi, decimal nominalPressurePsi, bool isCtpatCleared)
    {
        var isSteer = axleFunction.Equals("DIRECCION", StringComparison.OrdinalIgnoreCase) ||
                      positionCode.StartsWith("E1-D", StringComparison.OrdinalIgnoreCase);

        if (isSteer)
        {
            if (conditionStatus.StartsWith("RENOVADA", StringComparison.OrdinalIgnoreCase))
            {
                return "ERROR_REGULATORIO: Prohibido estrictamente montar neumáticos renovados en eje direccional (Físico-Mecánica-SCT / SCT Art. 42).";
            }

            if (treadDepthMm < GetMinimumSteerTreadDepthMm())
            {
                return $"ERROR_PROFUNDIDAD: La profundidad de dibujo ({treadDepthMm:N1} mm) es inferior al mínimo direccional requerido ({GetMinimumSteerTreadDepthMm():N1} mm).";
            }
        }
        else
        {
            if (treadDepthMm < GetMinimumDriveTreadDepthMm())
            {
                return $"ERROR_PROFUNDIDAD: La profundidad de dibujo ({treadDepthMm:N1} mm) es inferior al mínimo legal de 2.0 mm (SCT).";
            }
        }

        var pressureDiff = Math.Abs(currentPressurePsi - nominalPressurePsi);
        if (pressureDiff > GetPressureTolerancePsi())
        {
            return $"ADVERTENCIA_PRESION: La presión actual ({currentPressurePsi:N0} PSI) difiere más de {GetPressureTolerancePsi():N0} PSI respecto al valor nominal ({nominalPressurePsi:N0} PSI). Requiere calibración antes de salir a ruta.";
        }

        return "MONTAJE_VALIDADO_CONFORME";
    }

    public string EvaluateRetreadEligibility(int currentRetreadCount, int tireAgeYears, string casingInspectionResult)
    {
        if (currentRetreadCount >= GetMaxAllowedRetreads())
        {
            return $"RECHAZADO: Casco alcanzó el límite máximo de {GetMaxAllowedRetreads()} ciclos de renovado autorizados.";
        }

        if (tireAgeYears > 6)
        {
            return "RECHAZADO: Antigüedad del casco superior a 6 años desde fecha de fabricación DOT.";
        }

        if (casingInspectionResult.Contains("FATIGA", StringComparison.OrdinalIgnoreCase) ||
            casingInspectionResult.Contains("OXIDADO", StringComparison.OrdinalIgnoreCase) ||
            casingInspectionResult.Contains("SEPARACION", StringComparison.OrdinalIgnoreCase))
        {
            return "RECHAZADO: Daño estructural en cuerdas o liner incompatible con vulcanizado.";
        }

        return "CASCO_APTO_RENOVADO";
    }

    public string GenerateTireDigitalSeal(string tireCode, string unitPlate, string positionCode, decimal treadDepthMm, decimal pressurePsi, string technicianUsername, int companyId)
    {
        var rawData = $"{tireCode}|{unitPlate}|{positionCode}|{treadDepthMm:F1}|{pressurePsi:F0}|{technicianUsername}|{companyId}|DEFAULT";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class StrictProfileTireLifecycleTelemetryPolicy : ITireLifecycleTelemetryPolicy
{
    public decimal GetMinimumSteerTreadDepthMm() => 4.0m; 
    public decimal GetMinimumDriveTreadDepthMm() => 3.0m; 
    public int GetMaxAllowedRetreads() => 1; 
    public bool IsSteerRetreadAllowed() => false;
    public decimal GetPressureTolerancePsi() => 5.0m; 
    public int GetPlannedRotationKmInterval() => 20000; 
    public bool RequiresCtpatCavityInspection() => true; 
    public bool RequiresCryptographicDigitalSeal() => true;

    public string ValidateMounting(string positionCode, string axleFunction, string conditionStatus, decimal treadDepthMm, decimal currentPressurePsi, decimal nominalPressurePsi, bool isCtpatCleared)
    {
        var isSteer = axleFunction.Equals("DIRECCION", StringComparison.OrdinalIgnoreCase) ||
                      positionCode.StartsWith("E1-D", StringComparison.OrdinalIgnoreCase);

        if (isSteer)
        {
            if (!conditionStatus.Equals("NUEVA", StringComparison.OrdinalIgnoreCase))
            {
                return "ERROR_VTXSEC_SEGURIDAD: Prohibido estrictamente montar neumáticos renovados o usados en eje direccional en unidades Seguridad; exige casco virgen nuevo.";
            }

            if (treadDepthMm < GetMinimumSteerTreadDepthMm())
            {
                return $"ERROR_VTXSEC_PROFUNDIDAD: La profundidad de dibujo ({treadDepthMm:N1} mm) es inferior al umbral Seguridad para eje direccional ({GetMinimumSteerTreadDepthMm():N1} mm).";
            }
        }
        else
        {
            if (treadDepthMm < GetMinimumDriveTreadDepthMm())
            {
                return $"ERROR_VTXSEC_PROFUNDIDAD: La profundidad de dibujo ({treadDepthMm:N1} mm) es inferior al umbral estricto Seguridad ({GetMinimumDriveTreadDepthMm():N1} mm).";
            }

            if (conditionStatus.StartsWith("RENOVADA_2", StringComparison.OrdinalIgnoreCase) ||
                conditionStatus.StartsWith("RENOVADA_3", StringComparison.OrdinalIgnoreCase))
            {
                return "ERROR_VTXSEC_RENOVADO: Política Seguridad prohíbe más de un solo ciclo de renovado en flota de exportación.";
            }
        }

        if (RequiresCtpatCavityInspection() && !isCtpatCleared)
        {
            return "ERROR_VTXSEC_SEGURIDAD_CAVIDAD: Inspección de seguridad antiterrorista y contrabando en cavidad de ceja/rin pendiente; montaje bloqueado.";
        }

        var pressureDiff = Math.Abs(currentPressurePsi - nominalPressurePsi);
        if (pressureDiff > GetPressureTolerancePsi())
        {
            return $"ERROR_PRESION_ESTRICTA: La variación de presión ({pressureDiff:N1} PSI) excede la tolerancia estricta de ±{GetPressureTolerancePsi():N0} PSI autorizada para cruces Seguridad.";
        }

        return "MONTAJE_VALIDADO_CONFORME_VTXSEC";
    }

    public string EvaluateRetreadEligibility(int currentRetreadCount, int tireAgeYears, string casingInspectionResult)
    {
        if (currentRetreadCount >= GetMaxAllowedRetreads())
        {
            return $"RECHAZADO_VTXSEC: Política de alta seguridad Seguridad limita los cascos a un único ciclo de renovado ({GetMaxAllowedRetreads()}).";
        }

        if (tireAgeYears > 4)
        {
            return "RECHAZADO_VTXSEC: Antigüedad de casco superior a 4 años DOT; no apto para operaciones internacionales.";
        }

        if (!casingInspectionResult.Contains("SHEAROGRAPHY", StringComparison.OrdinalIgnoreCase) &&
            !casingInspectionResult.Contains("APROBADO", StringComparison.OrdinalIgnoreCase))
        {
            return "RECHAZADO_VTXSEC: Se exige certificación no destructiva por ultrasonido o shearography de la planta de renovado.";
        }

        return "CASCO_APTO_RENOVADO_PREMIUM";
    }

    public string GenerateTireDigitalSeal(string tireCode, string unitPlate, string positionCode, decimal treadDepthMm, decimal pressurePsi, string technicianUsername, int companyId)
    {
        var rawData = $"{tireCode}|{unitPlate}|{positionCode}|{treadDepthMm:F1}|{pressurePsi:F0}|{technicianUsername}|{companyId}|VTXSEC_CERTIFIED";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
