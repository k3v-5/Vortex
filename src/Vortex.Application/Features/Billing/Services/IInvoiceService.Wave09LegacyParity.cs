using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<IReadOnlyList<CfdiFiscalSearchWave09Dto>>> SearchCfdiVouchersWave09Async(long companyId, string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<string>> LinkCancelledReplacementCfdiWave09Async(long companyId, LinkCancelledCfdiReplacementWave09Request request, string user = "system", CancellationToken ct = default);
}
