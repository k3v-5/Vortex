using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<int>> SavePricingQuotesOrTariffCatalogWave26Async(
        CommercialPricingQuotesTariffsWave26Request request,
        CancellationToken cancellationToken = default);
}
