using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService : ICorporateGovernanceService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<CorporateGovernanceService> _logger;
    private readonly IInstantMessagingIntegrationClient? _messagingClient;

    public CorporateGovernanceService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<CorporateGovernanceService> logger,
        IInstantMessagingIntegrationClient? messagingClient = null)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _messagingClient = messagingClient;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<CorporateGovernanceKpisDto>> GetKpisAsync(CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;

        var shareholders = await _dbContext.CorporateShareholders
            .Where(e => e.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        var totalShareholders = shareholders.Count;
        var totalShareholdingPct = shareholders.Sum(e => e.ShareholdingPercentage);

        var companyGroupsCount = await _dbContext.CorporateCompanyGroups
            .CountAsync(e => e.CompanyId == companyId, cancellationToken);

        var parametersCount = await _dbContext.CompanyParameterSettings
            .CountAsync(e => e.CompanyId == companyId, cancellationToken);

        var basesCount = await _dbContext.OperatingBases
            .CountAsync(e => e.CompanyId == companyId && e.Status == "ACTIVO", cancellationToken);

        var deptsCount = await _dbContext.CorporateDepartments
            .CountAsync(e => e.CompanyId == companyId, cancellationToken);

        var positionsCount = await _dbContext.CorporateJobPositions
            .CountAsync(e => e.CompanyId == companyId, cancellationToken);

        var requisitions = await _dbContext.PersonnelRequisitions
            .Where(e => e.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        var pendingReqs = requisitions.Count(e => e.Status == "PENDIENTE" || e.Status == "APROBADA_RH");
        var approvedReqs = requisitions.Count(e => e.Status == "APROBADA_DIR");
        var activeVacancies = requisitions.Where(e => e.Status != "CANCELADA" && e.Status != "CUBIERTA").Sum(e => e.PositionsRequestedCount);

        var kpi = new CorporateGovernanceKpisDto(
            totalShareholders,
            totalShareholdingPct,
            companyGroupsCount,
            parametersCount,
            basesCount,
            deptsCount,
            positionsCount,
            pendingReqs,
            approvedReqs,
            activeVacancies
        );

        return Result<CorporateGovernanceKpisDto>.Success(kpi);
    }

}
