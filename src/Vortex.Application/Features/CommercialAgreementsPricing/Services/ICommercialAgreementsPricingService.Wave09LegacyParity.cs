using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<IReadOnlyList<AgreementCargoItemWave09Dto>>> GetAgreementCargoItemsWave09Async(int companyId, int cartaPorteDocumentId, CancellationToken ct = default);
    Task<Result<AgreementCargoItemWave09Dto>> UpsertOrDeleteAgreementCargoItemWave09Async(int companyId, UpsertAgreementCargoItemWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<ConvertQuoteToAgreementWave09Response>> ConvertQuoteRouteToAgreementWave09Async(int companyId, ConvertQuoteToAgreementWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> AddThirdPartyDepositChargeWave09Async(int companyId, ThirdPartyDepositChargeWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<DistributorSearchWave09Dto>>> SearchDistributorsWave09Async(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<DistributorSearchWave09Dto>> LinkClientDistributorWave09Async(int companyId, LinkClientDistributorWave09Request request, string user = "system", CancellationToken ct = default);
}
