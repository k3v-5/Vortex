using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultProcurementPaymentPolicy : IProcurementPaymentPolicy
{
    public bool RequiresTieredAuthorization(decimal totalAmountMxn)
    {
        return totalAmountMxn > GetDirectAuthorizationThresholdMxn();
    }

    public bool ValidateInvoicePoLink(decimal poTotalMxn, decimal invoiceTotalMxn, string fiscalUuid)
    {
        var diff = Math.Abs(poTotalMxn - invoiceTotalMxn);
        if (diff > 1.00m) return false;

        if (!string.IsNullOrWhiteSpace(fiscalUuid) && fiscalUuid.Trim().Length != 36)
            return false;

        return true;
    }

    public bool CanSchedulePayment(decimal scheduledAmount, decimal remainingBalance, bool hasGoodsReceipt)
    {
        if (scheduledAmount <= 0) return false;
        return scheduledAmount <= (remainingBalance + 0.01m);
    }

    public decimal GetDirectAuthorizationThresholdMxn()
    {
        return 5000.00m;
    }

    public bool ValidatePaymentDisbursement(decimal totalDisbursedMxn, bool hasAccountingVoucher)
    {
        return totalDisbursedMxn > 0;
    }
}

public class StrictProfileProcurementPaymentPolicy : IProcurementPaymentPolicy
{
    public bool RequiresTieredAuthorization(decimal totalAmountMxn)
    {
        return totalAmountMxn > GetDirectAuthorizationThresholdMxn();
    }

    public bool ValidateInvoicePoLink(decimal poTotalMxn, decimal invoiceTotalMxn, string fiscalUuid)
    {
        if (string.IsNullOrWhiteSpace(fiscalUuid) || fiscalUuid.Trim().Length != 36)
            return false;

        var diff = Math.Abs(poTotalMxn - invoiceTotalMxn);
        return diff <= 0.00m; 
    }

    public bool CanSchedulePayment(decimal scheduledAmount, decimal remainingBalance, bool hasGoodsReceipt)
    {
        if (scheduledAmount <= 0) return false;
        if (!hasGoodsReceipt) return false; 
        return scheduledAmount <= remainingBalance;
    }

    public decimal GetDirectAuthorizationThresholdMxn()
    {
        return 1000.00m;
    }

    public bool ValidatePaymentDisbursement(decimal totalDisbursedMxn, bool hasAccountingVoucher)
    {
        if (totalDisbursedMxn <= 0) return false;
        return hasAccountingVoucher; 
    }
}
