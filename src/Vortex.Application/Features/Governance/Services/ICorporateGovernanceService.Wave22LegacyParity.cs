using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<int>> ManageGenericLayoutOrCostCenterWave22Async(
        GovernanceGenericLayoutCostCenterWave22Request request,
        CancellationToken cancellationToken = default);
}
