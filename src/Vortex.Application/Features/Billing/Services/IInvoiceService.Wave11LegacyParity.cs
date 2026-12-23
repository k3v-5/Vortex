using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<string>> UpdateCfdiSatCancelledDateWave11Async(long companyId, UpdateCfdiSatCancellationDateWave11Request request, string user = "system", CancellationToken ct = default);
    Task<Result<BatchGenerateAddendaWave11Response>> GenerateOrDeleteBatchAddendaWave11Async(int companyId, BatchGenerateAddendaWave11Request request, string user = "system", CancellationToken ct = default);
}
