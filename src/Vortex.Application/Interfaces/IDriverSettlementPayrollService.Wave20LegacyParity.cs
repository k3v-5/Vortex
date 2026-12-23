using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IDriverSettlementPayrollService
{
    Task<Result<string>> TransferOrInspectDriverExpenseAdvanceWave20Async(
        TransferDriverExpenseDepositWave20Request request,
        CancellationToken cancellationToken = default);
}
