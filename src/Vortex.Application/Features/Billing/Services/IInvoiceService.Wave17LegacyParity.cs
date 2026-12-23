using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<IReadOnlyList<ArAgingCfdiItemWave17Dto>>> GetArAgingAndCfdiReportWave17Async(
        int companyId, string? customerFilter = null, CancellationToken ct = default);
}
