using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITripAdvanceService
{
    Task<Result<string>> AssignCompanionViaticosWave14Async(
        int companyId, CompanionViaticosWave14Request request, string user = "system", CancellationToken ct = default);

    Task<Result<ViaticosTaxResultWave14Dto>> CalculateViaticosTaxWave14Async(
        int companyId, CalculateViaticosTaxWave14Request request, string user = "system", CancellationToken ct = default);
}
