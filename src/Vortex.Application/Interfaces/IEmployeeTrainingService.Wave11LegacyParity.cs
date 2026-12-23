using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeTrainingService
{
    Task<Result<string>> UpdateTrainingCourseScheduledDatesWave11Async(int companyId, UpdateCourseScheduledDateWave11Request request, string user = "system", CancellationToken ct = default);
}
