using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record PaymentComplementValidationResult(
    bool IsAllowed,
    string Message,
    IReadOnlyList<string> Issues);

public record ReconciliationValidationResult(
    bool IsValid,
    string Message,
    IReadOnlyList<string> Issues);

public record AccountHealthResult(
    bool IsHealthy,
    decimal UnreconciledAmount,
    int PendingMovementsCount,
    string Status,
    string Message);

public interface ITreasuryPolicy
{
    PaymentComplementValidationResult ValidatePaymentComplement(
        PaymentComplement complement,
        DateTime paymentDateUtc);

    ReconciliationValidationResult ValidateMovementReconciliation(
        BankMovement movement,
        string bankStatementFolio,
        DateTime bankStatementDateUtc);

    AccountHealthResult EvaluateAccountHealth(
        BankAccount account,
        IReadOnlyList<BankMovement> movements);
}
