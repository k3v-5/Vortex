using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<QuoteRouteResultWave13Dto>> ManageQuoteRouteWave13Async(
        int companyId, ManageQuoteRouteWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<string>> SuspendOrReactivateAgreementWave13Async(
        int companyId, SuspendOrReactivateAgreementWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<AgreementTariffResultWave13Dto>> ManageAgreementTariffWave13Async(
        int companyId, ManageAgreementTariffWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<int>> AttachAgreementDocumentWave13Async(
        int companyId, RegisterTypedAttachmentWave13Request request, string user = "system", CancellationToken ct = default);
}
