using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.AdvancedFreightOrders.DTOs;
using Vortex.Application.Features.AdvancedFreightOrders.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedFreightOrderService : IAdvancedFreightOrderService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<AdvancedFreightOrderService> _logger;

    public AdvancedFreightOrderService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<AdvancedFreightOrderService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<AdvancedFreightOrdersKpiDto>> GetKpisAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;

            var totalEdiBatches = await _context.EdiTransactionBatches
                .AsNoTracking()
                .Where(b => b.CompanyId == cid)
                .CountAsync(ct);

            var pendingLoadPlans = await _context.FreightOrderPlanHeaders
                .AsNoTracking()
                .Where(p => p.CompanyId == cid && p.Status != FreightOrderPlanStatus.Completed && p.Status != FreightOrderPlanStatus.Cancelled)
                .CountAsync(ct);

            var pendingChargesQuery = _context.FreightOrderAdditionalChargeRequests
                .AsNoTracking()
                .Where(c => c.CompanyId == cid && c.Status == AdditionalChargeStatus.Requested);

            var pendingChargesCount = await pendingChargesQuery.CountAsync(ct);
            var pendingChargesAmount = await pendingChargesQuery.SumAsync(c => (decimal?)c.RequestedAmount, ct) ?? 0m;

            var highRiskDispatches = await _context.FreightOrderDispatchAuditItems
                .AsNoTracking()
                .Where(d => d.CompanyId == cid && !d.IsRegularized && d.RiskLevel == "ALTO")
                .CountAsync(ct);

            var kpis = new AdvancedFreightOrdersKpiDto(
                TotalEdiBatchesReceived: totalEdiBatches,
                TotalPendingLoadPlans: pendingLoadPlans,
                PendingAdditionalChargesCount: pendingChargesCount,
                TotalAdditionalChargesAmount: pendingChargesAmount,
                HighRiskUnbilledDispatchesCount: highRiskDispatches
            );

            return Result<AdvancedFreightOrdersKpiDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener KPIs de pedidos de carga avanzados para empresa {CompanyId}", companyId);
            return Result<AdvancedFreightOrdersKpiDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }
}
