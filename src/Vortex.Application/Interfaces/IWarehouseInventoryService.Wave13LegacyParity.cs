using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IWarehouseInventoryService
{
    Task<Result<int>> RegisterTempSerialOutboundWave13Async(
        int companyId, SerialOutboundTempWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<int>> AttachContainerDocumentWave13Async(
        int companyId, RegisterTypedAttachmentWave13Request request, string user = "system", CancellationToken ct = default);
}
