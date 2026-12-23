using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IExecutiveBiService
{
    Task<Result<string>> ValidatePortalLoginAndKpiAuditWave17Async(
        int companyId, PortalLoginKpiAuditWave17Request request, string user = "system", CancellationToken ct = default);
}
