using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ICarHaulerService
{
    Task<Result<UpdateVinDirectionWave08Response>> UpdateVinDestinationWave08Async(int companyId, UpdateVinDirectionWave08Request request, string user = "system", CancellationToken ct = default);
}
