using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSeveranceService
{
    Task<Result<decimal>> ManageSeveranceConceptWave17Async(
        int companyId, ManageSeveranceConceptWave17Request request, string user = "system", CancellationToken ct = default);
}
