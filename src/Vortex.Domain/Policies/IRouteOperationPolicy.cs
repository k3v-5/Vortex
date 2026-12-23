using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IRouteOperationPolicy
{
    int TenantId { get; }
    string PolicyName { get; }
    double MaxGeofenceDeviationMeters { get; }
    decimal MaxHighwaySpeedKmH { get; }
    bool StrictRestStopCertificationRequired { get; }
    bool NightDrivingProhibitedWithoutEscort { get; }

    (bool IsValid, string Message) ValidateRouteCreation(OperationalRoute route);
    (bool IsValid, string Message) ValidateGeofenceDeviation(double deviationMeters, bool isSecurityCorridor);
    (bool IsValid, string Message) ValidateSpeedCompliance(decimal speedKmH, string vehicleType);
    (bool IsValid, string Message) IsRestStopAuthorized(RouteCheckpoint checkpoint);
    (bool IsValid, string Message) ValidateTransitSchedule(string departureTime, bool isHighRiskRoute, bool hasArmedEscort);
    string GenerateDigitalSeal(OperationalRoute route);
}

public class DefaultRouteOperationPolicy : IRouteOperationPolicy
{
    public int TenantId => 1;
    public string PolicyName => "Política Estándar - Operación Logística";
    public double MaxGeofenceDeviationMeters => 2000.0;
    public decimal MaxHighwaySpeedKmH => 95.0m;
    public bool StrictRestStopCertificationRequired => false;
    public bool NightDrivingProhibitedWithoutEscort => false;

    public (bool IsValid, string Message) ValidateRouteCreation(OperationalRoute route)
    {
        if (string.IsNullOrWhiteSpace(route.RouteCode))
            return (false, "El código de ruta es obligatorio.");

        if (string.IsNullOrWhiteSpace(route.Name))
            return (false, "El nombre descriptivo de la ruta es obligatorio.");

        if (route.OriginLocationId <= 0 || route.DestinationLocationId <= 0)
            return (false, "El origen y destino de la ruta deben ser localidades válidas.");

        if (route.DistanceKm <= 0)
            return (false, "La distancia de la ruta debe ser mayor a 0 km.");

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateGeofenceDeviation(double deviationMeters, bool isSecurityCorridor)
    {
        if (deviationMeters > MaxGeofenceDeviationMeters)
        {
            return (false,
                $"Desviación excesiva de ruta ({deviationMeters:F0}m). La tolerancia máxima estándar es de {MaxGeofenceDeviationMeters:F0}m.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateSpeedCompliance(decimal speedKmH, string vehicleType)
    {
        if (speedKmH > MaxHighwaySpeedKmH)
        {
            return (false,
                $"Exceso de velocidad registrado: {speedKmH:F1} km/h. Límite máximo autorizado: {MaxHighwaySpeedKmH} km/h.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) IsRestStopAuthorized(RouteCheckpoint checkpoint)
    {
        if (checkpoint.CheckpointType != "AuthorizedRestStop")
            return (true, string.Empty);

        if (!checkpoint.HasSafeParking)
        {
            return (false, "El paradero debe contar con estacionamiento seguro habilitado.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateTransitSchedule(string departureTime, bool isHighRiskRoute, bool hasArmedEscort)
    {

        return (true, string.Empty);
    }

    public string GenerateDigitalSeal(OperationalRoute route)
    {
        var rawData = $"{route.CompanyId}|{route.RouteCode}|{route.DistanceKm}|{route.OriginLocationId}|{route.DestinationLocationId}|{route.StandardTollCost}|{route.CreatedAtUtc:O}";
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return $"STD-{Convert.ToHexString(hashBytes)}";
    }
}

public class StrictProfileRouteOperationPolicy : IRouteOperationPolicy
{
    public int TenantId => 2;
    public string PolicyName => "Política Especializada - Operación Crítica Seguridad y Alto Valor";
    public double MaxGeofenceDeviationMeters => 300.0;
    public decimal MaxHighwaySpeedKmH => 80.0m;
    public bool StrictRestStopCertificationRequired => true;
    public bool NightDrivingProhibitedWithoutEscort => true;

    public (bool IsValid, string Message) ValidateRouteCreation(OperationalRoute route)
    {
        if (string.IsNullOrWhiteSpace(route.RouteCode))
            return (false, "El código de ruta es obligatorio.");

        if (string.IsNullOrWhiteSpace(route.Name))
            return (false, "El nombre descriptivo de la ruta es obligatorio.");

        if (route.OriginLocationId <= 0 || route.DestinationLocationId <= 0)
            return (false, "El origen y destino de la ruta deben ser localidades válidas.");

        if (route.DistanceKm <= 0)
            return (false, "La distancia de la ruta debe ser mayor a 0 km.");

        if (string.IsNullOrWhiteSpace(route.SctAuthorizedRouteCode))
            return (false, "Se requiere clave oficial de tramo SCT autorizada (SCT-FED-*).");

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateGeofenceDeviation(double deviationMeters, bool isSecurityCorridor)
    {
        double maxAllowed = isSecurityCorridor ? 300.0 : 500.0;
        if (deviationMeters > maxAllowed)
        {
            return (false,
                $"ALERTA Seguridad: Desviación crítica de corredor ({deviationMeters:F0}m supera límite estricto de {maxAllowed:F0}m). Protocolo de inmovilización y alerta activado.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateSpeedCompliance(decimal speedKmH, string vehicleType)
    {
        if (speedKmH > MaxHighwaySpeedKmH)
        {
            return (false,
                $"BLOQUEO Seguridad: Velocidad telemetría {speedKmH:F1} km/h excede el límite estricto de {MaxHighwaySpeedKmH} km/h para unidades de alto valor.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) IsRestStopAuthorized(RouteCheckpoint checkpoint)
    {
        if (checkpoint.CheckpointType != "AuthorizedRestStop")
            return (true, string.Empty);

        if (!checkpoint.HasArmedSecurityGuard || !checkpoint.HasCctvSurveillance || !checkpoint.HasSafeParking)
        {
            return (false,
                $"Paradero '{checkpoint.Name}' no certificado por Seguridad: requiere vigilancia armada, CCTV 24/7 y barda perimetral.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateTransitSchedule(string departureTime, bool isHighRiskRoute, bool hasArmedEscort)
    {
        if (!isHighRiskRoute)
            return (true, string.Empty);

        if (TimeOnly.TryParse(departureTime, out var time))
        {
            var isNight = (time >= new TimeOnly(22, 0) || time < new TimeOnly(5, 0));
            if (isNight && !hasArmedEscort)
            {
                return (false,
                    "RESTRICCIÓN Seguridad: Prohibido transitar en ruta de alto riesgo entre 22:00 y 05:00 hrs sin unidad de escolta armada.");
            }
        }

        return (true, string.Empty);
    }

    public string GenerateDigitalSeal(OperationalRoute route)
    {
        const string cTpatSalt = "VTXSEC-CORRIDOR-AUTH-2026";
        var rawData = $"{cTpatSalt}|{route.CompanyId}|{route.RouteCode}|{route.SctAuthorizedRouteCode}|{route.DistanceKm}|{route.OriginLocationId}|{route.DestinationLocationId}|{route.CreatedAtUtc:O}";
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return $"VTXSEC-{Convert.ToHexString(hashBytes)}";
    }
}
