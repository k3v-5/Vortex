using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public partial interface ITireManagementService
{
    Task<Result<IReadOnlyList<TireConditionItemWave18Dto>>> GetTireConditionsCatalogWave18Async(
        int companyId,
        bool onlyActive = true,
        CancellationToken cancellationToken = default);
}
