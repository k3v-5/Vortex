using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<int>> SaveCommercialClientRulesWave22Async(
        CommercialClientRulesWave22Request request,
        CancellationToken cancellationToken = default);
}
