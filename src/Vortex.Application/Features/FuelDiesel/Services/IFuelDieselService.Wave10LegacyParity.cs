using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FuelDiesel.Services;

public partial interface IFuelDieselService
{
    Task<Result<string>> DispatchFuelAuthorizationEmailWave10Async(int companyId, FuelAuthorizationDispatchWave10Request request, string user = "system", CancellationToken ct = default);
}
