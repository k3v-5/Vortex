using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<int>> SaveOrDeleteWorkerDeductionWave20Async(
        WorkerDeductionSaveWave20Request request,
        CancellationToken cancellationToken = default);
}
