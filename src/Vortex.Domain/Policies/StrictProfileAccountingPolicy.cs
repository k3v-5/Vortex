using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class StrictProfileAccountingPolicy : IAccountingPolicy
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

        if (debitCreditDiff > 0.00m)
        {
            obs.Add($"Descuadre en movimientos del periodo: Cargos (${totalPeriodDebit:N2}) != Abonos (${totalPeriodCredit:N2}), diferencia: ${debitCreditDiff:N2}. Tolerancia requerida: $0.00.");
        }

        if (endingDiff > 0.00m)
        {
            obs.Add($"Descuadre en saldos finales: Deudores (${totalEndingDebit:N2}) != Acreedores (${totalEndingCredit:N2}), diferencia: ${endingDiff:N2}.");
        }

        int missingSatCode = itemList.Count(i => string.IsNullOrWhiteSpace(i.SatGroupingCode));
        if (missingSatCode > 0)
        {
            obs.Add($"Bloqueo de balanza: {missingSatCode} partidas carecen de Código Agrupador del SAT (Anexo 24).");
        }

        foreach (var item in itemList)
        {
            if (item.AccountNumber.StartsWith("102") && item.EndingCredit > item.EndingDebit) 
            {
                obs.Add($"Cuenta de bancos '{item.AccountNumber} - {item.AccountName}' presenta saldo acreedor anómalo (${(item.EndingCredit - item.EndingDebit):N2}). Requiere aclaración de conciliación.");
            }
        }

        int targetMonth = balance.FiscalMonth + 1;
        int targetYear = balance.FiscalYear;
        if (targetMonth > 12)
        {
            targetMonth -= 12;
            targetYear++;
        }
        var deadline = new DateTime(targetYear, targetMonth, 20, 23, 59, 59, DateTimeKind.Utc);

        bool isValid = obs.Count == 0;
        return new TrialBalanceEvaluationResult(
            IsValid: isValid,
            Status: isValid ? "VALIDADA_SAT" : (debitCreditDiff > 0m ? "RECHAZADA_DESCUADRADA" : "CON_OBSERVACIONES"),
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
            errors.Add("La póliza contable debe contener un mínimo de 2 movimientos en partida doble.");
        }

        decimal totalDebit = entryList.Sum(e => e.Debit);
        decimal totalCredit = entryList.Sum(e => e.Credit);
        decimal diff = Math.Abs(totalDebit - totalCredit);

        if (diff > 0.00m)
        {
            errors.Add($"Descuadre de póliza: Debe (${totalDebit:N2}) != Haber (${totalCredit:N2}). Tolerancia cero requerida. Diferencia: ${diff:N2}.");
        }

        if (entryList.Any(e => string.IsNullOrWhiteSpace(e.AccountNumber)))
        {
            errors.Add("Existen apuntes contables sin número de cuenta en catálogo.");
        }

        bool isEgreso = voucher.VoucherType.Equals("EGRESO", StringComparison.OrdinalIgnoreCase);
        bool requiresCfdi = false;
        bool requiresSpei = false;

        if (isEgreso && totalCredit > 2000m)
        {
            requiresCfdi = true;
            requiresSpei = true;

            bool hasValidCfdi = supportList.Any(s =>
                s.SupportType.Equals("CFDI_NACIONAL", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(s.Uuid) &&
                s.Uuid.Trim().Length == 36 &&
                !string.IsNullOrWhiteSpace(s.Rfc)
            );

            if (!hasValidCfdi)
            {
                errors.Add("Todo egreso superior a $2,000.00 MXN requiere soporte CFDI con UUID de 36 caracteres y RFC emisor.");
            }

            bool hasValidSpei = supportList.Any(s =>
                s.SupportType.Equals("TRANSFERENCIA_SPEI", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(s.TargetAccount) &&
                !string.IsNullOrWhiteSpace(s.TargetBank)
            );

            if (!hasValidSpei)
            {
                errors.Add("Todo egreso superior a $2,000.00 MXN requiere comprobante de transferencia SPEI con Banco y Cuenta beneficiaria.");
            }
        }

        foreach (var sup in supportList.Where(s => !string.IsNullOrWhiteSpace(s.Uuid)))
        {
            if (sup.Uuid!.Trim().Length != 36)
            {
                errors.Add($"UUID inválido '{sup.Uuid}'. Los UUID fiscales del SAT deben tener exactamente 36 caracteres.");
            }
        }

        bool isValid = errors.Count == 0;
        return new VoucherValidationResult(
            IsValid: isValid,
            Status: isValid ? "APROBADA" : (diff > 0m ? "RECHAZADA_DESCUADRADA" : "RECHAZADA_FALTA_SOPORTE_FISCAL"),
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
            reasons.Add($"{draftVouchers.Count} pólizas en borrador bloquean el cierre mensual. Deben aprobarse o cancelarse.");
        }

        var unapprovedVouchers = voucherList.Where(v => !v.Status.Equals("AUDITADA", StringComparison.OrdinalIgnoreCase) && !v.Status.Equals("REGISTRADA", StringComparison.OrdinalIgnoreCase)).ToList();
        if (isDefinitiveClosure && unapprovedVouchers.Count > 0)
        {
            reasons.Add($"Para el cierre definitivo, el 100% de las pólizas debe contar con estatus AUDITADA o REGISTRADA.");
        }

        var unbalancedVouchers = voucherList.Where(v => !v.IsBalanced).ToList();
        if (unbalancedVouchers.Count > 0)
        {
            reasons.Add($"Bloqueo por {unbalancedVouchers.Count} pólizas desbalanceadas en el periodo.");
        }

        bool canClose = reasons.Count == 0;
        return new PeriodClosureValidationResult(
            CanClose: canClose,
            Status: canClose ? "APTO_PARA_CIERRE" : "BLOQUEADO_POLIZAS_PENDIENTES",
            BlockingReasons: reasons,
            IsReopeningAllowed: !isDefinitiveClosure,
            ReopeningConditions: isDefinitiveClosure
                ? "Cierre definitivo: No permite reaperturas automáticas. Requiere resolución de Dirección Financiera."
                : "Permite reapertura únicamente bajo autorización firmada de Dirección Financiera."
        );
    }

    public bool CanReopenPeriod(AccountingFiscalPeriod period, string userRole)
    {

        if (period.PeriodStatus.Equals("CERRADO_DEFINITIVO", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return userRole.Equals("DIRECCION_FINANCIERA", StringComparison.OrdinalIgnoreCase);
    }
}
