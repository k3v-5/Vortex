using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultWorkforceAttendancePolicy : IWorkforceAttendancePolicy
{
    public int MaxOvertimeHoursPerWeek => 9; 
    public int MaxHomeOfficeDaysPerWeek => 2;
    public int MinimumAdvanceNoticeDaysTimeOff => 3;
    public int BiometricGracePeriodMinutes => 15;
    public bool RequiresVpnAuditForHomeOffice => false;
    public bool RequiresBoardApprovalForSeverance => false;
    public decimal SeveranceThresholdRequiringApprovalMxn => 150000m;
    public bool AllowManualBiometricClockOverride => true;
    public string PolicyCode => "POL-WFA-DEFAULT";
}

public class StrictProfileWorkforceAttendancePolicy : IWorkforceAttendancePolicy
{
    public int MaxOvertimeHoursPerWeek => 6; 
    public int MaxHomeOfficeDaysPerWeek => 1;
    public int MinimumAdvanceNoticeDaysTimeOff => 5;
    public int BiometricGracePeriodMinutes => 10;
    public bool RequiresVpnAuditForHomeOffice => true; 
    public bool RequiresBoardApprovalForSeverance => true;
    public decimal SeveranceThresholdRequiringApprovalMxn => 75000m;
    public bool AllowManualBiometricClockOverride => false; 
    public string PolicyCode => "POL-WFA-SPECIALIZED-VTXSEC";
}
