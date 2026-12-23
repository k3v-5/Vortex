using System;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public record EcmAuditCalculationResult(
    decimal OdometerDeviationPercentage,
    decimal FuelEfficiencyKmPerLiter,
    decimal ExcessFuelConsumedLiters,
    decimal CalculatedDeductionAmount,
    bool ExceedsTolerance,
    string RecommendedAuditStatus
);

public interface IEcmTelematicsAndGpsPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    decimal MaxAllowedOdometerDeviationPercentage { get; }
    decimal MaxHighwaySpeedLimitKmH { get; }
    decimal HardBrakingDecelerationThreshold { get; }
    decimal ReplacementCostHmacThreshold { get; }

    EcmAuditCalculationResult CalculateEcmAuditMetrics(
        decimal ecmKm,
        decimal gpsKm,
        decimal totalFuelLiters,
        decimal pumpFuelLiters,
        decimal unitCostPerLiter,
        bool driverResponsible
    );

    string EvaluateEngineEventSeverity(string eventType, decimal metricValue, int durationSeconds);

    bool RequiresHmacAuthorizationForReplacement(decimal replacementCost, string failureReason);

    string GenerateSecurityHmacToken(int requestId, int unitId, decimal replacementCost, string authorizedBy);
}

public class EcmTelematicsAndGpsDefaultPolicy : IEcmTelematicsAndGpsPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex Standard Fleet Telematics Policy";
    public decimal MaxAllowedOdometerDeviationPercentage => 3.5m;
    public decimal MaxHighwaySpeedLimitKmH => 95.0m;
    public decimal HardBrakingDecelerationThreshold => 12.0m;
    public decimal ReplacementCostHmacThreshold => 8000.0m;

    public EcmAuditCalculationResult CalculateEcmAuditMetrics(
        decimal ecmKm,
        decimal gpsKm,
        decimal totalFuelLiters,
        decimal pumpFuelLiters,
        decimal unitCostPerLiter,
        bool driverResponsible)
    {

        decimal baseKm = Math.Max(ecmKm, gpsKm);
        decimal deviationPercentage = 0m;
        if (baseKm > 0)
        {
            deviationPercentage = Math.Round(Math.Abs(ecmKm - gpsKm) / baseKm * 100m, 2);
        }

        decimal efficiency = 0m;
        if (totalFuelLiters > 0 && ecmKm > 0)
        {
            efficiency = Math.Round(ecmKm / totalFuelLiters, 2);
        }

        decimal excessLiters = 0m;
        if (pumpFuelLiters > totalFuelLiters)
        {
            excessLiters = Math.Round(pumpFuelLiters - totalFuelLiters, 2);
        }

        bool exceeds = deviationPercentage > MaxAllowedOdometerDeviationPercentage;
        decimal deductionAmount = 0m;
        string recommendedStatus = "Conciliated";

        if (exceeds && driverResponsible)
        {
            deductionAmount = Math.Round(excessLiters * unitCostPerLiter, 2);
            recommendedStatus = deductionAmount > 0 ? "AuthorizedDeduction" : "PendingReview";
        }
        else if (exceeds)
        {
            recommendedStatus = "Disputed";
        }

        return new EcmAuditCalculationResult(
            deviationPercentage,
            efficiency,
            excessLiters,
            deductionAmount,
            exceeds,
            recommendedStatus
        );
    }

    public string EvaluateEngineEventSeverity(string eventType, decimal metricValue, int durationSeconds)
    {
        return eventType switch
        {
            "ExcessiveSpeed" when metricValue >= 110.0m => "Critical",
            "ExcessiveSpeed" when metricValue >= MaxHighwaySpeedLimitKmH => "High",
            "HardBraking" when metricValue >= 15.0m => "Critical",
            "HardBraking" when metricValue >= HardBrakingDecelerationThreshold => "High",
            "HighCoolantTemperature" when metricValue >= 105.0m => "Critical",
            "HighCoolantTemperature" when metricValue >= 98.0m => "High",
            "LowOilPressure" when metricValue <= 15.0m => "Critical",
            "PanicButton" => "Critical",
            "LongIdlingWithoutMovement" when durationSeconds >= 3600 => "High",
            "LongIdlingWithoutMovement" when durationSeconds >= 1800 => "Medium",
            _ => "Medium"
        };
    }

    public bool RequiresHmacAuthorizationForReplacement(decimal replacementCost, string failureReason)
    {
        if (failureReason is "VandalismRobbery" or "AccidentDamage") return true;
        return replacementCost >= ReplacementCostHmacThreshold;
    }

    public string GenerateSecurityHmacToken(int requestId, int unitId, decimal replacementCost, string authorizedBy)
    {
        var raw = $"VTX-GPS-REP|Req:{requestId}|Unit:{unitId}|Cost:{replacementCost:F2}|By:{authorizedBy}";
        using var hmac = SHA256.Create();
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash);
    }
}

