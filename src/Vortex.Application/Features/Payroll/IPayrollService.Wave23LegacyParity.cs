using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<int>> RegisterCafeteriaUniformOrSchoolConceptWave23Async(
        PayrollCafeteriaUniformSchoolWave23Request request,
        CancellationToken cancellationToken = default);
}
