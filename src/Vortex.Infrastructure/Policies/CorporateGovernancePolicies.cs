using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCorporateGovernancePolicy : ICorporateGovernancePolicy
{
    public bool RequiresDualDirectorApprovalForExecutivePositions(string workerCategory, decimal offeredSalary)
    {

        return string.Equals(workerCategory, "DIRECTIVO", System.StringComparison.OrdinalIgnoreCase) || offeredSalary >= 45000m;
    }

    public decimal GetMaxRequisitionSalaryWithoutBoardApproval()
    {

        return 80000m;
    }

    public bool CanApproveRequisitionWithPendingChecklistDocuments(int pendingMandatoryCount)
    {

        return pendingMandatoryCount == 0;
    }

    public bool IsOperatingBaseActive(string baseStatus)
    {
        return string.Equals(baseStatus, "ACTIVO", System.StringComparison.OrdinalIgnoreCase);
    }

    public int GetMaxPersonnelPerRequisition()
    {

        return 10;
    }
}

public class StrictProfileCorporateGovernancePolicy : ICorporateGovernancePolicy
{
    public bool RequiresDualDirectorApprovalForExecutivePositions(string workerCategory, decimal offeredSalary)
    {

        return string.Equals(workerCategory, "DIRECTIVO", System.StringComparison.OrdinalIgnoreCase) ||
               string.Equals(workerCategory, "ADMINISTRATIVO", System.StringComparison.OrdinalIgnoreCase) ||
               offeredSalary >= 30000m;
    }

    public decimal GetMaxRequisitionSalaryWithoutBoardApproval()
    {

        return 50000m;
    }

    public bool CanApproveRequisitionWithPendingChecklistDocuments(int pendingMandatoryCount)
    {
        return pendingMandatoryCount == 0;
    }

    public bool IsOperatingBaseActive(string baseStatus)
    {
        return string.Equals(baseStatus, "ACTIVO", System.StringComparison.OrdinalIgnoreCase);
    }

    public int GetMaxPersonnelPerRequisition()
    {

        return 5;
    }
}
