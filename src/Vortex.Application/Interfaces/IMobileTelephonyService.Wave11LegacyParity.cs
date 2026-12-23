using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IMobileTelephonyService
{
    Task<Result<IReadOnlyList<AppImeiUserItemWave11Dto>>> GetAppImeiAssignmentsWave11Async(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<int>> RemoveAppImeiAssignmentsWave11Async(int companyId, RemoveAppImeiAssignmentsWave11Request request, string user = "system", CancellationToken ct = default);
}
