using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<int>> ManagePayrollTablesSeveranceOrTreasuryWave24Async(
        PayrollSeveranceTablesTreasuryWave24Request request,
        CancellationToken cancellationToken = default);
}
