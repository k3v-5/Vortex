using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<IReadOnlyList<WorkerTaxesReportItemWave15Dto>>> GetWorkerTaxesReportWave15Async(
        int companyId, int? employeeId = null, string? search = null, CancellationToken ct = default);
}
