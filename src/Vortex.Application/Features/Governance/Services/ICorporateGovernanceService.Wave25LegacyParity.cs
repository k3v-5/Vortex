using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<int>> SaveGovernanceCrmAttachmentsKpiOrWarehouseWave25Async(
        GovernanceCrmAttachmentsKpiWarehouseWave25Request request,
        CancellationToken cancellationToken = default);
}
