using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FuelDiesel.Services;

public partial interface IFuelDieselService
{
    Task<Result<string>> ConfirmFuelLitersLoadedWave09Async(int companyId, ConfirmFuelLitersWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<int>> SaveEcmDownloadAttachmentWave09Async(int companyId, SaveEcmDownloadAttachmentWave09Request request, string user = "system", CancellationToken ct = default);
}
