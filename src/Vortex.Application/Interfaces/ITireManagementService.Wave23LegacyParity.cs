using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITireManagementService
{
    Task<Result<string>> ManageTireEntryConditionOrDamageWave23Async(
        TireEntryConditionDamageWave23Request request,
        CancellationToken cancellationToken = default);
}
