using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultHighwaySegmentPolicy : IHighwaySegmentPolicy
{
    public (bool IsAllowed, string? Reason) ValidateCriticalSegment(HighwaySegment segment)
    {

        if (segment.IsCriticalRoute && segment.DistanceKm > 1000m)
        {
            return (true, "Aviso: Tramo crítico de larga distancia; se sugiere asignación en doble turno.");
        }
        return (true, null);
    }

    public decimal CalculateFuelConsumptionLiters(decimal distanceKm, string vehicleConfiguration, bool isLoaded, bool isHazmat)
    {

        decimal efficiency = vehicleConfiguration.ToUpperInvariant().Contains("FULL")
            ? (isLoaded ? 2.1m : 2.7m)
            : (isLoaded ? 2.8m : 3.4m);

        if (efficiency <= 0) efficiency = 2.8m;
        return Math.Round(distanceKm / efficiency, 2);
    }

    public bool AllowTollFreeBypass(bool isCriticalRoute, bool isHazmat)
    {

        return !isCriticalRoute && !isHazmat;
    }

    public int GetMaxGeofenceRadiusMeters(GeographicHubType hubType)
    {
        return hubType switch
        {
            GeographicHubType.TERMINAL => 1000,
            GeographicHubType.PATIO => 800,
            GeographicHubType.CEDIS_CLIENTE => 500,
            GeographicHubType.GARITA_ADUANAL => 400,
            GeographicHubType.CASETA_PEAJE => 250,
            _ => 500
        };
    }

    public decimal GetOperatorPayMultiplier(HighwayMovementType movementType)
    {
        return movementType switch
        {
            HighwayMovementType.CARGADO => 1.0m,
            HighwayMovementType.VACIO => 0.85m,
            HighwayMovementType.POSICIONAMIENTO => 0.90m,
            HighwayMovementType.RETORNO => 0.85m,
            HighwayMovementType.TRANSITO_ADUANAL => 1.15m,
            _ => 1.0m
        };
    }
}

public class StrictProfileHighwaySegmentPolicy : IHighwaySegmentPolicy
{
    public (bool IsAllowed, string? Reason) ValidateCriticalSegment(HighwaySegment segment)
    {

        if (segment.IsCriticalRoute && segment.AvoidTollBooths)
        {
            return (false, "Política Seguridad: Rutas críticas de alta seguridad no pueden omitir autopistas de cuota certificadas.");
        }

        if (segment.IsHazmatCertified && string.IsNullOrWhiteSpace(segment.SctHighwayConfiguration))
        {
            return (false, "Política SCT/Hazmat: Los tramos con materiales peligrosos deben registrar la configuración SCT autorizada.");
        }

        return (true, null);
    }

    public decimal CalculateFuelConsumptionLiters(decimal distanceKm, string vehicleConfiguration, bool isLoaded, bool isHazmat)
    {

        decimal baseEfficiency = vehicleConfiguration.ToUpperInvariant().Contains("FULL")
            ? (isLoaded ? 2.0m : 2.5m)
            : (isLoaded ? 2.6m : 3.2m);

        if (isHazmat)
        {
            baseEfficiency *= 0.95m; 
        }

        if (baseEfficiency <= 0) baseEfficiency = 2.5m;
        return Math.Round(distanceKm / baseEfficiency, 2);
    }

    public bool AllowTollFreeBypass(bool isCriticalRoute, bool isHazmat)
    {

        return false;
    }

    public int GetMaxGeofenceRadiusMeters(GeographicHubType hubType)
    {

        return hubType switch
        {
            GeographicHubType.TERMINAL => 500,
            GeographicHubType.PATIO => 400,
            GeographicHubType.CEDIS_CLIENTE => 300,
            GeographicHubType.GARITA_ADUANAL => 250,
            GeographicHubType.CASETA_PEAJE => 150,
            _ => 300
        };
    }

    public decimal GetOperatorPayMultiplier(HighwayMovementType movementType)
    {

        return movementType switch
        {
            HighwayMovementType.CARGADO => 1.10m,
            HighwayMovementType.VACIO => 0.90m,
            HighwayMovementType.POSICIONAMIENTO => 0.95m,
            HighwayMovementType.RETORNO => 0.90m,
            HighwayMovementType.TRANSITO_ADUANAL => 1.30m,
            _ => 1.10m
        };
    }
}
