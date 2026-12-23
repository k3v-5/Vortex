using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.GeneralLedger;

public partial interface IGeneralLedgerService
{
    Task<Result<int>> ImportOrVerifyJournalVoucherWave17Async(
        int companyId, JournalVoucherImportWave17Request request, string user = "system", CancellationToken ct = default);
}
