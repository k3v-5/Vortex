using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<int>> SaveClientStampingRequirementWave19Async(
        ClientStampingRequirementWave19Request request,
        CancellationToken cancellationToken = default);

    Task<Result<BillingForecastAndBalanceWave19Dto>> GetBillingForecastAndClientBalancesWave19Async(
        int companyId,
        int? customerId = null,
        CancellationToken cancellationToken = default);
}
