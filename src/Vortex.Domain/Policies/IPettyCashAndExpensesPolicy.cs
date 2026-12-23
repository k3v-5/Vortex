using System;

namespace Vortex.Domain.Policies;

public interface IPettyCashAndExpensesPolicy
{
        bool RequiresFiscalCfdi(decimal amount, string conceptCode);

        bool RequiresFundReplenishment(decimal currentBalance, decimal assignedAmount);

        decimal GetMaxCashVoucherLimitMxn();

        bool CanAutoApproveExtraordinaryExpense(decimal amountMxn, string expenseCategory);

        bool AllowInterFundTransfer();
}
