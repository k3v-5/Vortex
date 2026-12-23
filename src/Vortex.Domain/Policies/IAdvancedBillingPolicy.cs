namespace Vortex.Domain.Policies;

public interface IAdvancedBillingPolicy
{
    (bool IsValid, string Reason) ValidateTaxRetention(string taxRegime, decimal subtotal, decimal retentionIva, decimal retentionIsr);
    (bool IsValid, string Reason) ValidateCancellationMotive(string motiveCode, string? replacementUuid);
    (bool IsValid, string Reason) ValidateCreditDaysExceeded(int creditDays, decimal pendingBalance);
    (bool IsValid, string Reason) ValidateBatchInvoicingThreshold(int ordersCount, decimal totalAmount);
}
