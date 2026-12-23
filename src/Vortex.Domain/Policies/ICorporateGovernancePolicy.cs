namespace Vortex.Domain.Policies;

public interface ICorporateGovernancePolicy
{
    bool RequiresDualDirectorApprovalForExecutivePositions(string workerCategory, decimal offeredSalary);
    decimal GetMaxRequisitionSalaryWithoutBoardApproval();
    bool CanApproveRequisitionWithPendingChecklistDocuments(int pendingMandatoryCount);
    bool IsOperatingBaseActive(string baseStatus);
    int GetMaxPersonnelPerRequisition();
}
