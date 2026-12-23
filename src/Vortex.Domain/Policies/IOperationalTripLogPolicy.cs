using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IOperationalTripLogPolicy
{
    decimal MaxTemperatureDeviationCelsius { get; }
    bool RequireGpsCoordinatesOnCheckpoint { get; }
    bool RequireStrictPositiveOdometerDelta { get; }
    bool RequireCompletedLoadingUnloadingToFinishRoute { get; }

    bool IsTemperatureSafe(decimal targetTemperature, decimal currentTemperature);
    (bool IsValid, string Message) ValidateOdometer(int currentOdometer, int newOdometer, decimal? maxSegmentKm = null);
    (bool CanFinish, string Message) ValidateRouteClosure(TripLog tripLog);
}
