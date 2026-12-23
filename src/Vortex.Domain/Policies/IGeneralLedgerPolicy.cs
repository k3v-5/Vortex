using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IGeneralLedgerPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }

        Result<bool> ValidateJournalEntryForApplication(AccountingJournalEntry entry);

        Result<bool> ValidatePeriodOperation(GeneralLedgerPeriod? period, string moduleName);

        Result<bool> ValidateSatGroupCode(string satGroupCode);
}
