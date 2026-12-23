using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class DefaultAccountingPolicy : IAccountingPolicy
{
    public TrialBalanceEvaluationResult EvaluateTrialBalance(TrialBalance balance, IEnumerable<TrialBalanceItem> items)
    {
        var itemList = items.Where(i => !i.IsDeleted).ToList();
        var obs = new List<string>();

        decimal totalPeriodDebit = itemList.Sum(i => i.PeriodDebit);
        decimal totalPeriodCredit = itemList.Sum(i => i.PeriodCredit);
        decimal totalEndingDebit = itemList.Sum(i => i.EndingDebit);
        decimal totalEndingCredit = itemList.Sum(i => i.EndingCredit);

        decimal debitCreditDiff = Math.Abs(totalPeriodDebit - totalPeriodCredit);
        decimal endingDiff = Math.Abs(totalEndingDebit - totalEndingCredit);

        if (debitCreditDiff > 0.01m)
        {
            obs.Add($"Descuadre en movimientos del periodo: Cargos (${totalPeriodDebit:N2}) != Abonos (${totalPeriodCredit:N2}), diferencia: ${debitCreditDiff:N2}.");
        }

        if (endingDiff > 0.01m)
        {
            obs.Add($"Descuadre en saldos finales de balanza: Saldos Deudores (${totalEndingDebit:N2}) != Saldos Acreedores (${totalEndingCredit:N2}), diferencia: ${endingDiff:N2}.");
        }

        int missingSatCode = itemList.Count(i => string.IsNullOrWhiteSpace(i.SatGroupingCode));
        if (missingSatCode > 0)
        {
            obs.Add($"{missingSatCode} partidas no tienen asignado Código Agrupador del SAT (Anexo 24).");
        }

        int targetMonth = balance.FiscalMonth + 2;
        int targetYear = balance.FiscalYear;
        if (targetMonth > 12)
        {
            targetMonth -= 12;
            targetYear++;
        }
        var deadline = new DateTime(targetYear, targetMonth, 3, 23, 59, 59, DateTimeKind.Utc);

        bool isValid = obs.Count == 0;
        return new TrialBalanceEvaluationResult(
            IsValid: isValid,
            Status: isValid ? "VALIDADA_SAT" : (debitCreditDiff > 0.01m ? "RECHAZADA_DESCUADRADA" : "CON_OBSERVACIONES"),
            TotalDebit: totalPeriodDebit,
            TotalCredit: totalPeriodCredit,
            ImbalanceAmount: debitCreditDiff,
            Observations: obs,
            MaximumDeliveryDeadlineUtc: deadline
        );
    }

    public VoucherValidationResult ValidateVoucher(AccountingVoucher voucher, IEnumerable<AccountingVoucherEntry> entries, IEnumerable<VoucherFiscalSupport> supports)
    {
        var entryList = entries.Where(e => !e.IsDeleted).ToList();
        var supportList = supports.Where(s => !s.IsDeleted).ToList();
        var errors = new List<string>();

        if (entryList.Count < 2)
        {
            errors.Add("La póliza contable debe contener al menos 2 movimientos (partida doble).");
        }

        decimal totalDebit = entryList.Sum(e => e.Debit);
        decimal totalCredit = entryList.Sum(e => e.Credit);
        decimal diff = Math.Abs(totalDebit - totalCredit);

        if (diff > 0.01m)
        {
            errors.Add($"Póliza descuadrada: Debe (${totalDebit:N2}) != Haber (${totalCredit:N2}). Diferencia: ${diff:N2}.");
        }

        if (entryList.Any(e => string.IsNullOrWhiteSpace(e.AccountNumber)))
        {
            errors.Add("Existen partidas en la póliza sin número de cuenta contable asignado.");
        }

        bool requiresCfdi = false;
        bool requiresSpei = false;

        if (voucher.VoucherType.Equals("EGRESO", StringComparison.OrdinalIgnoreCase) && totalCredit > 5000m)
        {
            requiresCfdi = true;
            bool hasValidSupport = supportList.Any(s =>
                (!string.IsNullOrWhiteSpace(s.Uuid) && s.Uuid.Length == 36) ||
                !string.IsNullOrWhiteSpace(s.TargetAccount)
            );

            if (!hasValidSupport)
            {
                errors.Add("Las pólizas de egreso mayores a $5,000.00 MXN deben contener al menos un CFDI con UUID de 36 caracteres o comprobante bancario de pago.");
            }
        }

        foreach (var sup in supportList.Where(s => !string.IsNullOrWhiteSpace(s.Uuid)))
        {
            if (sup.Uuid!.Trim().Length != 36)
            {
                errors.Add($"El Folio Fiscal (UUID) '{sup.Uuid}' no cumple con el formato canónico de 36 caracteres del SAT.");
            }
        }

        bool isValid = errors.Count == 0;
        return new VoucherValidationResult(
            IsValid: isValid,
            Status: isValid ? "APROBADA" : (diff > 0.01m ? "RECHAZADA_DESCUADRADA" : "RECHAZADA_FALTA_SOPORTE_FISCAL"),
            TotalDebit: totalDebit,
            TotalCredit: totalCredit,
            Difference: diff,
            ValidationErrors: errors,
            RequiresSpeiProof: requiresSpei,
            RequiresCfdiUuid: requiresCfdi
        );
    }

    public PeriodClosureValidationResult ValidatePeriodClosure(AccountingFiscalPeriod period, IEnumerable<AccountingVoucher> periodVouchers, bool isDefinitiveClosure = false)
    {
        var voucherList = periodVouchers.Where(v => !v.IsDeleted).ToList();
        var reasons = new List<string>();

        var draftVouchers = voucherList.Where(v => v.Status.Equals("BORRADOR", StringComparison.OrdinalIgnoreCase)).ToList();
        if (draftVouchers.Count > 0)
        {
            reasons.Add($"Existen {draftVouchers.Count} pólizas en estado 'BORRADOR'. Deben ser aprobadas o canceladas antes del cierre.");
        }

        var unbalancedVouchers = voucherList.Where(v => !v.IsBalanced).ToList();
        if (unbalancedVouchers.Count > 0)
        {
            reasons.Add($"Existen {unbalancedVouchers.Count} pólizas con descuadre en el periodo.");
        }

        bool canClose = reasons.Count == 0;
        return new PeriodClosureValidationResult(
            CanClose: canClose,
            Status: canClose ? "APTO_PARA_CIERRE" : "BLOQUEADO_POLIZAS_BORRADOR",
            BlockingReasons: reasons,
            IsReopeningAllowed: true,
            ReopeningConditions: "Permite reapertura mediante perfil de Contralor o Gerencia Administrativa."
        );
    }

    public bool CanReopenPeriod(AccountingFiscalPeriod period, string userRole)
    {

        return userRole.Equals("CONTRALOR", StringComparison.OrdinalIgnoreCase) ||
               userRole.Equals("ADMIN", StringComparison.OrdinalIgnoreCase) ||
               userRole.Equals("GERENTE_FINANZAS", StringComparison.OrdinalIgnoreCase);
    }
}
