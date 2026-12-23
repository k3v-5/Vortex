using System;

namespace Vortex.Domain.Policies;

public interface IReeferColdChainPolicy
{
    int CompanyId { get; }
    string CompanyName { get; }
    decimal GetAllowedTemperatureToleranceMargin(string cargoType);
    int GetMaxToleratedExcursionMinutesBeforeAlarm(string cargoType);
    bool IsCycleSentryStartStopAllowed(string cargoType);
    decimal GetStandardReeferFuelConsumptionRatePerHour();
    decimal GetFuelOverconsumptionToleranceBufferPercent();
    int GetMinimumPreCoolingMinutesRequired(string cargoType);
    bool RequiresInviolablePreCoolingCertificate();
    (bool IsCompliant, string Status, string Reason) EvaluateColdChainIntegrity(
        string cargoType,
        decimal setPointCelsius,
        decimal returnAirCelsius,
        int continuousDeviationMinutes);
    (decimal DifferenceLiters, decimal PenaltyAmount, string EfficiencyStatus) CalculateFuelEfficiencyAndSettlement(
        decimal totalHours,
        decimal loadedLiters,
        decimal fuelUnitPrice);
}

public class DefaultReeferColdChainPolicy : IReeferColdChainPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string CompanyName => "Vortex Transportes";

    public decimal GetAllowedTemperatureToleranceMargin(string cargoType)
    {

        return cargoType switch
        {
            "FARMACEUTICO_VACUNAS" => 1.5m,
            "HELADOS" => 2.0m,
            _ => 2.5m
        };
    }

    public int GetMaxToleratedExcursionMinutesBeforeAlarm(string cargoType)
    {
        return cargoType == "FARMACEUTICO_VACUNAS" ? 15 : 30;
    }

    public bool IsCycleSentryStartStopAllowed(string cargoType)
    {

        return cargoType switch
        {
            "CARNE_CONGELADA" => false,
            "HELADOS" => false,
            "FARMACEUTICO_VACUNAS" => false,
            _ => true
        };
    }

    public decimal GetStandardReeferFuelConsumptionRatePerHour() => 2.5m; 

    public decimal GetFuelOverconsumptionToleranceBufferPercent() => 10.0m; 

    public int GetMinimumPreCoolingMinutesRequired(string cargoType) => 45; 

    public bool RequiresInviolablePreCoolingCertificate() => false;

    public (bool IsCompliant, string Status, string Reason) EvaluateColdChainIntegrity(
        string cargoType,
        decimal setPointCelsius,
        decimal returnAirCelsius,
        int continuousDeviationMinutes)
    {
        var tolerance = GetAllowedTemperatureToleranceMargin(cargoType);
        var maxMinutes = GetMaxToleratedExcursionMinutesBeforeAlarm(cargoType);
        var delta = Math.Abs(returnAirCelsius - setPointCelsius);

        if (delta <= tolerance)
        {
            return (true, "OPTIMA", $"Temperatura en rango óptimo ({returnAirCelsius:F1}°C vs consigna {setPointCelsius:F1}°C).");
        }

        if (continuousDeviationMinutes < maxMinutes)
        {
            return (true, "ALERTA_PREVENTIVA", $"Desviación temporal de {delta:F1}°C durante {continuousDeviationMinutes} min (máximo permitido {maxMinutes} min).");
        }

        return (false, "EXCURSION_TERMICA_CRITICA", $"Excursión térmica crítica de {delta:F1}°C superando el umbral de {maxMinutes} minutos continuos. Riesgo de merma.");
    }

    public (decimal DifferenceLiters, decimal PenaltyAmount, string EfficiencyStatus) CalculateFuelEfficiencyAndSettlement(
        decimal totalHours,
        decimal loadedLiters,
        decimal fuelUnitPrice)
    {
        var rate = GetStandardReeferFuelConsumptionRatePerHour();
        var expectedLiters = totalHours * rate;
        var diff = loadedLiters - expectedLiters;
        var toleranceBufferLiters = expectedLiters * (GetFuelOverconsumptionToleranceBufferPercent() / 100.0m);

        if (diff <= toleranceBufferLiters)
        {
            return (diff, 0.0m, "CONSUMO_NORMAL");
        }

        var excessOverTolerance = diff - toleranceBufferLiters;
        var penalty = excessOverTolerance * fuelUnitPrice;
        return (diff, Math.Round(penalty, 2), "DESCUENTO_NOMINA_OPERADOR");
    }
}

public class StrictProfileReeferColdChainPolicy : IReeferColdChainPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string CompanyName => "Vortex Logistics (Seguridad / FDA FSMA)";

    public decimal GetAllowedTemperatureToleranceMargin(string cargoType)
    {

        return cargoType switch
        {
            "FARMACEUTICO_VACUNAS" => 0.5m,
            "HELADOS" => 1.0m,
            _ => 1.0m
        };
    }

    public int GetMaxToleratedExcursionMinutesBeforeAlarm(string cargoType)
    {
        return cargoType == "FARMACEUTICO_VACUNAS" ? 5 : 10;
    }

    public bool IsCycleSentryStartStopAllowed(string cargoType)
    {

        return false;
    }

    public decimal GetStandardReeferFuelConsumptionRatePerHour() => 2.5m;

    public decimal GetFuelOverconsumptionToleranceBufferPercent() => 0.0m; 

    public int GetMinimumPreCoolingMinutesRequired(string cargoType) => 90; 

    public bool RequiresInviolablePreCoolingCertificate() => true;

    public (bool IsCompliant, string Status, string Reason) EvaluateColdChainIntegrity(
        string cargoType,
        decimal setPointCelsius,
        decimal returnAirCelsius,
        int continuousDeviationMinutes)
    {
        var tolerance = GetAllowedTemperatureToleranceMargin(cargoType);
        var maxMinutes = GetMaxToleratedExcursionMinutesBeforeAlarm(cargoType);
        var delta = Math.Abs(returnAirCelsius - setPointCelsius);

        if (delta <= tolerance)
        {
            return (true, "OPTIMA", $"Temperatura bajo estricto cumplimiento FSMA ({returnAirCelsius:F1}°C vs consigna {setPointCelsius:F1}°C).");
        }

        if (continuousDeviationMinutes < maxMinutes)
        {
            return (true, "ALERTA_PREVENTIVA", $"Pre-alerta de variación térmica de {delta:F1}°C durante {continuousDeviationMinutes} min.");
        }

        return (false, "EXCURSION_TERMICA_CRITICA", $"VIOLACIÓN FSMA / CADENA DE FRÍO: Desviación de {delta:F1}°C por {continuousDeviationMinutes} min. Notificación automática a aseguradora.");
    }

    public (decimal DifferenceLiters, decimal PenaltyAmount, string EfficiencyStatus) CalculateFuelEfficiencyAndSettlement(
        decimal totalHours,
        decimal loadedLiters,
        decimal fuelUnitPrice)
    {
        var rate = GetStandardReeferFuelConsumptionRatePerHour();
        var expectedLiters = totalHours * rate;
        var diff = loadedLiters - expectedLiters;

        if (diff <= 0.0m)
        {
            return (diff, 0.0m, "CONSUMO_NORMAL");
        }

        var penalty = diff * fuelUnitPrice;
        return (diff, Math.Round(penalty, 2), "DESCUENTO_NOMINA_OPERADOR");
    }
}
