using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<string>> ApplyPaymentCreditNoteOrBankAdvanceWave21Async(
        TreasuryAdvancesPaymentsBalanceWave21Request request,
        CancellationToken cancellationToken = default);
}
