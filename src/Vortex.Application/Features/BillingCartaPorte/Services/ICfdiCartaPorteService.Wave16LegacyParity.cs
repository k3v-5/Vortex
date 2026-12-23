using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.BillingCartaPorte.Services;

public partial interface ICfdiCartaPorteService
{
    Task<Result<string>> RegenerateCartaPortePdfWave16Async(
        int companyId, RegenerateCartaPortePdfWave16Request request, string user = "system", CancellationToken ct = default);
}
