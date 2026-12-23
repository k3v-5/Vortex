using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<int>> RegisterImssSuaMovementWave18Async(
        ImssSuaMovementWave18Request request,
        CancellationToken cancellationToken = default);
}
