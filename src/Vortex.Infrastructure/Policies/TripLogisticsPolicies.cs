using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTripLogisticsPolicy : ITripLogisticsPolicy
{
    public bool ValidateEmptyLegAuthorization(TripEmptyLegRecord leg, out string error)
    {
        error = string.Empty;
        if (leg == null)
        {
            error = "El registro de tramo en vacío no puede ser nulo.";
            return false;
        }

        if (leg.AuthorizedKm < 0)
        {
            error = "El kilometraje autorizado no puede ser negativo.";
            return false;
        }

        if (leg.AuthorizedKm > 150 && !leg.IsAuthorized)
        {
            error = $"Un tramo en vacío mayor a 150 km ({leg.AuthorizedKm} km) requiere autorización gerencial formal de tráfico.";
            return false;
        }

        return true;
    }

    public bool ValidateMasterLogActivation(TripMasterLog log, out string error)
    {
        error = string.Empty;
        if (log == null)
        {
            error = "La bitácora maestra no puede ser nula.";
            return false;
        }

        if (log.UnitId <= 0)
        {
            error = "Se requiere asignar una unidad motriz (tracto) válida para activar la bitácora.";
            return false;
        }

        if (log.PrimaryOperatorId <= 0)
        {
            error = "Se requiere asignar un operador titular para iniciar la bitácora.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(log.OriginTerminal) || string.IsNullOrWhiteSpace(log.DestinationTerminal))
        {
            error = "El origen y destino de la bitácora son obligatorios para despacho operativo.";
            return false;
        }

        return true;
    }

    public bool ValidateFuelConciliationDiscrepancy(decimal expectedConsumptionLiters, decimal actualRefuelLiters, out string error)
    {
        error = string.Empty;
        if (actualRefuelLiters <= 0)
        {
            error = "Los litros reales despachados deben ser mayores a cero.";
            return false;
        }

        if (expectedConsumptionLiters > 0)
        {
            decimal diff = Math.Abs(actualRefuelLiters - expectedConsumptionLiters);
            decimal pct = (diff / expectedConsumptionLiters) * 100m;

            if (pct > 15.0m)
            {
                error = $"La variación de combustible ({pct:F1}%) excede la tolerancia permitida de 15% para flota estándar.";
                return false;
            }
        }

        return true;
    }
}

public class StrictProfileTripLogisticsPolicy : ITripLogisticsPolicy
{
    public bool ValidateEmptyLegAuthorization(TripEmptyLegRecord leg, out string error)
    {
        error = string.Empty;
        if (leg == null)
        {
            error = "El registro de tramo en vacío no puede ser nulo.";
            return false;
        }

        if (leg.AuthorizedKm < 0)
        {
            error = "El kilometraje autorizado no puede ser negativo.";
            return false;
        }

        if (leg.AuthorizedKm > 50 && !leg.IsAuthorized)
        {
            error = $"En división fronteriza Seguridad, cualquier tramo en vacío superior a 50 km ({leg.AuthorizedKm} km) exige autorización de Dirección Operativa.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(leg.ReasonConcept))
        {
            error = "El motivo del movimiento en vacío es mandatorio bajo auditoría de seguridad Seguridad.";
            return false;
        }

        return true;
    }

    public bool ValidateMasterLogActivation(TripMasterLog log, out string error)
    {
        error = string.Empty;
        if (log == null)
        {
            error = "La bitácora maestra no puede ser nula.";
            return false;
        }

        if (log.UnitId <= 0)
        {
            error = "Tractocamión certificado es mandatorio en división internacional.";
            return false;
        }

        if (log.PrimaryOperatorId <= 0)
        {
            error = "Operador con gafete aduanal vigente es mandatorio.";
            return false;
        }

        if (log.EstimatedTotalKm > 800 && (!log.IsTeamCrew || log.TeamOperatorId == null || log.TeamOperatorId <= 0))
        {
            error = $"En trayectos mayores a 800 km ({log.EstimatedTotalKm} km) la política Seguridad exige obligatoriamente tripulación en pareja (Team Crew / Doble Operador).";
            return false;
        }

        if (string.IsNullOrWhiteSpace(log.Corridor))
        {
            error = "El corredor logístico certificado de tránsito debe estar especificado.";
            return false;
        }

        return true;
    }

    public bool ValidateFuelConciliationDiscrepancy(decimal expectedConsumptionLiters, decimal actualRefuelLiters, out string error)
    {
        error = string.Empty;
        if (actualRefuelLiters <= 0)
        {
            error = "Los litros reales de diesel deben ser mayores a cero.";
            return false;
        }

        if (expectedConsumptionLiters > 0)
        {
            decimal diff = Math.Abs(actualRefuelLiters - expectedConsumptionLiters);
            decimal pct = (diff / expectedConsumptionLiters) * 100m;

            if (pct > 5.0m)
            {
                error = $"La variación de combustible ({pct:F1}%) excede la estricta tolerancia del 5% exigida por la división fronteriza.";
                return false;
            }
        }

        return true;
    }
}
