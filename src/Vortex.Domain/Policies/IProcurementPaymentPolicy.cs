namespace Vortex.Domain.Policies;

public interface IProcurementPaymentPolicy
{
        bool RequiresTieredAuthorization(decimal totalAmountMxn);

        bool ValidateInvoicePoLink(decimal poTotalMxn, decimal invoiceTotalMxn, string fiscalUuid);

        bool CanSchedulePayment(decimal scheduledAmount, decimal remainingBalance, bool hasGoodsReceipt);

        decimal GetDirectAuthorizationThresholdMxn();

        bool ValidatePaymentDisbursement(decimal totalDisbursedMxn, bool hasAccountingVoucher);
}
