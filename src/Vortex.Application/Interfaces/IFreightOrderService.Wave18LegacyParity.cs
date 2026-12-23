using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{
    Task<Result<int>> ManageFreightOrderAttachmentWave18Async(
        FreightOrderAttachmentManageWave18Request request,
        CancellationToken cancellationToken = default);
}
