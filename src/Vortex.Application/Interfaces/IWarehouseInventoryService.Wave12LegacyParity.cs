using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IWarehouseInventoryService
{
    Task<Result<string>> DecideRequisitionLineWave12Async(int companyId, DecideWarehouseRequisitionLineWave12Request request, string user = "system", CancellationToken ct = default);
    Task<Result<long>> RegisterWarehouseProductOrSerialWave12Async(long companyId, RegisterWarehouseProductOrSerialWave12Request request, string user = "system", CancellationToken ct = default);
}
