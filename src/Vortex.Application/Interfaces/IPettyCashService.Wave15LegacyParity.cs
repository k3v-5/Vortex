using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<int>> AttachPettyCashVoucherOrCloseWave15Async(
        int companyId, PettyCashVoucherAttachWave15Request request, string user = "system", CancellationToken ct = default);
}
