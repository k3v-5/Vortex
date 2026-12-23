namespace Vortex.Domain.Policies;

public interface IErpAccountingPolicy
{
    bool CanClosePeriodWithUnbalancedVouchers(int unbalancedVouchersCount);
    decimal GetInterAccountTransferLimitWithoutDualAuth();
    bool IsBudgetOverrunAllowed(decimal allocatedBudget, decimal currentExecuted, decimal requestedAmount);
    int GetMaxOverdueDaysBeforeCreditHold();
    bool RequiresVoucherBalancedCheckBeforePosting();
}
