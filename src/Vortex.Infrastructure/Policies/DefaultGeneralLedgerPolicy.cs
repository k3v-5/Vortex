using System;
using System.Linq;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultGeneralLedgerPolicy : IGeneralLedgerPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex Transportes - Política Contable Estándar";

    public Result<bool> ValidateJournalEntryForApplication(AccountingJournalEntry entry)
    {
        if (entry == null)
            return Result<bool>.Failure("La póliza contable no puede ser nula.");

        if (entry.Items == null || entry.Items.Count < 2)
            return Result<bool>.Failure("Toda póliza contable debe contener al menos dos partidas (asiento por partida doble).");

        decimal totalDebits = entry.Items.Sum(i => i.Debit);
        decimal totalCredits = entry.Items.Sum(i => i.Credit);

        if (Math.Abs(totalDebits - totalCredits) >= 0.01m)
        {
            return Result<bool>.Failure($"La póliza se encuentra desbalanceada. Cargos: ${totalDebits:N2}, Abonos: ${totalCredits:N2}. Diferencia: ${Math.Abs(totalDebits - totalCredits):N2}.");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidatePeriodOperation(GeneralLedgerPeriod? period, string moduleName)
    {
        if (period == null)
            return Result<bool>.Success(true); 

        if (period.Status == GeneralLedgerPeriodStatus.Closed)
            return Result<bool>.Failure($"El periodo contable {period.FiscalYear}-{period.FiscalMonth:D2} se encuentra cerrado.");

        var mod = (moduleName ?? string.Empty).ToLowerInvariant();
        if (mod.Contains("banco") && period.IsBankingClosed)
            return Result<bool>.Failure($"El módulo de Bancos/Tesorería está cerrado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        if (mod.Contains("cxp") && period.IsAccountsPayableClosed)
            return Result<bool>.Failure($"El módulo de Cuentas por Pagar (CxP) está cerrado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        if (mod.Contains("cxc") && period.IsAccountsReceivableClosed)
            return Result<bool>.Failure($"El módulo de Cuentas por Cobrar (CxC) está cerrado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        if (mod.Contains("nomina") && period.IsPayrollClosed)
            return Result<bool>.Failure($"El módulo de Nómina está cerrado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        if (mod.Contains("factura") && period.IsBillingClosed)
            return Result<bool>.Failure($"El módulo de Facturación está cerrado para el periodo {period.FiscalYear}-{period.FiscalMonth:D2}.");

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateSatGroupCode(string satGroupCode)
    {
        if (string.IsNullOrWhiteSpace(satGroupCode))
            return Result<bool>.Failure("El código agrupador del SAT es obligatorio.");

        return Result<bool>.Success(true);
    }
}
