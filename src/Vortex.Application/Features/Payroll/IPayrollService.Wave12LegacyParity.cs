using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<string>> ManagePayrollMultipleIncidentsWave12Async(int companyId, ManagePayrollMultiIncidentsWave12Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> UpdateOperatorTripWageWave12Async(int companyId, UpdateOperatorTripWageWave12Request request, string user = "system", CancellationToken ct = default);
}
