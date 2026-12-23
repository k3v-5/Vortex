using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Application.Features.EquipmentChecklist.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EquipmentChecklistService : IEquipmentChecklistService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;

    public EquipmentChecklistService(VortexDbContext dbContext, ITenantPolicyProvider tenantPolicyProvider)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
    }

    public async Task<Result<EquipmentChecklistKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var activeTemplates = await _dbContext.EquipmentChecklistTemplates
            .CountAsync(t => t.CompanyId == companyId && t.IsActive && !t.IsDeleted, cancellationToken);

        var pendingChecklists = await _dbContext.EquipmentChecklistExecutions
            .CountAsync(e => e.CompanyId == companyId && e.Status == "IN_PROGRESS" && !e.IsDeleted, cancellationToken);

        var completedMonth = await _dbContext.EquipmentChecklistExecutions
            .CountAsync(e => e.CompanyId == companyId && e.Status == "COMPLETED" && !e.IsDeleted, cancellationToken);

        var openPlans = await _dbContext.EquipmentActionPlans
            .CountAsync(p => p.CompanyId == companyId && (p.Status == "OPEN" || p.Status == "IN_PROGRESS") && !p.IsDeleted, cancellationToken);

        var criticalPlans = await _dbContext.EquipmentActionPlans
            .CountAsync(p => p.CompanyId == companyId && p.Severity == "CRITICAL" && p.Status == "OPEN" && !p.IsDeleted, cancellationToken);

        var availableTools = await _dbContext.WorkshopToolItems
            .CountAsync(t => t.CompanyId == companyId && t.Status == "AVAILABLE" && !t.IsDeleted, cancellationToken);

        var policy = _tenantPolicyProvider.GetPolicy<IEquipmentChecklistPolicy>(companyId);
        var calibrationLimit = DateTime.UtcNow.AddDays(-policy.ToolCalibrationMaxIntervalDays);

        var toolsCalibration = await _dbContext.WorkshopToolItems
            .CountAsync(t => t.CompanyId == companyId && t.RequiresCalibration && (!t.LastCalibrationUtc.HasValue || t.LastCalibrationUtc.Value < calibrationLimit) && !t.IsDeleted, cancellationToken);

        var availableContainers = await _dbContext.YardContainerInventories
            .CountAsync(c => c.CompanyId == companyId && c.Status == "AVAILABLE" && !c.IsDeleted, cancellationToken);

        var pendingRequests = await _dbContext.ServiceRequestTickets
            .CountAsync(s => s.CompanyId == companyId && s.Status == "PENDING" && !s.IsDeleted, cancellationToken);

        var kpis = new EquipmentChecklistKpisDto(
            activeTemplates,
            pendingChecklists,
            completedMonth,
            openPlans,
            criticalPlans,
            availableTools,
            toolsCalibration,
            availableContainers,
            pendingRequests
        );

        return Result<EquipmentChecklistKpisDto>.Success(kpis);
    }
}
