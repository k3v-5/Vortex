using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<int>> RegisterBonusMooringOrUnionSupportWave21Async(
        PayrollBonusMooringUnionWave21Request request,
        CancellationToken cancellationToken = default);
}
