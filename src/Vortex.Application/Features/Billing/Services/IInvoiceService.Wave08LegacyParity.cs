using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<CancelCfdiWave08Response>> CancelCfdiWithGuardsWave08Async(long companyId, CancelCfdiWave08Request request, string user = "system", CancellationToken ct = default);
}
