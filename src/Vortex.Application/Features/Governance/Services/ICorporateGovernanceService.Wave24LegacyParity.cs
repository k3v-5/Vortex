using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<int>> ManageSatBlacklistLabelOrFormulaWave24Async(
        GovernanceSatBlacklistLabelFormulaWave24Request request,
        CancellationToken cancellationToken = default);
}
