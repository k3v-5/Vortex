using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.FleetMaster;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    private FleetReadinessService? _readinessService;

    private FleetReadinessService ReadinessOps =>
        _readinessService ??= new FleetReadinessService(_context, _policyProvider, _tenantContext, _logger);

    public Task<Result<UnitTripReadinessDto>> ValidateUnitTripReadinessAsync(
        int unitId, DateTime? departureDate = null, CancellationToken cancellationToken = default) =>
        ReadinessOps.ValidateUnitTripReadinessAsync(unitId, departureDate, cancellationToken);

    public Task<Result<IReadOnlyList<InsuranceAlertDto>>> GetInsuranceAlertsAsync(
        int? companyId = null, CancellationToken cancellationToken = default) =>
        ReadinessOps.GetInsuranceAlertsAsync(companyId, cancellationToken);

    private static UnitDetailDto MapToDetailDto(Unit unit) => FleetUnitsService.MapToDetailDto(unit);
}
