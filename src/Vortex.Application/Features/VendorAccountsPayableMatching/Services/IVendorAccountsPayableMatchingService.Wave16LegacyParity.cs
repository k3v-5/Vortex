using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.VendorAccountsPayableMatching.Services;

public partial interface IVendorAccountsPayableMatchingService
{
    Task<Result<string>> SendVendorOrPoNotificationMailWave16Async(
        int companyId, SendVendorNotificationMailWave16Request request, string user = "system", CancellationToken ct = default);
}
