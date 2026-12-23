using System;

namespace Vortex.Domain.Policies
{
        public interface IVendorPayableMatchingPolicy
    {
        bool RequiresValidSatUuidForMatching(int companyId);
        decimal GetMaxPriceTolerancePercentage(int companyId);
        bool IsDualApprovalRequiredForNetting(int companyId, decimal nettingAmount);
        bool AllowExpenseWithoutXml(int companyId, string? conceptCode);
        (bool IsAllowed, string Message) ValidatePaymentApplication(int companyId, decimal invoiceBalance, decimal paymentAmount);
        (bool IsAllowed, string Message) ValidateNettingOperation(int companyId, decimal cxpBalance, decimal cxcBalance, decimal nettingAmount);
    }
}
