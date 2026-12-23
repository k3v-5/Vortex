using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<string>> UpdateWorkerContactWave11Async(int companyId, UpdateWorkerContactWave11Request request, string user = "system", CancellationToken ct = default);
}
