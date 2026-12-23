using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITripAdvanceService
{
    Task<Result<TripSettlementDetailWave09Dto>> EditOrDeleteTripAdvanceExpenseWave09Async(int companyId, EditTripAdvanceExpenseWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<TripSettlementDetailWave09Dto>>> GetTripSettlementDetailsWave09Async(int companyId, int tripAdvanceRequestId, CancellationToken ct = default);
}
