namespace Vortex.Domain.Policies;

public interface IWorkforceAttendancePolicy
{
    int MaxOvertimeHoursPerWeek { get; }
    int MaxHomeOfficeDaysPerWeek { get; }
    int MinimumAdvanceNoticeDaysTimeOff { get; }
    int BiometricGracePeriodMinutes { get; }
    bool RequiresVpnAuditForHomeOffice { get; }
    bool RequiresBoardApprovalForSeverance { get; }
    decimal SeveranceThresholdRequiringApprovalMxn { get; }
    bool AllowManualBiometricClockOverride { get; }
    string PolicyCode { get; }
}
