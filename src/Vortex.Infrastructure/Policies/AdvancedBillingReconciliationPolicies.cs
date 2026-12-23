using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultAdvancedBillingReconciliationPolicy : IAdvancedBillingReconciliationPolicy
{
    public int MaxPendingDaysTolerated => 5;
    public bool RequiresCfdi40OnlyForExpenses => false;
    public bool EnforceSatListVerification => false;
    public decimal MinimumOutstandingBalanceThreshold => 1.00m;
    public decimal DebitNoteManagerApprovalThreshold => 10000.00m;
    public bool RestrictBillingOnOverdueBalance => false;

    public bool CanFinalizeInvoice(decimal remainingBalance)
    {
        return remainingBalance <= MinimumOutstandingBalanceThreshold;
    }

    public bool RequiresDebitNoteApproval(decimal debitAmount)
    {
        return debitAmount >= DebitNoteManagerApprovalThreshold;
    }

    public bool IsDocumentCriticalPending(int elapsedDays)
    {
        return elapsedDays > MaxPendingDaysTolerated;
    }
}

public class StrictProfileAdvancedBillingReconciliationPolicy : IAdvancedBillingReconciliationPolicy
{
    public int MaxPendingDaysTolerated => 2;
    public bool RequiresCfdi40OnlyForExpenses => true;
    public bool EnforceSatListVerification => true;
    public decimal MinimumOutstandingBalanceThreshold => 0.00m;
    public decimal DebitNoteManagerApprovalThreshold => 2500.00m;
    public bool RestrictBillingOnOverdueBalance => true;

    public bool CanFinalizeInvoice(decimal remainingBalance)
    {
        return remainingBalance <= MinimumOutstandingBalanceThreshold;
    }

    public bool RequiresDebitNoteApproval(decimal debitAmount)
    {
        return debitAmount >= DebitNoteManagerApprovalThreshold;
    }

    public bool IsDocumentCriticalPending(int elapsedDays)
    {
        return elapsedDays > MaxPendingDaysTolerated;
    }
}
