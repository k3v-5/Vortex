using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSeveranceService
{
    Task<Result<TerminateWorkerWave08Response>> TerminateWorkerWave08Async(int companyId, TerminateWorkerWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<TerminationCauseLookupDto>>> GetTerminationCausesWave08Async(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<EmployeePayrollCategoryDto>>> GetPayrollEmployeeCategoriesWave08Async(int companyId, string? query = null, CancellationToken ct = default);
}
