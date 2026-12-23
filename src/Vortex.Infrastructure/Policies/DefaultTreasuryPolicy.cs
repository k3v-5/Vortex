using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTreasuryPolicy : ITreasuryPolicy
{
    public const decimal UnreconciledWarningThreshold = 200000.00m;
    public const int MaxDaysPendingReconciliation = 30;

    public PaymentComplementValidationResult ValidatePaymentComplement(
        PaymentComplement complement,
        DateTime paymentDateUtc)
    {
        var issues = new List<string>();

        if (complement.TotalAmountPaid <= 0)
        {
            issues.Add("El monto total pagado debe ser mayor a cero.");
        }

        if (string.IsNullOrWhiteSpace(complement.ClientRfc))
        {
            issues.Add("El RFC del cliente receptor es obligatorio.");
        }

        if (complement.RelatedDocuments.Count == 0)
        {
            issues.Add("El complemento de pago debe incluir al menos una factura relacionada (DoctoRelacionado).");
        }

        var sumDocs = complement.RelatedDocuments.Sum(d => d.PaidAmount);
        if (Math.Abs(complement.TotalAmountPaid - sumDocs) > 0.01m)
        {
            issues.Add($"La suma de parcialidades (${sumDocs:N2}) no coincide con el total pagado (${complement.TotalAmountPaid:N2}).");
        }

        foreach (var doc in complement.RelatedDocuments)
        {
            if (doc.PaidAmount > doc.PreviousBalanceAmount)
            {
                issues.Add($"El importe pagado (${doc.PaidAmount:N2}) no puede exceder el saldo anterior (${doc.PreviousBalanceAmount:N2}) en folio {doc.RelatedInvoiceFolio}.");
            }
        }

        var isAllowed = issues.Count == 0;
        var message = isAllowed
            ? "Complemento de pago válido bajo política estándar SAT CFDI 4.0."
            : $"Observaciones de validación: {string.Join("; ", issues)}";

        return new PaymentComplementValidationResult(isAllowed, message, issues);
    }

    public ReconciliationValidationResult ValidateMovementReconciliation(
        BankMovement movement,
        string bankStatementFolio,
        DateTime bankStatementDateUtc)
    {
        var issues = new List<string>();

        if (string.IsNullOrWhiteSpace(bankStatementFolio))
        {
            issues.Add("Se requiere el folio de estado de cuenta bancario para conciliar.");
        }

        if (bankStatementDateUtc > DateTime.UtcNow)
        {
            issues.Add("La fecha del estado de cuenta bancario no puede ser futura.");
        }

        var isValid = issues.Count == 0;
        var message = isValid
            ? "Movimiento conciliable conforme a política estándar."
            : $"Observaciones de conciliación: {string.Join("; ", issues)}";

        return new ReconciliationValidationResult(isValid, message, issues);
    }

    public AccountHealthResult EvaluateAccountHealth(
        BankAccount account,
        IReadOnlyList<BankMovement> movements)
    {
        var pending = movements.Where(m => m.Status != "CONCILIADO" && !m.IsDeleted).ToList();
        var pendingAmount = pending.Sum(m => Math.Abs(m.Amount));
        var count = pending.Count;

        var hasOldMovements = pending.Any(m => (DateTime.UtcNow - m.MovementDateUtc).TotalDays > MaxDaysPendingReconciliation);

        if (pendingAmount > UnreconciledWarningThreshold || hasOldMovements)
        {
            return new AccountHealthResult(
                IsHealthy: false,
                UnreconciledAmount: pendingAmount,
                PendingMovementsCount: count,
                Status: "ATENCION_CONCILIACION",
                Message: $"Cuenta presenta ${pendingAmount:N2} MXN en {count} movimientos pendientes con antigüedad superior a {MaxDaysPendingReconciliation} días.");
        }

        return new AccountHealthResult(
            IsHealthy: true,
            UnreconciledAmount: pendingAmount,
            PendingMovementsCount: count,
            Status: "SALUDABLE",
            Message: "Cuenta bancaria con balance de conciliación al día.");
    }
}
