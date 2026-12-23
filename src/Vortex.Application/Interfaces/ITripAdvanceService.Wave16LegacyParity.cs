using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITripAdvanceService
{
    Task<Result<string>> RecordAdvanceOrBonusExpenseWave16Async(
        int companyId, AdvanceBonusExpenseWave16Request request, string user = "system", CancellationToken ct = default);
}
