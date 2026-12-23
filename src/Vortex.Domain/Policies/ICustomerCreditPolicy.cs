using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record CreditAvailabilityCheck(
    bool IsApproved,
    decimal CurrentBalance,
    decimal CreditLimit,
    decimal AvailableCredit,
    decimal RequestedAmount,
    int OverdueInvoicesCount,
    decimal OverdueAmount,
    string Decision, 
    string Message,
    IReadOnlyList<string> BlockingReasons);

public record CustomerAgingReport(
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    string Rfc,
    decimal TotalBalance,
    decimal CurrentAmount,
    decimal Amount1To30,
    decimal Amount31To60,
    decimal Amount61To90,
    decimal AmountOver90,
    int TotalInvoicesCount,
    int OverdueInvoicesCount,
    string RiskLevel, 
    string PolicyRecommendation);

public interface ICustomerCreditPolicy
{
    CreditAvailabilityCheck ValidateCreditAvailability(
        Customer customer,
        decimal requestedOrderAmount,
        IReadOnlyList<Invoice> customerInvoices);

    CustomerAgingReport CalculateAgingReport(
        Customer customer,
        IReadOnlyList<Invoice> customerInvoices,
        DateTime asOfDateUtc);

    Result<bool> ValidatePaymentApplication(
        Customer customer,
        Invoice invoice,
        decimal amountToApply,
        decimal previousBalance);
}
