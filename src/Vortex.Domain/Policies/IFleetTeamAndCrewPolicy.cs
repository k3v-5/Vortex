using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IFleetTeamAndCrewPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    decimal MaxContinuousDrivingHoursPerDriver { get; }
    decimal MinRestHoursBetweenShifts { get; }
    bool RequiresDualMedicalAptitudeValidation { get; }
    bool RequireForeignPermitForCrossBorderTeam { get; }
    decimal MileageSplitPercentageDefault { get; }
    bool RequiresReasonForStatusChange { get; }

    bool ValidateTeamComposition(FleetTeamCrew team, out string error);
    bool ValidateStatusTransition(string currentStatus, string newStatus, string reason, out string error);
    bool ValidateShiftHours(decimal drivingHours, out string error);
}
