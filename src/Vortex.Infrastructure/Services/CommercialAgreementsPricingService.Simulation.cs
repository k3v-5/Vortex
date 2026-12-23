using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.CommercialAgreements;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    private CommercialSimulationService? _simulationService;

    private CommercialSimulationService SimulationOps =>
        _simulationService ??= new CommercialSimulationService(_dbContext, _tenantPolicyProvider, _logger);

    public Task<Result<FreightPricingSimulationDto>> ProcessSimulationAsync(int companyId, RunFreightPricingSimulationRequest request, CancellationToken cancellationToken = default) =>
        SimulationOps.ProcessSimulationAsync(companyId, request, cancellationToken);
}
