using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultIntermodalAndCrossBorderPolicy : IIntermodalAndCrossBorderPolicy
{
    public (bool IsAllowed, string? Reason) ValidateForeignBoxInterchange(ForeignUnitInterchange unit)
    {
        if (string.IsNullOrWhiteSpace(unit.ForeignCarrierLine))
        {
            return (false, "La línea de transporte propietaria de la caja extranjera es obligatoria.");
        }
        return (true, null);
    }

    public (bool IsAllowed, string? Reason) ValidateTeamCrew(TeamDriverCrew crew, bool isHazmatRequired, bool isCrossBorder)
    {
        if (crew.PrimaryDriverEmployeeId <= 0 || crew.SecondaryDriverEmployeeId <= 0)
        {
            return (false, "Una cuadrilla Team requiere dos operadores válidos registrados.");
        }

        if (crew.PrimaryDriverEmployeeId == crew.SecondaryDriverEmployeeId)
        {
            return (false, "El operador principal y el secundario no pueden ser la misma persona.");
        }

        if (isHazmatRequired && !crew.IsCertifiedHazmat)
        {
            return (false, "La cuadrilla requiere certificación SCT Hazmat activa para viajes con materiales peligrosos.");
        }

        return (true, null);
    }

    public (bool IsAllowed, string? Reason) ValidateDollyCombination(DollyTrailerLink link)
    {

        if (link.TotalCombinationWeightTons > 75.5m)
        {
            return (false, "El peso total de la combinación excede el límite máximo SCT NOM-012 (75.5 ton).");
        }

        if (link.TotalCombinationLengthMeters > 31.0m)
        {
            return (false, "La longitud total de la combinación full excede los 31.0 metros reglamentarios.");
        }

        return (true, null);
    }

    public decimal GetTeamTripBonusRate(bool isCrossBorder)
    {

        return isCrossBorder ? 0.60m : 0.35m;
    }

    public int GetMaxForeignBoxDwellDays()
    {

        return 30;
    }
}

public class StrictProfileIntermodalAndCrossBorderPolicy : IIntermodalAndCrossBorderPolicy
{
    public (bool IsAllowed, string? Reason) ValidateForeignBoxInterchange(ForeignUnitInterchange unit)
    {
        if (string.IsNullOrWhiteSpace(unit.ForeignCarrierLine))
        {
            return (false, "Política Seguridad: La línea de transporte propietaria debe estar acreditada.");
        }

        if (!unit.DotInspectionDateUtc.HasValue || unit.DotInspectionDateUtc.Value < DateTime.UtcNow.AddYears(-1))
        {
            return (false, "Política Seguridad: La caja extranjera debe contar con inspección anual DOT vigente.");
        }

        return (true, null);
    }

    public (bool IsAllowed, string? Reason) ValidateTeamCrew(TeamDriverCrew crew, bool isHazmatRequired, bool isCrossBorder)
    {
        if (crew.PrimaryDriverEmployeeId <= 0 || crew.SecondaryDriverEmployeeId <= 0)
        {
            return (false, "Cuadrilla Team incompleta.");
        }

        if (crew.PrimaryDriverEmployeeId == crew.SecondaryDriverEmployeeId)
        {
            return (false, "Los operadores deben ser distintos.");
        }

        if (!crew.IsCertifiedFastC_TPAT)
        {
            return (false, "Política FAST/Seguridad: Ambos operadores deben contar con gafete FAST para cruce fronterizo expedito.");
        }

        if (isHazmatRequired && !crew.IsCertifiedHazmat)
        {
            return (false, "Certificación Hazmat obligatoria.");
        }

        return (true, null);
    }

    public (bool IsAllowed, string? Reason) ValidateDollyCombination(DollyTrailerLink link)
    {

        if (!link.HasAutomaticBrakingAbs || !link.HasElectronicStabilityControl)
        {
            return (false, "Política de Seguridad Vial Avanzada: Todo enlace full con Dolly requiere ABS y Control de Estabilidad activos.");
        }

        if (link.TotalCombinationWeightTons > 72.0m)
        {
            return (false, "Límite corporativo de seguridad: Peso máximo de 72.0 toneladas.");
        }

        return (true, null);
    }

    public decimal GetTeamTripBonusRate(bool isCrossBorder)
    {

        return isCrossBorder ? 0.95m : 0.50m;
    }

    public int GetMaxForeignBoxDwellDays()
    {

        return 15;
    }
}
