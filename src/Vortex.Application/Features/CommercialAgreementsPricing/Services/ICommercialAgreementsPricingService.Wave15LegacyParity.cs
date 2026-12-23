using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<string>> CancelOrUncancelCustomerBalanceWave15Async(
        int companyId, CancelCustomerBalanceWave15Request request, string user = "system", CancellationToken ct = default);

    Task<Result<string>> ManageOrAuthorizeAgreementWave15Async(
        int companyId, AuthorizeAgreementWave15Request request, string user = "system", CancellationToken ct = default);
}
