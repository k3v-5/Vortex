using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<IReadOnlyList<PettyCashAttachmentWave08Dto>>> GetPettyCashAttachmentsWave08Async(int companyId, int transactionId, CancellationToken ct = default);
    Task<Result<PettyCashAttachmentWave08Dto>> ManagePettyCashAttachmentWave08Async(int companyId, PettyCashAttachmentWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<PettyCashTaxesComputeWave08Response>> ComputeOrClearTaxesWave08Async(int companyId, PettyCashTaxesComputeWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<PettyCashReplenishmentAuthWave08Response>> RequestOrAuthorizeReplenishmentWave08Async(int companyId, PettyCashReplenishmentAuthWave08Request request, string user = "system", CancellationToken ct = default);
}
