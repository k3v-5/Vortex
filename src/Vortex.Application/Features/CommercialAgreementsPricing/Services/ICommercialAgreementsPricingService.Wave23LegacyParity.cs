using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<int>> SaveAllyTollOrSaleAgreementConfigWave23Async(
        AllyTollAgreementConfigWave23Request request,
        CancellationToken cancellationToken = default);
}
