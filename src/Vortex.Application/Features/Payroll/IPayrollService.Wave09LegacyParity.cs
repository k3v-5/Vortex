using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<IReadOnlyList<WorkerSalaryLayoutItemWave09Dto>>> GetStagedWorkerSalaryLayoutsWave09Async(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<string>>> GetIncidenceAuthorizerEmailsWave09Async(int companyId, CancellationToken ct = default);
}
