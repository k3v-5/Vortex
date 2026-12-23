using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<int>> RecordExpenseVerificationOrCxpConceptWave23Async(
        PettyCashExpenseVerificationWave23Request request,
        CancellationToken cancellationToken = default);
}
