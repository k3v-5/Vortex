using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<int>> SaveCxpMassPostingOrVendorMatchingWave26Async(
        InvoiceCxpMassPostingMatchingWave26Request request,
        CancellationToken cancellationToken = default);
}
