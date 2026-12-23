using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<string>> RelateArInvoiceCfdiWave14Async(
        int companyId, RelateInvoiceCfdiWave14Request request, string user = "system", CancellationToken ct = default);
}
