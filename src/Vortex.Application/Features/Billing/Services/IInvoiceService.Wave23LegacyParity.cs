using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<int>> SaveProviderConceptOrBulkDownloadWave23Async(
        InvoiceProviderConceptBulkDownloadWave23Request request,
        CancellationToken cancellationToken = default);
}
