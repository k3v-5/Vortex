using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<int>> SaveInvoiceFactoringOrCxpDocumentWave24Async(
        InvoiceFactoringNettingCxpCreditNoteWave24Request request,
        CancellationToken cancellationToken = default);
}
