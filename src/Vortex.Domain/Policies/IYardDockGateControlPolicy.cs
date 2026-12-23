using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IYardDockGateControlPolicy
{
    int MaxFreeDemurrageMinutes { get; }
    bool RequirePhotoEvidenceOnDiscrepancy { get; }
    bool AllowGateExitWithToolWarnings { get; }
    bool StrictSealMatching { get; }

    (bool IsValid, string Message) ValidateGateAccess(GateAccessLog accessLog);
    (bool IsValid, string Message) ValidateSealInspection(SecuritySealInspection sealInspection);
    (bool IsValid, string Message) ValidateDemurrageCalculation(DockDemurrageRecord demurrage);
    (bool CanExit, string Message) ValidateToolInspectionForGateExit(EquipmentToolInspection inspection);
}
