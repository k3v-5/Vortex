using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<string>> SplitCxpOrReadCfdiXmlWave20Async(
        SplitCxpOrReadCfdiXmlWave20Request request,
        CancellationToken cancellationToken = default);
}
