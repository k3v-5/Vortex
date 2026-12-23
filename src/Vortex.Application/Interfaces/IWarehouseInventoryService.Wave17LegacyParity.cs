using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IWarehouseInventoryService
{
    Task<Result<long>> UpsertPhysicalOrCyclicAuditWave17Async(
        int companyId, PhysicalCyclicAuditWave17Request request, string user = "system", CancellationToken ct = default);
}
