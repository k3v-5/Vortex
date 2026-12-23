namespace Vortex.Domain.Policies;

public interface IEquipmentChecklistPolicy
{
        int MaxPendingChecklistsPerInspector { get; }

        bool RequireMandatoryActionPlanOnDefects { get; }

        bool RequireSupervisorDigitalSignOnCritical { get; }

        int ToolCalibrationMaxIntervalDays { get; }

        bool RequirePhotoEvidenceOnContainerDamage { get; }

        bool ValidateChecklistCompletion(int defectsCount, bool hasSupervisorSign, out string? failureReason);

        bool ValidateToolAssignment(DateTime? lastCalibrationUtc, bool requiresCalibration, out string? failureReason);
}
