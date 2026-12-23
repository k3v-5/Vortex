using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<int>> ManageActionsLayoutBaseCatalogWave21Async(
        GovernanceActionsLayoutBaseWave21Request request,
        CancellationToken cancellationToken = default);
}
