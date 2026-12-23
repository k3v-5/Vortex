using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Procurement.Services;

public partial interface IPurchaseOrderService
{
    Task<Result<string>> UpdatePurchaseOrQualityDeliveryDateWave11Async(int companyId, UpdatePurchaseDateWave11Request request, string user = "system", CancellationToken ct = default);
}
