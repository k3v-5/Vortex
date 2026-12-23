using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultElectronicAccountingPolicy : IElectronicAccountingPolicy
{
    public bool EnforceStrictZeroDiscrepancy(int companyId) => false;
    public bool RequireSatGroupingCodeOnAllAccounts(int companyId) => false;
    public bool RequireFiscalUuidOnExpenseVouchers(int companyId) => false;
    public bool AllowPostingInClosedPeriod(int companyId) => false;

    public (bool IsValid, string Message) ValidateVoucher(JournalVoucher voucher, bool isPeriodClosed)
    {
        if (isPeriodClosed)
        {
            return (false, "El periodo contable se encuentra cerrado. No se permiten pólizas en periodos cerrados.");
        }

        if (voucher.Items == null || voucher.Items.Count < 2)
        {
            return (false, "La póliza contable debe contener al menos dos partidas (un cargo y un abono).");
        }

        var totalDebits = voucher.Items.Sum(i => i.DebitAmount);
        var totalCredits = voucher.Items.Sum(i => i.CreditAmount);
        var diff = Math.Abs(totalDebits - totalCredits);

        if (diff > 0.01m)
        {
            return (false, $"La póliza está descuadrada. Cargos: {totalDebits:C2}, Abonos: {totalCredits:C2}, Diferencia: {diff:C2}.");
        }

        return (true, "Póliza válida conforme a política contable estándar.");
    }
}

public class StrictProfileElectronicAccountingPolicy : IElectronicAccountingPolicy
{
    public bool EnforceStrictZeroDiscrepancy(int companyId) => true;
    public bool RequireSatGroupingCodeOnAllAccounts(int companyId) => true;
    public bool RequireFiscalUuidOnExpenseVouchers(int companyId) => true;
    public bool AllowPostingInClosedPeriod(int companyId) => false;

    public (bool IsValid, string Message) ValidateVoucher(JournalVoucher voucher, bool isPeriodClosed)
    {
        if (isPeriodClosed)
        {
            return (false, "[Vortex Logistics] POLÍTICA ESTRICTA: Prohibida cualquier modificación o inserción en periodo contable cerrado.");
        }

        if (voucher.Items == null || voucher.Items.Count < 2)
        {
            return (false, "[Vortex Logistics] La póliza debe contar con al menos 2 asientos con balance estricto.");
        }

        var totalDebits = voucher.Items.Sum(i => i.DebitAmount);
        var totalCredits = voucher.Items.Sum(i => i.CreditAmount);

        if (totalDebits != totalCredits)
        {
            return (false, $"[Vortex Logistics] TOLERANCIA CERO: Cargos ({totalDebits:N2}) deben ser exactamente iguales a Abonos ({totalCredits:N2}). Descuadre no permitido.");
        }

        if (voucher.VoucherType == "EGRESOS")
        {
            var hasMissingUuid = voucher.Items.Any(i => i.DebitAmount > 0 && string.IsNullOrWhiteSpace(i.FiscalUuid));
            if (hasMissingUuid)
            {
                return (false, "[Vortex Logistics] Todo asiento de cargo en Póliza de Egresos debe contar con UUID fiscal SAT (CFDI) asociado.");
            }
        }

        return (true, "Póliza validada con certificación estricta de auditoría Vortex.");
    }
}
