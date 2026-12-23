using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.BillingCartaPorte.Services;

public partial interface ICfdiCartaPorteService
{
    Task<Result<CartaPorteManageResultWave15Dto>> ManageCartaPorteWave15Async(
        int companyId, CartaPorteManageWave15Request request, string user = "system", CancellationToken ct = default);
}
