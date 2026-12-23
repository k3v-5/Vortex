using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSavingsService
{
    Task<Result<IReadOnlyList<SavingsWorkerLookupWave14Dto>>> LookupSavingsWorkersWave14Async(
        int companyId, string? search = null, CancellationToken ct = default);
}
