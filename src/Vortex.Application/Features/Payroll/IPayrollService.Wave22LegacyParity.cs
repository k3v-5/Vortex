using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<string>> SaveCourseGradesOrTrainingWave22Async(
        CourseGradesAndTrainingWave22Request request,
        CancellationToken cancellationToken = default);
}
