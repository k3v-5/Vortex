using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITireManagementService
{
    Task<Result<IReadOnlyList<TireInspectionItemWave14Dto>>> GetLatestTireInspectionsWave14Async(
        int companyId, int? tireAssetId = null, CancellationToken ct = default);

    Task<Result<TireInspectionItemWave14Dto>> RecordTireInspectionWave14Async(
        int companyId, TireInspectionWave14Request request, string user = "system", CancellationToken ct = default);
}
