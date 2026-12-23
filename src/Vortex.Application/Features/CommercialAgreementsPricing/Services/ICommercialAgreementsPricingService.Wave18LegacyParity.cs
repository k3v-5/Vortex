using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<int>> ManagePricingQuoteOrAgreementWave18Async(
        ManagePricingQuoteOrAgreementWave18Request request,
        CancellationToken cancellationToken = default);
}
