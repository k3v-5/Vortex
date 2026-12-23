using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultErpAccountingPolicy : IErpAccountingPolicy
{
    public bool CanClosePeriodWithUnbalancedVouchers(int unbalancedVouchersCount)
    {

        return unbalancedVouchersCount == 0;
    }

    public decimal GetInterAccountTransferLimitWithoutDualAuth()
    {

        return 50000m;
    }

    public bool IsBudgetOverrunAllowed(decimal allocatedBudget, decimal currentExecuted, decimal requestedAmount)
    {

        return (currentExecuted + requestedAmount) <= allocatedBudget;
    }

    public int GetMaxOverdueDaysBeforeCreditHold()
    {

        return 60;
    }

    public bool RequiresVoucherBalancedCheckBeforePosting()
    {
        return true;
    }
}

public class StrictProfileErpAccountingPolicy : IErpAccountingPolicy
{
    public bool CanClosePeriodWithUnbalancedVouchers(int unbalancedVouchersCount)
    {

        return unbalancedVouchersCount == 0;
    }

    public decimal GetInterAccountTransferLimitWithoutDualAuth()
    {

        return 10000m;
    }

    public bool IsBudgetOverrunAllowed(decimal allocatedBudget, decimal currentExecuted, decimal requestedAmount)
    {

        var totalProjected = currentExecuted + requestedAmount;
        var maxAllowedWithBuffer = allocatedBudget * 1.05m;
        return totalProjected <= maxAllowedWithBuffer;
    }

    public int GetMaxOverdueDaysBeforeCreditHold()
    {

        return 30;
    }

    public bool RequiresVoucherBalancedCheckBeforePosting()
    {
        return true;
    }
}
