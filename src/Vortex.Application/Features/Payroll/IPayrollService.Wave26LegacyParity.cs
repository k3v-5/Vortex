using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<Wave26ActionResultDto>> SavePtuOvertimeHomeOfficeOrAmarradoresWave26Async(
        PayrollPtuOvertimeHomeOfficeWave26Request request,
        CancellationToken cancellationToken = default);
}
