using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<int>> ProcessGenericOrSoisUploadWave15Async(
        int companyId, GenericFileOrSoisUploadWave15Request request, string user = "system", CancellationToken ct = default);
}
