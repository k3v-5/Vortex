using System;
using System.Linq;
using System.Text.RegularExpressions;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileGeneralLedgerPolicy : IGeneralLedgerPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Logística Especializada del Norte - Política Contable Corporativa Seguridad & Anexo 24";

    private static readonly Regex SatCodeRegex = new(@"^\d{3}(\.\d{2})?$", RegexOptions.Compiled);

    public Result<bool> ValidateJournalEntryForApplication(AccountingJournalEntry entry)
    {
        if (entry == null)
            return Result<bool>.Failure("La póliza contable no puede ser nula.");

        if (entry.Items == null || entry.Items.Count < 2)
            return Result<bool>.Failure("Regla Inviolable E2: Toda póliza contable debe contener al menos dos partidas.");

        decimal totalDebits = entry.Items.Sum(i => i.Debit);
        decimal totalCredits = entry.Items.Sum(i => i.Credit);

        if (totalDebits != totalCredits)
        {
            return Result<bool>.Failure($"Regla Inviolable POLIZA_CUADRE_ESTRICTO_CERO_DESBALANCE: Desbalance detectado. Cargos: ${totalDebits:N2}, Abonos: ${totalCredits:N2}. Diferencia exacta: ${Math.Abs(totalDebits - totalCredits):N2}.");
        }

        if (entry.EntryType == JournalEntryType.Egreso)
        {
            if (entry.Vouchers == null || !entry.Vouchers.Any())
            {
                return Result<bool>.Failure("Regla Inviolable POLIZA_EGRESO_CFDI_OBLIGATORIO: Toda póliza de egreso bajo política corporativa debe contar con al menos un comprobante fiscal CFDI (UUID) asociado.");
            }

            foreach (var v in entry.Vouchers)
            {
                if (string.IsNullOrWhiteSpace(v.FiscalUuid) || v.FiscalUuid.Length < 36)
                {
                    return Result<bool>.Failure($"El comprobante fiscal {v.FiscalUuid} asociado no tiene un UUID válido de 36 caracteres.");
                }
            }
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidatePeriodOperation(GeneralLedgerPeriod? period, string moduleName)
    {
        if (period == null)
            return Result<bool>.Failure("Regla Inviolable E2: No se permite operar sin un periodo contable formalmente aperturado.");

        if (period.Status == GeneralLedgerPeriodStatus.Closed || period.Status == GeneralLedgerPeriodStatus.Auditing)
        {
            return Result<bool>.Failure($"Regla Inviolable BLOQUEO_MODULO_PERIODO_CERRADO: El periodo contable {period.FiscalYear}-{period.FiscalMonth:D2} está {period.Status} y no admite afectaciones contables.");
        }

        var mod = (moduleName ?? string.Empty).ToLowerInvariant();
        if (mod.Contains("banco") && period.IsBankingClosed)
            return Result<bool>.Failure($"Regla Inviolable BLOQUEO_MODULO_PERIODO_CERRADO: El módulo de Bancos/Tesorería está bloqueado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        if (mod.Contains("cxp") && period.IsAccountsPayableClosed)
            return Result<bool>.Failure($"Regla Inviolable BLOQUEO_MODULO_PERIODO_CERRADO: El módulo de CxP está bloqueado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        if (mod.Contains("cxc") && period.IsAccountsReceivableClosed)
            return Result<bool>.Failure($"Regla Inviolable BLOQUEO_MODULO_PERIODO_CERRADO: El módulo de CxC está bloqueado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        if (mod.Contains("nomina") && period.IsPayrollClosed)
            return Result<bool>.Failure($"Regla Inviolable BLOQUEO_MODULO_PERIODO_CERRADO: El módulo de Nómina está bloqueado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        if (mod.Contains("factura") && period.IsBillingClosed)
            return Result<bool>.Failure($"Regla Inviolable BLOQUEO_MODULO_PERIODO_CERRADO: El módulo de Facturación está bloqueado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateSatGroupCode(string satGroupCode)
    {
        if (string.IsNullOrWhiteSpace(satGroupCode))
            return Result<bool>.Failure("El código agrupador del SAT es obligatorio.");

        if (!SatCodeRegex.IsMatch(satGroupCode.Trim()))
            return Result<bool>.Failure($"El código agrupador SAT '{satGroupCode}' no cumple con el formato estándar del Anexo 24 (ej. 102 o 102.01).");

        return Result<bool>.Success(true);
    }
}
