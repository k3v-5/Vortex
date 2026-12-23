using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<IReadOnlyList<GeographicCatalogItemWave20Dto>>> SearchGeographicCatalogWave20Async(
        int companyId,
        string catalogLevel,
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
}
