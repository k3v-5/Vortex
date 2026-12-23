using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<string>> ManageAgreementScheduleOrDocsWave16Async(
        int companyId, CustomerAgreementDocFlagWave16Request request, string user = "system", CancellationToken ct = default);
}
