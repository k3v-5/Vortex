using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Application.Features.CostAccountingAndBudget.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CostAccountingAndBudgetService : ICostAccountingAndBudgetService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<CostAccountingAndBudgetService> _logger;

    public CostAccountingAndBudgetService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<CostAccountingAndBudgetService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<CostAccountingKpiDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var totalCostCenters = await _dbContext.CostCenters
                .Where(c => c.CompanyId == companyId && c.IsActive && !c.IsDeleted)
                .CountAsync(cancellationToken);

            var budgets = await _dbContext.AnnualBudgets
                .Where(b => b.CompanyId == companyId && !b.IsDeleted)
                .ToListAsync(cancellationToken);

            var totalBudget = budgets.Sum(b => b.TotalAnnualBudget);
            var totalExecuted = budgets.Sum(b => b.TotalExecutedAmount);
            var executionPct = totalBudget > 0 ? (totalExecuted / totalBudget) * 100m : 0m;

            var forecasts = await _dbContext.CashFlowForecastSchedules
                .Where(f => f.CompanyId == companyId && !f.IsDeleted && f.Status != "Cancelado")
                .ToListAsync(cancellationToken);

            var totalCobranza = forecasts.Where(f => f.ForecastType == "Cobranza").Sum(f => f.ExpectedAmount);
            var totalPagos = forecasts.Where(f => f.ForecastType == "Pago").Sum(f => f.ExpectedAmount);
            var netCashFlow = totalCobranza - totalPagos;

            var pendingPayments = forecasts.Count(f => f.ForecastType == "Pago" && f.Status == "Programado");
            var pendingCollections = forecasts.Count(f => f.ForecastType == "Cobranza" && f.Status == "Programado");

            var ratios = await _dbContext.FinancialRatioAnalyses
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .ToListAsync(cancellationToken);

            var avgLiquidity = ratios.Any() ? ratios.Average(r => r.LiquidityRatio) : 1.5000m;

            var kpis = new CostAccountingKpiDto(
                TotalActiveCostCenters: totalCostCenters,
                TotalAnnualBudgetMxn: totalBudget,
                TotalExecutedBudgetMxn: totalExecuted,
                BudgetExecutionPercentage: Math.Round(executionPct, 2),
                NetCashFlowForecastMxn: netCashFlow,
                AverageLiquidityRatio: Math.Round(avgLiquidity, 4),
                PendingPaymentCommitments: pendingPayments,
                PendingCollectionCommitments: pendingCollections
            );

            return Result<CostAccountingKpiDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de Contabilidad de Costos y Presupuestos para CompanyId {CompanyId}", companyId);
            return Result<CostAccountingKpiDto>.Failure("Ocurrió un error al calcular los indicadores financieros y presupuestales.");
        }
    }
}
