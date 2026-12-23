using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITireManagementService
{
    Task<Result<int>> RegisterTireDamageClassificationWave22Async(
        TireDamageClassificationWave22Request request,
        CancellationToken cancellationToken = default);
}
