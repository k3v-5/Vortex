using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record GateOutValidationResult(
    bool CanExit,
    string DecisionStatus, 
    IReadOnlyList<string> BlockingReasons,
    bool RequiresImmediateSecurityAlert
);

public record Nom068EvaluationResult(
    bool Passed,
    string ResultStatus, 
    int TotalPoints,
    int PassedPoints,
    int FailedPoints,
    bool HasCriticalDefects,
    IReadOnlyList<string> CriticalFailures
);

public record CtpatEvaluationResult(
    bool Passed,
    string Status, 
    int TotalPoints,
    int CompliantPoints,
    bool HasTamperingOrAnomalies,
    bool SecurityAlertRequired,
    string SecurityMessage
);

public record YardDwellAlertResult(
    bool IsOverdue,
    bool IsInWarningZone,
    decimal ElapsedHours,
    decimal MaxAllowedHours,
    string AlertLevel 
);

public interface IYardAndGatePolicy
{
    GateOutValidationResult ValidateGateOut(YardGateEvent gateEvent, PhysicalInspectionRecord? physicalInspection, CtpatInspectionRecord? ctpatInspection);
    Nom068EvaluationResult EvaluateNom068Inspection(IEnumerable<PhysicalInspectionItem> items);
    CtpatEvaluationResult EvaluateCtpatInspection(IEnumerable<CtpatInspectionPoint> points, bool vvttVerified, string sealNumberIso17712);
    YardDwellAlertResult EvaluateYardStayDuration(DateTime enteredAtUtc, string cargoStatus);
}
