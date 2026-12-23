using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFleetTeamAndCrewPolicy : IFleetTeamAndCrewPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex Transportes - Operación Nacional Estándar";
    public decimal MaxContinuousDrivingHoursPerDriver => 5.0m; 
    public decimal MinRestHoursBetweenShifts => 8.0m;
    public bool RequiresDualMedicalAptitudeValidation => false;
    public bool RequireForeignPermitForCrossBorderTeam => false;
    public decimal MileageSplitPercentageDefault => 50.0m;
    public bool RequiresReasonForStatusChange => false;

    public bool ValidateTeamComposition(FleetTeamCrew team, out string error)
    {
        error = string.Empty;

        if (team.TractorUnitId <= 0 && string.IsNullOrWhiteSpace(team.TractorUnitEconomicNumber))
        {
            error = "La tripulación debe tener asignado un tractocamión válido.";
            return false;
        }

        if (team.PrimaryOperatorId <= 0 && string.IsNullOrWhiteSpace(team.PrimaryOperatorName))
        {
            error = "La tripulación debe tener asignado un operador titular (Driver 1).";
            return false;
        }

        if (team.SecondaryOperatorId.HasValue && team.SecondaryOperatorId.Value > 0 &&
            team.SecondaryOperatorId.Value == team.PrimaryOperatorId)
        {
            error = "El operador copiloto (Driver 2) no puede ser el mismo que el operador titular.";
            return false;
        }

        return true;
    }

    public bool ValidateStatusTransition(string currentStatus, string newStatus, string reason, out string error)
    {
        error = string.Empty;
        return true;
    }

    public bool ValidateShiftHours(decimal drivingHours, out string error)
    {
        error = string.Empty;

        if (drivingHours < 0)
        {
            error = "Las horas de conducción no pueden ser negativas.";
            return false;
        }

        if (drivingHours > MaxContinuousDrivingHoursPerDriver)
        {
            error = $"Las horas de conducción continua ({drivingHours}h) exceden el límite regulatorio Horas de Servicio ({MaxContinuousDrivingHoursPerDriver}h).";
            return false;
        }

        return true;
    }
}

public class StrictProfileFleetTeamAndCrewPolicy : IFleetTeamAndCrewPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Logística Especializada del Norte - Seguridad & Cruce Transfronterizo";
    public decimal MaxContinuousDrivingHoursPerDriver => 4.5m; 
    public decimal MinRestHoursBetweenShifts => 10.0m;
    public bool RequiresDualMedicalAptitudeValidation => true;
    public bool RequireForeignPermitForCrossBorderTeam => true;
    public decimal MileageSplitPercentageDefault => 50.0m;
    public bool RequiresReasonForStatusChange => true;

    public bool ValidateTeamComposition(FleetTeamCrew team, out string error)
    {
        error = string.Empty;

        if (team.TractorUnitId <= 0 && string.IsNullOrWhiteSpace(team.TractorUnitEconomicNumber))
        {
            error = "Seguridad: La tripulación requiere un tractocamión homologado y certificado.";
            return false;
        }

        if (team.PrimaryOperatorId <= 0 && string.IsNullOrWhiteSpace(team.PrimaryOperatorName))
        {
            error = "Seguridad: El operador titular (Driver 1) es mandatorio.";
            return false;
        }

        if (!team.SecondaryOperatorId.HasValue || team.SecondaryOperatorId.Value <= 0)
        {
            error = "Seguridad: La modalidad Team Driving requiere obligatoriamente un segundo operador copiloto (Driver 2).";
            return false;
        }

        if (team.SecondaryOperatorId.Value == team.PrimaryOperatorId)
        {
            error = "Seguridad: El operador copiloto no puede ser idéntico al titular.";
            return false;
        }

        return true;
    }

    public bool ValidateStatusTransition(string currentStatus, string newStatus, string reason, out string error)
    {
        error = string.Empty;

        if (string.Equals(currentStatus, newStatus, StringComparison.OrdinalIgnoreCase))
            return true;

        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 5)
        {
            error = "Seguridad: Todo cambio de estatus de unidad requiere una justificación/motivo de al menos 5 caracteres.";
            return false;
        }

        return true;
    }

    public bool ValidateShiftHours(decimal drivingHours, out string error)
    {
        error = string.Empty;

        if (drivingHours < 0)
        {
            error = "Las horas de conducción no pueden ser negativas.";
            return false;
        }

        if (drivingHours > MaxContinuousDrivingHoursPerDriver)
        {
            error = $"Seguridad: Las horas de conducción continua ({drivingHours}h) exceden el límite de seguridad ({MaxContinuousDrivingHoursPerDriver}h).";
            return false;
        }

        return true;
    }
}
