using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IWarehouseInventoryService
{
    Task<Result<string>> UpdateRelatedWarehouseProductWave10Async(long companyId, UpdateRelatedWarehouseProductWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<int>> AttachWarehouseEntryEvidenceWave10Async(int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> AssignWarehouseEntrySerialsWave10Async(long companyId, AssignWarehouseEntrySerialsWave10Request request, string user = "system", CancellationToken ct = default);
}
