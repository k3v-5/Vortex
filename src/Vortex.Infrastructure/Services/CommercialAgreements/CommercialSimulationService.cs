using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.CommercialAgreements;

public sealed class CommercialSimulationService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger _logger;

    public CommercialSimulationService(VortexDbContext dbContext, ITenantPolicyProvider tenantPolicyProvider, ILogger logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<FreightPricingSimulationDto>> ProcessSimulationAsync(int companyId, RunFreightPricingSimulationRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ICommercialAgreementsPricingPolicy>(companyId);

            var totalKm = request.TotalKmRoundTrip;
            var efficiency = request.FuelEfficiencyKmPerLiter > 0 ? request.FuelEfficiencyKmPerLiter : 2.40m;
            var estimatedFuel = (totalKm / efficiency) * request.DieselCostPerLiter;
            var tiresCost = totalKm * 0.85m;
            var maintCost = totalKm * 1.20m;
            var driverCost = request.DriverWagesEstimated > 0 ? request.DriverWagesEstimated : (totalKm * 2.20m);
            var directCosts = estimatedFuel + request.EstimatedTollsCost + tiresCost + maintCost + driverCost;

            const decimal indirectPercent = 12.0m;
            var totalOperatingCost = directCosts + (directCosts * (indirectPercent / 100m));
            var targetMargin = Math.Max(request.TargetProfitMarginPercentage, policy.MinimumRequiredProfitMarginPercentage);
            var recommendedRate = totalOperatingCost / (1m - (targetMargin / 100m));

            var count = await _dbContext.FreightPricingSimulations.CountAsync(s => s.CompanyId == companyId, cancellationToken);
            var sim = new FreightPricingSimulation
            {
                CompanyId = companyId,
                FreightPricingQuoteId = request.FreightPricingQuoteId,
                SimulationFolio = $"SIM-{DateTime.UtcNow.Year}-{(count + 1):D5}",
                TotalKmRoundTrip = totalKm,
                EmptyKmPercent = request.EmptyKmPercent,
                DieselCostPerLiter = request.DieselCostPerLiter,
                FuelEfficiencyKmPerLiter = efficiency,
                EstimatedFuelExpense = Math.Round(estimatedFuel, 2),
                EstimatedTollsCost = Math.Round(request.EstimatedTollsCost, 2),
                TiresDepreciationPerKm = 0.85m,
                DriverWagesEstimated = Math.Round(driverCost, 2),
                MaintenanceReservePerKm = 1.20m,
                IndirectOverheadPercentage = indirectPercent,
                TargetProfitMarginPercentage = targetMargin,
                MinimumViableRate = Math.Round(totalOperatingCost, 2),
                RecommendedCommercialRate = Math.Round(recommendedRate, 2),
                ProjectedMarginAmount = Math.Round(recommendedRate - totalOperatingCost, 2),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _dbContext.FreightPricingSimulations.Add(sim);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<FreightPricingSimulationDto>.Success(new FreightPricingSimulationDto(
                sim.Id, sim.FreightPricingQuoteId, sim.SimulationFolio, sim.TotalKmRoundTrip, sim.EmptyKmPercent,
                sim.DieselCostPerLiter, sim.FuelEfficiencyKmPerLiter, sim.EstimatedFuelExpense, sim.EstimatedTollsCost,
                sim.TiresDepreciationPerKm, sim.DriverWagesEstimated, sim.MaintenanceReservePerKm,
                sim.IndirectOverheadPercentage, sim.TargetProfitMarginPercentage, sim.MinimumViableRate,
                sim.RecommendedCommercialRate, sim.ProjectedMarginAmount));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ejecutar simulación de costeo para empresa {CompanyId}", companyId);
            return Result<FreightPricingSimulationDto>.Failure("Error al ejecutar simulación.");
        }
    }
}
