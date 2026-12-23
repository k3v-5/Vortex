using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.FleetMaster;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    private FleetOdometersService? _odometersService;
    private FleetOdometersService OdometersOps => _odometersService ??= new FleetOdometersService(_context, _policyProvider, _tenantContext, _logger);

    public Task<Result<VehicleOdometerInfoDto>> GetUnitOdometerInfoAsync(int unitId, CancellationToken cancellationToken = default) =>
        OdometersOps.GetUnitOdometerInfoAsync(unitId, cancellationToken);

    public Task<Result<VehicleOdometerUpdateResultDto>> UpdateUnitOdometerAsync(UpdateVehicleOdometerRequest request, CancellationToken cancellationToken = default) =>
        OdometersOps.UpdateUnitOdometerAsync(request, cancellationToken);
}
