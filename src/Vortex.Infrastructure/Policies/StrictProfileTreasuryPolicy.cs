using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileTreasuryPolicy : ITreasuryPolicy
{
    public const decimal StrictUnreconciledThreshold = 50000.00m;
    public const int MaxHoursForRepIssue = 48;
    public const int MaxDaysPendingReconciliation = 7;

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
            issues.Add("Vortex Logistics exige RFC validado ante SAT del cliente receptor.");
        }

        if (complement.RelatedDocuments.Count == 0)
        {
            issues.Add("Se requiere al menos una factura CFDI 4.0 relacionada (DoctoRelacionado).");
        }

        var sumDocs = complement.RelatedDocuments.Sum(d => d.PaidAmount);
        if (Math.Abs(complement.TotalAmountPaid - sumDocs) > 0.01m)
        {
            issues.Add($"La suma de parcialidades (${sumDocs:N2}) no coincide exactamente con el total pagado (${complement.TotalAmountPaid:N2}).");
        }

        foreach (var doc in complement.RelatedDocuments)
        {
            if (doc.PaidAmount > doc.PreviousBalanceAmount)
            {
                issues.Add($"Sobrepago detectado: Pago (${doc.PaidAmount:N2}) excede saldo insoluto (${doc.PreviousBalanceAmount:N2}) en {doc.RelatedInvoiceFolio}.");
            }
        }

        var hoursElapsed = (DateTime.UtcNow - paymentDateUtc).TotalHours;
        if (hoursElapsed > MaxHoursForRepIssue)
        {
            issues.Add($"Alerta Vortex SLA Fiscal: Han transcurrido {Math.Round(hoursElapsed)} hrs desde el pago (SLA corporativo máximo es {MaxHoursForRepIssue} hrs).");
        }

        var isAllowed = issues.Count == 0;
        var message = isAllowed
            ? "Complemento de pago conforme al protocolo corporativo de alta trazabilidad Vortex Logistics."
            : $"Observaciones de protocolo Vortex: {string.Join("; ", issues)}";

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
            issues.Add("Vortex exige folio de estado de cuenta bancario oficial.");
        }

        if (string.IsNullOrWhiteSpace(movement.ReferenceNumber) || movement.ReferenceNumber.Length < 6)
        {
            issues.Add("El movimiento requiere clave de rastreo SPEI o referencia bancaria formal.");
        }

        if (bankStatementDateUtc > DateTime.UtcNow)
        {
            issues.Add("La fecha del estado de cuenta bancario no puede ser futura.");
        }

        var isValid = issues.Count == 0;
        var message = isValid
            ? "Conciliación bancaria conforme a auditoría estricta Vortex Logistics."
            : $"Observaciones de conciliación Vortex: {string.Join("; ", issues)}";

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

        if (pendingAmount > StrictUnreconciledThreshold || hasOldMovements)
        {
            return new AccountHealthResult(
                IsHealthy: false,
                UnreconciledAmount: pendingAmount,
                PendingMovementsCount: count,
                Status: "BLOQUEO_CONCILIACION_ESTRICTA",
                Message: $"Política estricta Vortex: Cuenta excede umbral de tolerancia (${pendingAmount:N2} MXN pendientes / antigüedad > {MaxDaysPendingReconciliation} días).");
        }

        return new AccountHealthResult(
            IsHealthy: true,
            UnreconciledAmount: pendingAmount,
            PendingMovementsCount: count,
            Status: "SALUDABLE_ESTRICTO",
            Message: "Cuenta bancaria con conciliación estricta al 100% al día.");
    }
}
