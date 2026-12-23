using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFuelDieselPolicy : IFuelDieselPolicy
{
    public (bool IsValid, string Reason) ValidateOdometerProgression(decimal priorOdometer, decimal currentOdometer)
    {
        if (priorOdometer <= 0) return (true, "Odómetro inicial no registrado previamente.");
        if (currentOdometer < priorOdometer)
        {
            return (false, $"El odómetro actual ({currentOdometer} km) no puede ser menor al anterior ({priorOdometer} km).");
        }
        if (currentOdometer - priorOdometer > 3500)
        {
            return (true, "Advertencia: Salto de odómetro mayor a 3,500 km en un solo evento.");
        }
        return (true, "Odómetro en rango operativo regular.");
    }

    public (bool IsValid, string Severity, decimal VariancePct) ValidateEfficiencyVariance(decimal expectedEfficiency, decimal actualEfficiency)
    {
        if (expectedEfficiency <= 0 || actualEfficiency <= 0)
        {
            return (true, "NORMAL", 0m);
        }

        var variance = Math.Abs(actualEfficiency - expectedEfficiency) / expectedEfficiency * 100m;

        if (actualEfficiency < 1.8m || variance > 25m)
        {
            return (false, "ROBO_POTENCIAL", Math.Round(variance, 2));
        }
        if (variance > 12m)
        {
            return (true, "ALERTA", Math.Round(variance, 2));
        }

        return (true, "NORMAL", Math.Round(variance, 2));
    }

    public (bool IsValid, string Reason) ValidateInvoiceTolerance(decimal contractedAmount, decimal invoicedAmount)
    {
        if (contractedAmount <= 0) return (true, "Sin precio contrato base.");
        var diff = Math.Abs(invoicedAmount - contractedAmount);
        var pct = (diff / contractedAmount) * 100m;

        if (pct > 2.0m)
        {
            return (false, $"La factura presenta una discrepancia del {pct:N2}% sobre el importe pactado (${contractedAmount:N2} vs ${invoicedAmount:N2}), excediendo el 2% de tolerancia estándar.");
        }

        return (true, "Importe dentro del umbral de tolerancia.");
    }

    public (bool IsValid, string Reason) ValidateMaxTankCapacity(string vehicleType, decimal litersRequested)
    {
        var upper = (vehicleType ?? string.Empty).ToUpperInvariant();
        decimal maxCapacity = (upper.Contains("TRACTO") || upper.StartsWith("TR-") || upper.Contains("KENWORTH") || upper.Contains("FREIGHTLINER") || upper.Contains("VOLVO") || upper.Contains("INTERNATIONAL")) ? 1200m : 500m;
        if (litersRequested > maxCapacity)
        {
            return (false, $"Los litros solicitados ({litersRequested} L) exceden la capacidad volumétrica máxima de la unidad ({maxCapacity} L).");
        }
        return (true, "Capacidad de tanque válida.");
    }
}

public class StrictProfileFuelDieselPolicy : IFuelDieselPolicy
{
    public (bool IsValid, string Reason) ValidateOdometerProgression(decimal priorOdometer, decimal currentOdometer)
    {
        if (priorOdometer <= 0) return (true, "Odómetro inicial no registrado.");
        if (currentOdometer <= priorOdometer)
        {
            return (false, $"Seguridad / Telemetría Estricta: El odómetro debe ser estrictamente progresivo ({currentOdometer} <= {priorOdometer}).");
        }
        if (currentOdometer - priorOdometer > 2000)
        {
            return (false, "Seguridad: Salto de odómetro excede 2,000 km sin bitácora intermedia.");
        }
        return (true, "Odómetro certificado.");
    }

    public (bool IsValid, string Severity, decimal VariancePct) ValidateEfficiencyVariance(decimal expectedEfficiency, decimal actualEfficiency)
    {
        if (expectedEfficiency <= 0 || actualEfficiency <= 0)
        {
            return (true, "NORMAL", 0m);
        }

        var variance = Math.Abs(actualEfficiency - expectedEfficiency) / expectedEfficiency * 100m;

        if (actualEfficiency < 2.2m || variance > 10m)
        {
            return (false, "ROBO_POTENCIAL", Math.Round(variance, 2));
        }
        if (variance > 5m)
        {
            return (true, "ALERTA", Math.Round(variance, 2));
        }

        return (true, "NORMAL", Math.Round(variance, 2));
    }

    public (bool IsValid, string Reason) ValidateInvoiceTolerance(decimal contractedAmount, decimal invoicedAmount)
    {
        if (invoicedAmount > contractedAmount)
        {
            return (false, $"Tolerancia Cero: El importe facturado (${invoicedAmount:N2}) supera el contrato acordado (${contractedAmount:N2}).");
        }
        return (true, "Importe validado con tolerancia cero.");
    }

    public (bool IsValid, string Reason) ValidateMaxTankCapacity(string vehicleType, decimal litersRequested)
    {
        decimal maxCapacity = 1000m;
        if (litersRequested > maxCapacity)
        {
            return (false, $"Tope Seguridad: Cargas mayores a {maxCapacity} L requieren autorización gerencial.");
        }
        return (true, "Volumen en regla.");
    }
}
