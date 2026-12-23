using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultOperationalTripLogPolicy : IOperationalTripLogPolicy
{
    public decimal MaxTemperatureDeviationCelsius => 3.0m;
    public bool RequireGpsCoordinatesOnCheckpoint => false;
    public bool RequireStrictPositiveOdometerDelta => false;
    public bool RequireCompletedLoadingUnloadingToFinishRoute => true;

    public bool IsTemperatureSafe(decimal targetTemperature, decimal currentTemperature)
    {
        var deviation = Math.Abs(currentTemperature - targetTemperature);
        return deviation <= MaxTemperatureDeviationCelsius;
    }

    public (bool IsValid, string Message) ValidateOdometer(int currentOdometer, int newOdometer, decimal? maxSegmentKm = null)
    {
        if (newOdometer < currentOdometer)
        {
            return (false, $"El nuevo odómetro ({newOdometer:N0} km) no puede ser menor al actual registrado ({currentOdometer:N0} km).");
        }

        var delta = newOdometer - currentOdometer;
        if (maxSegmentKm.HasValue && delta > maxSegmentKm.Value * 1.5m)
        {
            return (false, $"El incremento de odómetro ({delta:N0} km) supera anormalmente la distancia estimada del segmento ({maxSegmentKm.Value:N0} km).");
        }

        return (true, string.Empty);
    }

    public (bool CanFinish, string Message) ValidateRouteClosure(TripLog tripLog)
    {
        if (tripLog.IsRouteFinished)
        {
            return (false, "La ruta ya ha sido marcada previamente como concluida (Fin de Ruta).");
        }

        if (RequireCompletedLoadingUnloadingToFinishRoute && (!tripLog.IsLoadingCompleted || !tripLog.IsUnloadingCompleted))
        {
            return (false, "Para liberar el Fin de Ruta se requiere haber confirmado los estatus de Carga y Descarga.");
        }

        if (tripLog.CurrentStatus == OperationalTripStatus.TRUNCADO)
        {
            return (false, "No se puede cerrar una ruta en estatus TRUNCADO sin reasignación.");
        }

        return (true, string.Empty);
    }
}

public class StrictProfileOperationalTripLogPolicy : IOperationalTripLogPolicy
{
    public decimal MaxTemperatureDeviationCelsius => 1.0m;
    public bool RequireGpsCoordinatesOnCheckpoint => true;
    public bool RequireStrictPositiveOdometerDelta => true;
    public bool RequireCompletedLoadingUnloadingToFinishRoute => true;

    public bool IsTemperatureSafe(decimal targetTemperature, decimal currentTemperature)
    {
        var deviation = Math.Abs(currentTemperature - targetTemperature);
        return deviation <= MaxTemperatureDeviationCelsius;
    }

    public (bool IsValid, string Message) ValidateOdometer(int currentOdometer, int newOdometer, decimal? maxSegmentKm = null)
    {
        if (newOdometer <= currentOdometer && RequireStrictPositiveOdometerDelta)
        {
            return (false, $"Auditoría estricta: El odómetro debe ser estrictamente mayor al anterior ({currentOdometer:N0} km). Registrado: {newOdometer:N0} km.");
        }

        var delta = newOdometer - currentOdometer;
        if (maxSegmentKm.HasValue && delta > maxSegmentKm.Value * 1.25m)
        {
            return (false, $"Auditoría estricta: El incremento ({delta:N0} km) excede la tolerancia permitida (+25%) de la ruta programada.");
        }

        return (true, string.Empty);
    }

    public (bool CanFinish, string Message) ValidateRouteClosure(TripLog tripLog)
    {
        if (tripLog.IsRouteFinished)
        {
            return (false, "La ruta ya ha sido cerrada formalmente.");
        }

        if (!tripLog.IsLoadingCompleted)
        {
            return (false, "Auditoría estricta: Falta confirmación de carga completada con evidencia.");
        }

        if (!tripLog.IsUnloadingCompleted)
        {
            return (false, "Auditoría estricta: Falta confirmación de descarga completada en destino.");
        }

        if (tripLog.IsRefrigerated && tripLog.CurrentTemperatureCelsius.HasValue && tripLog.TargetTemperatureCelsius.HasValue)
        {
            if (!IsTemperatureSafe(tripLog.TargetTemperatureCelsius.Value, tripLog.CurrentTemperatureCelsius.Value))
            {
                return (false, $"Auditoría de Cadena de Frío: La temperatura actual ({tripLog.CurrentTemperatureCelsius.Value:N1}°C) está fuera del rango estricto de {tripLog.TargetTemperatureCelsius.Value:N1}°C ± {MaxTemperatureDeviationCelsius}°C.");
            }
        }

        return (true, string.Empty);
    }
}