public class EcmTelematicsAndGpsSpecializedPolicy : IEcmTelematicsAndGpsPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Vortex Specialized HazMat Telematics Policy";
    public decimal MaxAllowedOdometerDeviationPercentage => 1.5m;
    public decimal MaxHighwaySpeedLimitKmH => 80.0m;
    public decimal HardBrakingDecelerationThreshold => 8.0m;
    public decimal ReplacementCostHmacThreshold => 3500.0m;

    public EcmAuditCalculationResult CalculateEcmAuditMetrics(
        decimal ecmKm,
        decimal gpsKm,
        decimal totalFuelLiters,
        decimal pumpFuelLiters,
        decimal unitCostPerLiter,
        bool driverResponsible)
    {
        decimal baseKm = Math.Max(ecmKm, gpsKm);
        decimal deviationPercentage = 0m;
        if (baseKm > 0)
        {
            deviationPercentage = Math.Round(Math.Abs(ecmKm - gpsKm) / baseKm * 100m, 2);
        }

        decimal efficiency = 0m;
        if (totalFuelLiters > 0 && ecmKm > 0)
        {
            efficiency = Math.Round(ecmKm / totalFuelLiters, 2);
        }

        decimal excessLiters = 0m;
        if (pumpFuelLiters > totalFuelLiters)
        {
            excessLiters = Math.Round(pumpFuelLiters - totalFuelLiters, 2);
        }

        bool exceeds = deviationPercentage > MaxAllowedOdometerDeviationPercentage;
        decimal deductionAmount = 0m;
        string recommendedStatus = "Conciliated";

        if (exceeds && driverResponsible)
        {
            deductionAmount = Math.Round(excessLiters * unitCostPerLiter, 2);
            recommendedStatus = deductionAmount > 0 ? "AuthorizedDeduction" : "PendingReview";
        }
        else if (exceeds)
        {
            recommendedStatus = "Disputed";
        }

        return new EcmAuditCalculationResult(
            deviationPercentage,
            efficiency,
            excessLiters,
            deductionAmount,
            exceeds,
            recommendedStatus
        );
    }

    public string EvaluateEngineEventSeverity(string eventType, decimal metricValue, int durationSeconds)
    {
        return eventType switch
        {
            "ExcessiveSpeed" when metricValue >= 85.0m => "Critical",
            "ExcessiveSpeed" when metricValue >= MaxHighwaySpeedLimitKmH => "High",
            "HardBraking" when metricValue >= 10.0m => "Critical",
            "HardBraking" when metricValue >= HardBrakingDecelerationThreshold => "High",
            "HighCoolantTemperature" when metricValue >= 99.0m => "Critical",
            "HighCoolantTemperature" when metricValue >= 94.0m => "High",
            "LowOilPressure" when metricValue <= 20.0m => "Critical",
            "PanicButton" => "Critical",
            "LongIdlingWithoutMovement" when durationSeconds >= 1800 => "Critical", 
            "LongIdlingWithoutMovement" when durationSeconds >= 600 => "High",
            _ => "Medium"
        };
    }

    public bool RequiresHmacAuthorizationForReplacement(decimal replacementCost, string failureReason)
    {

        if (failureReason is "VandalismRobbery" or "AccidentDamage" or "HardwareDefect") return true;
        return replacementCost >= ReplacementCostHmacThreshold;
    }

    public string GenerateSecurityHmacToken(int requestId, int unitId, decimal replacementCost, string authorizedBy)
    {
        var raw = $"VTX-HAZMAT-GPS-REP|Req:{requestId}|Unit:{unitId}|Cost:{replacementCost:F2}|By:{authorizedBy}";
        using var hmac = SHA256.Create();
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash);
    }
}
