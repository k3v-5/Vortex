using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ICartaPorte31Policy
{
    bool RequiresEnvironmentalInsurance(bool hasHazardousMaterial);
    bool RequiresCargoInsurance(decimal totalGoodsValueMxn);
    bool RequiresGeoreferencedCoordinates();
    bool ValidateLocalDistanceExemption(decimal federalDistanceKm);
    (bool IsValid, string? ErrorMessage) ValidateVehicleWeights(decimal tareWeightKg, decimal payloadWeightKg, decimal grossWeightKg);
    (bool IsValid, string? ErrorMessage) ValidateTrailersConfiguration(string vehicleConfigSat, bool hasTrailer1, string? trailer1Subtype, bool hasTrailer2, string? trailer2Subtype);
    (bool IsValid, string? ErrorMessage) ValidateLocations(IReadOnlyList<CartaPorteLocationDetail> locations);
}

public class DefaultCartaPorte31Policy : ICartaPorte31Policy
{
    public bool RequiresEnvironmentalInsurance(bool hasHazardousMaterial)
    {

        return hasHazardousMaterial;
    }

    public bool RequiresCargoInsurance(decimal totalGoodsValueMxn)
    {

        return totalGoodsValueMxn >= 1000000m;
    }

    public bool RequiresGeoreferencedCoordinates()
    {

        return false;
    }

    public bool ValidateLocalDistanceExemption(decimal federalDistanceKm)
    {

        return federalDistanceKm >= 30m;
    }

