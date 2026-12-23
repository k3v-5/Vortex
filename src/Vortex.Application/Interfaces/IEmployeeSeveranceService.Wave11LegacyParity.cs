using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSeveranceService
{
    Task<Result<IReadOnlyList<SeveranceSettlementItemWave11Dto>>> GetSeveranceSettlementsPickWave11Async(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<SeveranceConceptItemWave11Dto>>> GetSeverancePerceptionConceptsWave11Async(int companyId, int? settlementId = null, CancellationToken ct = default);
}
