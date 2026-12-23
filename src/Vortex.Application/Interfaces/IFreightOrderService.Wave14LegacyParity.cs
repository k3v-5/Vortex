using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{
    Task<Result<string>> ManagePendingOrderCcpDocumentWave14Async(
        int companyId, ManagePendingOrderCcpDocWave14Request request, string user = "system", CancellationToken ct = default);

    Task<Result<string>> ValidateControlDeskAttachmentWave14Async(
        int companyId, ControlDeskAttachmentWave14Request request, string user = "system", CancellationToken ct = default);
}
