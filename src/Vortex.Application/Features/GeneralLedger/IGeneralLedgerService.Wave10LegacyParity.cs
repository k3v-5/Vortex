using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.GeneralLedger;

public partial interface IGeneralLedgerService
{
    Task<Result<IReadOnlyList<PnlConceptDetailWave10Dto>>> GetPnlConceptDetailsWave10Async(int companyId, string? parentAccountPrefix = null, CancellationToken ct = default);
    Task<Result<string>> BindPnlStatementTitleWave10Async(int companyId, BindPnlTitleWave10Request request, string user = "system", CancellationToken ct = default);
}
