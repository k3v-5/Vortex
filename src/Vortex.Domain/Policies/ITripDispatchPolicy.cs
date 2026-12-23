using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITripDispatchPolicy
{
    bool CanDispatchWithoutInvoicedCartaPorte { get; }
    bool RequiresMandatorySecuritySealInspection { get; }
    int MaxDepartureDelayToleranceMinutes { get; }

    bool IsDispatchAllowed(TripDispatchAuthorization dispatch, out string validationError);
    bool IsYardDepartureAllowed(YardExpressDeparture departure, out string validationError);
}

public class DefaultTripDispatchPolicy : ITripDispatchPolicy
{

    public bool CanDispatchWithoutInvoicedCartaPorte => true;
    public bool RequiresMandatorySecuritySealInspection => false;
    public int MaxDepartureDelayToleranceMinutes => 120;

    public bool IsDispatchAllowed(TripDispatchAuthorization dispatch, out string validationError)
    {
        if (dispatch == null)
        {
            validationError = "El despacho no puede ser nulo.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(dispatch.TractorUnitCode))
        {
            validationError = "Debe asignar una unidad tractora para liberar el despacho.";
            return false;
        }

        if (dispatch.DriverEmployeeId <= 0)
        {
            validationError = "Debe asignar un operador capacitado para el despacho.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public bool IsYardDepartureAllowed(YardExpressDeparture departure, out string validationError)
    {
        if (departure == null)
        {
            validationError = "El registro de salida de caseta no puede ser nulo.";
            return false;
        }

        if (departure.DepartureOdometerKm <= 0)
        {
            validationError = "El odómetro de salida debe ser mayor a 0 km.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }
}

public class StrictProfileTripDispatchPolicy : ITripDispatchPolicy
{

    public bool CanDispatchWithoutInvoicedCartaPorte => false;
    public bool RequiresMandatorySecuritySealInspection => true;
    public int MaxDepartureDelayToleranceMinutes => 30;

    public bool IsDispatchAllowed(TripDispatchAuthorization dispatch, out string validationError)
    {
        if (dispatch == null)
        {
            validationError = "El despacho no puede ser nulo.";
            return false;
        }

        if (!dispatch.CartaPorteInvoiced || string.IsNullOrWhiteSpace(dispatch.CartaPorteFiscalUuid))
        {
            validationError = "Regla DESPACHARSINTIMBRARFACTURA activa: es mandatorio contar con CFDI 4.0 y Complemento Carta Porte 3.1 timbrado ante el SAT antes de autorizar el despacho.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(dispatch.SecuritySealNumber1))
        {
            validationError = "Es mandatorio registrar el número de sello de seguridad fiscal ISO 17712 antes de liberar el despacho.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(dispatch.TractorUnitCode) || string.IsNullOrWhiteSpace(dispatch.Trailer1Code))
        {
            validationError = "Tanto el tractocamión como el remolque deben estar formalmente asignados e inspeccionados.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public bool IsYardDepartureAllowed(YardExpressDeparture departure, out string validationError)
    {
        if (departure == null)
        {
            validationError = "El registro de salida de caseta no puede ser nulo.";
            return false;
        }

        if (departure.DepartureOdometerKm <= 0)
        {
            validationError = "El odómetro de salida debe ser estrictamente registrado y mayor a 0.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(departure.SecuritySealNumber))
        {
            validationError = "No se permite la salida de patio sin verificación física de sello de seguridad en caseta.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }
}
