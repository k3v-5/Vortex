using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{
    Task<Result<string>> TrackFreightPickupWave13Async(
        int companyId, FreightPickupTrackingWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<FreightTariffChargeWave13Dto>> ManageFreightTariffChargeWave13Async(
        int companyId, ManageFreightTariffChargeWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<string>> ManageDeliverySupportDocumentWave13Async(
        int companyId, ManageDeliverySupportDocWave13Request request, string user = "system", CancellationToken ct = default);
}
