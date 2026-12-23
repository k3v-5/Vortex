using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<string>> ManageWorkerPortalCellOrSchoolWave16Async(
        int companyId, WorkerPortalCellSchoolWave16Request request, string user = "system", CancellationToken ct = default);
}
