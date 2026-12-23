using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.VendorAccountsPayableMatching.Services;

public partial interface IVendorAccountsPayableMatchingService
{
    Task<Result<string>> RelateVendorInvoiceCfdiWave14Async(
        int companyId, RelateInvoiceCfdiWave14Request request, string user = "system", CancellationToken ct = default);
}
