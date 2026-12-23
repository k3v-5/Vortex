using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<int>> SaveBeneficiaryStampingConfigWave21Async(
        InvoiceBeneficiaryStampingWave21Request request,
        CancellationToken cancellationToken = default);
}
