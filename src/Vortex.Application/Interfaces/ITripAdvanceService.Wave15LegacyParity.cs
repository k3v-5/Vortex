using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITripAdvanceService
{
    Task<Result<int>> AttachViaticoVoucherWave15Async(
        int companyId, ViaticoVoucherAttachWave15Request request, string user = "system", CancellationToken ct = default);
}
