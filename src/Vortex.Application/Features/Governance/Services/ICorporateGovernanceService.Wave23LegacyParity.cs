using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<int>> ManageIsoDeviceOrEquipmentCatalogWave23Async(
        GovernanceIsoDeviceEquipmentStateWave23Request request,
        CancellationToken cancellationToken = default);
}
