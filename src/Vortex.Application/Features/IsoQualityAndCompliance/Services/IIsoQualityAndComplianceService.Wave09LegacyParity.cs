using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.IsoQualityAndCompliance.Services;

public partial interface IIsoQualityAndComplianceService
{
    Task<Result<IReadOnlyList<IsoDispositionLocationWave09Dto>>> GetIsoEndRetentionDispositionLocationsWave09Async(int companyId, CancellationToken ct = default);
}
