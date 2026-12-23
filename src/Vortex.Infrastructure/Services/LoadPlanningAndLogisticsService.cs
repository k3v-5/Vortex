using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;
using Vortex.Application.Features.LoadPlanningAndLogistics.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class LoadPlanningAndLogisticsService : ILoadPlanningAndLogisticsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<LoadPlanningAndLogisticsService> _logger;

    public LoadPlanningAndLogisticsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<LoadPlanningAndLogisticsService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<LoadPlanningAndLogisticsKpiDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var activePlans = await _dbContext.LogisticsLoadPlans
                .Where(p => p.CompanyId == companyId && p.Status != "Completado" && p.Status != "Cancelado")
                .CountAsync(cancellationToken);

            var pendingOrders = await _dbContext.TransportOrderRequests
                .Where(o => o.CompanyId == companyId && (o.Status == "Registrado" || o.Status == "Programado"))
                .CountAsync(cancellationToken);

            var availableMadrinas = await _dbContext.CarHaulerMadrinaYardItems
                .Where(m => m.CompanyId == companyId && m.OperationalStatus == "Disponible")
                .CountAsync(cancellationToken);

            var vinsInTransit = await _dbContext.VehicleVinTrackingItems
                .Where(v => v.CompanyId == companyId && v.Status == "EnTransito")
                .CountAsync(cancellationToken);

            var totalRevenue = await _dbContext.TransportOrderRequests
                .Where(o => o.CompanyId == companyId && o.Status != "Cancelado")
                .SumAsync(o => (decimal?)o.AgreedFreightRate, cancellationToken) ?? 0.00m;

            var kpis = new LoadPlanningAndLogisticsKpiDto(
                activePlans,
                pendingOrders,
                availableMadrinas,
                vinsInTransit,
                totalRevenue
            );

            return Result<LoadPlanningAndLogisticsKpiDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de logística y planes de carga para empresa {CompanyId}", companyId);
            return Result<LoadPlanningAndLogisticsKpiDto>.Failure("Ocurrió un error al calcular los indicadores de planes de carga.");
        }
    }
}
