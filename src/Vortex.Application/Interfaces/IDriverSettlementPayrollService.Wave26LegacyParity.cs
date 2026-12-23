using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IDriverSettlementPayrollService
{
    Task<Result<Wave26ActionResultDto>> SaveSettlementOrFuelBonusWave26Async(
        DriverSettlementFuelBonusTripWave26Request request,
        CancellationToken cancellationToken = default);
}
