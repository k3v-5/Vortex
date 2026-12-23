using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<string>> AuthorizeVacationOrWorkerStampingWave19Async(
        VacationOrWorkerStampingWave19Request request,
        CancellationToken cancellationToken = default);
}