    public (bool IsValid, string? ErrorMessage) ValidateVehicleWeights(decimal tareWeightKg, decimal payloadWeightKg, decimal grossWeightKg)
    {
        if (payloadWeightKg <= 0)
            return (false, "El peso de la carga a transportar debe ser mayor a 0 kg.");

        if (grossWeightKg <= 0)
            return (false, "El peso bruto vehicular total debe ser mayor a 0 kg.");

        if (grossWeightKg > 75500m)
            return (false, $"El peso bruto vehicular ({grossWeightKg:N0} kg) excede el límite máximo federal de la NOM-012-SCT (75,500 kg).");

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateTrailersConfiguration(string vehicleConfigSat, bool hasTrailer1, string? trailer1Subtype, bool hasTrailer2, string? trailer2Subtype)
    {
        if (vehicleConfigSat.StartsWith("T3S2R", StringComparison.OrdinalIgnoreCase) || vehicleConfigSat.StartsWith("T3S1R", StringComparison.OrdinalIgnoreCase))
        {
            if (!hasTrailer1 || !hasTrailer2)
                return (false, "Para configuración de tractocamión articulado doble (Full), es obligatorio declarar ambos remolques.");
        }
        else if (vehicleConfigSat.StartsWith("T3S", StringComparison.OrdinalIgnoreCase) || vehicleConfigSat.StartsWith("T2S", StringComparison.OrdinalIgnoreCase))
        {
            if (!hasTrailer1)
                return (false, "Para configuración articulada sencilla (Semirremolque), es obligatorio declarar el primer remolque.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateLocations(IReadOnlyList<CartaPorteLocationDetail> locations)
    {
        if (locations == null || locations.Count < 2)
            return (false, "El complemento Carta Porte 3.1 debe contener al menos dos ubicaciones (un origen y un destino).");

        var hasOrigin = false;
        var hasFinalDestination = false;

        foreach (var loc in locations)
        {
            if (loc.LocationType == CartaPorteLocationType.Origen) hasOrigin = true;
            if (loc.LocationType == CartaPorteLocationType.DestinoFinal) hasFinalDestination = true;

            if (string.IsNullOrWhiteSpace(loc.PostalCode) || loc.PostalCode.Length != 5)
                return (false, $"La ubicación '{loc.LocationName}' tiene un código postal inválido ('{loc.PostalCode}'). Debe contener 5 dígitos.");
        }

        if (!hasOrigin)
            return (false, "No se ha definido ninguna ubicación de tipo 'Origen'.");

        if (!hasFinalDestination)
            return (false, "No se ha definido ninguna ubicación de tipo 'DestinoFinal'.");

        return (true, null);
    }
}

public class StrictProfileCartaPorte31Policy : ICartaPorte31Policy
{
    public bool RequiresEnvironmentalInsurance(bool hasHazardousMaterial)
    {
        return true;
    }

    public bool RequiresCargoInsurance(decimal totalGoodsValueMxn)
    {
        return true;
    }

    public bool RequiresGeoreferencedCoordinates()
    {
        return true;
    }

    public bool ValidateLocalDistanceExemption(decimal federalDistanceKm)
    {
        return true;
    }

    public (bool IsValid, string? ErrorMessage) ValidateVehicleWeights(decimal tareWeightKg, decimal payloadWeightKg, decimal grossWeightKg)
    {
        if (payloadWeightKg <= 0)
            return (false, "El peso de la mercancía debe ser mayor a 0 kg.");

        if (grossWeightKg <= 0)
            return (false, "El peso bruto vehicular debe estar registrado.");

        if (grossWeightKg > 72000m)
            return (false, $"El peso bruto vehicular ({grossWeightKg:N0} kg) excede la política de seguridad estricta (72,000 kg).");

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateTrailersConfiguration(string vehicleConfigSat, bool hasTrailer1, string? trailer1Subtype, bool hasTrailer2, string? trailer2Subtype)
    {
        if (vehicleConfigSat.StartsWith("T3S2R", StringComparison.OrdinalIgnoreCase) || vehicleConfigSat.StartsWith("T3S1R", StringComparison.OrdinalIgnoreCase))
        {
            if (!hasTrailer1 || !hasTrailer2)
                return (false, "Configuración Full requiere registrar Remolque 1 y Remolque 2.");

            if (string.IsNullOrWhiteSpace(trailer1Subtype) || string.IsNullOrWhiteSpace(trailer2Subtype))
                return (false, "Es mandatorio especificar el subtipo SAT de ambos remolques en configuración Full.");
        }
        else if (vehicleConfigSat.StartsWith("T3S", StringComparison.OrdinalIgnoreCase) || vehicleConfigSat.StartsWith("T2S", StringComparison.OrdinalIgnoreCase))
        {
            if (!hasTrailer1)
                return (false, "Se requiere remolque registrado.");

            if (string.IsNullOrWhiteSpace(trailer1Subtype))
                return (false, "Es mandatorio registrar el subtipo SAT del remolque.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateLocations(IReadOnlyList<CartaPorteLocationDetail> locations)
    {
        if (locations == null || locations.Count < 2)
            return (false, "El viaje debe tener al menos un Origen y un Destino Final.");

        var hasOrigin = false;
        var hasFinalDestination = false;

        foreach (var loc in locations)
        {
            if (loc.LocationType == CartaPorteLocationType.Origen) hasOrigin = true;
            if (loc.LocationType == CartaPorteLocationType.DestinoFinal) hasFinalDestination = true;

            if (string.IsNullOrWhiteSpace(loc.PostalCode) || loc.PostalCode.Length != 5)
                return (false, $"Código postal inválido en '{loc.LocationName}'.");

            if (string.IsNullOrWhiteSpace(loc.RfcRemitenteDestinatario) || loc.RfcRemitenteDestinatario.Length < 12)
                return (false, $"RFC de remitente/destinatario obligatorio en '{loc.LocationName}'.");

            if (loc.Latitude == null || loc.Longitude == null)
                return (false, $"Coordenadas GPS (Latitud/Longitud) son obligatorias para la ubicación '{loc.LocationName}'.");
        }

        if (!hasOrigin || !hasFinalDestination)
            return (false, "Debe existir al menos un Origen y un Destino Final formalmente definidos.");

        return (true, null);
    }
}
