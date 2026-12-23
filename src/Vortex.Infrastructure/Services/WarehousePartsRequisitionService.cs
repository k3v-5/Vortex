using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.WarehousePartsRequisition;
using Vortex.Application.Features.WarehousePartsRequisition.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class WarehousePartsRequisitionService : IWarehousePartsRequisitionService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<WarehousePartsRequisitionService> _logger;

    public WarehousePartsRequisitionService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<WarehousePartsRequisitionService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<WarehousePartsKpiSummaryDto> GetKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);
        var policy = _policyProvider.GetPolicy<IWarehousePartsRequisitionPolicy>(companyId);

        var activeWarehouses = await _dbContext.WarehouseLocations
            .CountAsync(w => w.CompanyId == companyId && w.Status == "ACTIVE", ct);

        var items = await _dbContext.WarehousePartItems
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId)
            .ToListAsync(ct);

        decimal totalValuation = items.Sum(i => i.CurrentStock * i.AverageUnitCost);
        int belowMin = items.Count(i => policy.IsStockBelowMinimumAlert(i.CurrentStock, i.MinimumStock));

        int pendingReqs = await _dbContext.WarehouseRequisitions
            .CountAsync(r => r.CompanyId == companyId && r.RequisitionStatus == "PENDING_APPROVAL", ct);

        int inTransit = await _dbContext.WarehouseInterTransfers
            .CountAsync(t => t.CompanyId == companyId && t.TransferStatus == "IN_TRANSIT", ct);

        int recovered = await _dbContext.WarehouseMaterialRecoveries
            .CountAsync(r => r.CompanyId == companyId && r.Status == "REGISTERED", ct);

        return new WarehousePartsKpiSummaryDto(
            totalValuation,
            activeWarehouses,
            belowMin,
            pendingReqs,
            inTransit,
            recovered
        );
    }
}
