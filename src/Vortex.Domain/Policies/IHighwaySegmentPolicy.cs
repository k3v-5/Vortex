using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IHighwaySegmentPolicy
{
        (bool IsAllowed, string? Reason) ValidateCriticalSegment(HighwaySegment segment);

        decimal CalculateFuelConsumptionLiters(decimal distanceKm, string vehicleConfiguration, bool isLoaded, bool isHazmat);

        bool AllowTollFreeBypass(bool isCriticalRoute, bool isHazmat);

        int GetMaxGeofenceRadiusMeters(GeographicHubType hubType);

        decimal GetOperatorPayMultiplier(HighwayMovementType movementType);
}
