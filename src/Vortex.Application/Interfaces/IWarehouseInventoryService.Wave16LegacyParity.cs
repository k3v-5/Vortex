using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IWarehouseInventoryService
{
    Task<Result<string>> DispatchOrAdjustWarehouseStockWave16Async(
        int companyId, WarehouseProductStockDispatchWave16Request request, string user = "system", CancellationToken ct = default);
}
