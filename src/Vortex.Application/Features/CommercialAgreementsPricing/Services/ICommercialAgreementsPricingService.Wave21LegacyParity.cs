using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<string>> ManageBillingGroupOrDistributorRuleWave21Async(
        CommercialBillingGroupOrRuleWave21Request request,
        CancellationToken cancellationToken = default);
}
