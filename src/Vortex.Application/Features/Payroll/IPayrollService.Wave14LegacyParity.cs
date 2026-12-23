using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<IReadOnlyList<WorkerLookupItemWave14Dto>>> LookupWorkersByModeWave14Async(
        int companyId, string? workerMode = null, string? statusFilter = null, string? search = null, CancellationToken ct = default);
}
