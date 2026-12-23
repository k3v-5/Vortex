using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IDriverSettlementPayrollService
{
    Task<Result<string>> ValidateDriverLiquidationAndPrintWave17Async(
        int companyId, DriverLiquidationGuardWave17Request request, string user = "system", CancellationToken ct = default);
}
