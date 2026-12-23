using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{
    Task<Result<int>> SaveFreightOrderOrDispatchWave25Async(
        FreightOrderDispatchOrderWave25Request request,
        CancellationToken cancellationToken = default);
}
