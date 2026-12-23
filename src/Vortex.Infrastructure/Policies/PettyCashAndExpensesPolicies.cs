using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPettyCashAndExpensesPolicy : IPettyCashAndExpensesPolicy
{
    public bool RequiresFiscalCfdi(decimal amount, string conceptCode)
    {
        if (conceptCode.Equals("GASOLINA", StringComparison.OrdinalIgnoreCase) ||
            conceptCode.Equals("DIESEL", StringComparison.OrdinalIgnoreCase))
        {
            return true; 
        }
        return amount > 2000.0m;
    }

    public bool RequiresFundReplenishment(decimal currentBalance, decimal assignedAmount)
    {
        if (assignedAmount <= 0) return false;
        decimal ratio = currentBalance / assignedAmount;
        return ratio <= 0.25m; 
    }

    public decimal GetMaxCashVoucherLimitMxn() => 3000.0m;

    public bool CanAutoApproveExtraordinaryExpense(decimal amountMxn, string expenseCategory)
    {

        return amountMxn <= 1000.0m && !expenseCategory.Equals("CORRALON_MULTA", StringComparison.OrdinalIgnoreCase);
    }

    public bool AllowInterFundTransfer() => true;
}

public class StrictProfilePettyCashAndExpensesPolicy : IPettyCashAndExpensesPolicy
{
    public bool RequiresFiscalCfdi(decimal amount, string conceptCode)
    {

        return amount > 1000.0m;
    }

    public bool RequiresFundReplenishment(decimal currentBalance, decimal assignedAmount)
    {
        if (assignedAmount <= 0) return false;
        decimal ratio = currentBalance / assignedAmount;
        return ratio <= 0.35m; 
    }

    public decimal GetMaxCashVoucherLimitMxn() => 1500.0m;

    public bool CanAutoApproveExtraordinaryExpense(decimal amountMxn, string expenseCategory)
    {

        return false;
    }

    public bool AllowInterFundTransfer() => false; 
}
