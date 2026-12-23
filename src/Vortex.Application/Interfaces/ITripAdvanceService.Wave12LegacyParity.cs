using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITripAdvanceService
{
    Task<Result<string>> CancelOrDeauthorizeLiquidationWave12Async(int companyId, CancelTripLiquidationWave12Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> RecordTripBitacoraExceptionOrRoundingWave12Async(int companyId, TripBitacoraExceptionWave12Request request, string user = "system", CancellationToken ct = default);
}
