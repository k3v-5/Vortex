using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IElectronicAccountingPolicy
{
    bool EnforceStrictZeroDiscrepancy(int companyId);
    bool RequireSatGroupingCodeOnAllAccounts(int companyId);
    bool RequireFiscalUuidOnExpenseVouchers(int companyId);
    bool AllowPostingInClosedPeriod(int companyId);
    (bool IsValid, string Message) ValidateVoucher(JournalVoucher voucher, bool isPeriodClosed);
}
