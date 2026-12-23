namespace Vortex.Domain.Policies;

public interface IAdvancedBillingReconciliationPolicy
{
    int MaxPendingDaysTolerated { get; }
    bool RequiresCfdi40OnlyForExpenses { get; }
    bool EnforceSatListVerification { get; }
    decimal MinimumOutstandingBalanceThreshold { get; }
    decimal DebitNoteManagerApprovalThreshold { get; }
    bool RestrictBillingOnOverdueBalance { get; }

    bool CanFinalizeInvoice(decimal remainingBalance);
    bool RequiresDebitNoteApproval(decimal debitAmount);
    bool IsDocumentCriticalPending(int elapsedDays);
}
