using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSavingsService
{
    Task<Result<BulkEnrollSavingsWorkersWave08Response>> BulkEnrollActiveWorkersWave08Async(int companyId, BulkEnrollSavingsWorkersWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<SavingsWorkerPeriodDto>>> GetWorkerSavingsPeriodsWave08Async(int companyId, int? employeeId = null, CancellationToken ct = default);
}
