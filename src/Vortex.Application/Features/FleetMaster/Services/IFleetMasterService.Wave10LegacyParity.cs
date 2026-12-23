using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<string>> UpdatePermisionarioEconomicNumberWave10Async(int companyId, UpdatePermisionarioUnitEcoWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> ToggleEnterpriseKpiChartWave10Async(int companyId, ToggleEnterpriseKpiChartWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<int>> ManageForeignContainerAttachmentWave10Async(int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default);
}
