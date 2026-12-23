using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{
    Task<Result<int>> ManageFreightOrderDocumentWave10Async(int companyId, ManageOrderDocumentWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> UpdateOrderRequiredEquipmentWave10Async(int companyId, UpdateOrderRequiredEquipmentWave10Request request, string user = "system", CancellationToken ct = default);
}
