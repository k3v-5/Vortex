using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FuelDiesel.Services;

public partial interface IFuelDieselService
{
    Task<Result<LinkFuelBitacoraOrOrderWave08Response>> LinkOrUnlinkFuelBitacoraOrderWave08Async(int companyId, LinkFuelBitacoraOrOrderWave08Request request, string user = "system", CancellationToken ct = default);
}
