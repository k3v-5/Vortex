using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Procurement.Services;

public partial interface IPurchaseOrderService
{
    Task<Result<int>> ManageRequisitionAttachmentWave10Async(int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default);
}
