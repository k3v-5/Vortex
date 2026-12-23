using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultEquipmentChecklistPolicy : IEquipmentChecklistPolicy
{
    public int MaxPendingChecklistsPerInspector => 10;
    public bool RequireMandatoryActionPlanOnDefects => true;
    public bool RequireSupervisorDigitalSignOnCritical => true;
    public int ToolCalibrationMaxIntervalDays => 180;
    public bool RequirePhotoEvidenceOnContainerDamage => false;

    public bool ValidateChecklistCompletion(int defectsCount, bool hasSupervisorSign, out string? failureReason)
    {
        if (defectsCount > 0 && RequireSupervisorDigitalSignOnCritical && !hasSupervisorSign)
        {
            failureReason = "SUPERVISOR_SIGNATURE_REQUIRED_ON_DEFECTS";
            return false;
        }

        failureReason = null;
        return true;
    }

    public bool ValidateToolAssignment(DateTime? lastCalibrationUtc, bool requiresCalibration, out string? failureReason)
    {
        if (requiresCalibration)
        {
            if (!lastCalibrationUtc.HasValue)
            {
                failureReason = "TOOL_CALIBRATION_DATE_MISSING";
                return false;
            }

            var daysSince = (DateTime.UtcNow - lastCalibrationUtc.Value).TotalDays;
            if (daysSince > ToolCalibrationMaxIntervalDays)
            {
                failureReason = "TOOL_CALIBRATION_EXPIRED";
                return false;
            }
        }

        failureReason = null;
        return true;
    }
}

public class StrictProfileEquipmentChecklistPolicy : IEquipmentChecklistPolicy
{
    public int MaxPendingChecklistsPerInspector => 5;
    public bool RequireMandatoryActionPlanOnDefects => true;
    public bool RequireSupervisorDigitalSignOnCritical => true;
    public int ToolCalibrationMaxIntervalDays => 90; 
    public bool RequirePhotoEvidenceOnContainerDamage => true;

    public bool ValidateChecklistCompletion(int defectsCount, bool hasSupervisorSign, out string? failureReason)
    {
        if (defectsCount > 0)
        {
            if (!hasSupervisorSign)
            {
                failureReason = "STRICT_SUPERVISOR_SIGNATURE_MANDATORY";
                return false;
            }
        }

        failureReason = null;
        return true;
    }

    public bool ValidateToolAssignment(DateTime? lastCalibrationUtc, bool requiresCalibration, out string? failureReason)
    {
        if (requiresCalibration)
        {
            if (!lastCalibrationUtc.HasValue)
            {
                failureReason = "TOOL_CALIBRATION_DATE_MISSING";
                return false;
            }

            var daysSince = (DateTime.UtcNow - lastCalibrationUtc.Value).TotalDays;
            if (daysSince > ToolCalibrationMaxIntervalDays)
            {
                failureReason = "STRICT_TOOL_CALIBRATION_EXPIRED";
                return false;
            }
        }

        failureReason = null;
        return true;
    }
}
