using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITripAdvanceService
{
    Task<Result<decimal>> ApplyOrDeleteViaticosTaxWave11Async(int companyId, ApplyViaticosTaxWave11Request request, string user = "system", CancellationToken ct = default);
}
