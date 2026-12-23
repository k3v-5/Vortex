using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedOperationsPayrollService : ISpecializedOperationsPayrollService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext? _tenantContext;

    public SpecializedOperationsPayrollService(
        VortexDbContext context,
        ITenantPolicyProvider? policyProvider = null,
        ITenantContext? tenantContext = null)
    {
        _context = context;
        _policyProvider = policyProvider ?? new FallbackSpecializedOperationsPolicyProvider(context);
        _tenantContext = tenantContext;
    }

    private ISpecializedOperationsPayrollPolicy GetPolicy(int companyId)
    {
        var resolved = _policyProvider.GetPolicy<ISpecializedOperationsPayrollPolicy>(companyId);
        if (resolved != null) return resolved;

        return new FallbackSpecializedOperationsPolicyProvider(_context)
            .GetPolicy<ISpecializedOperationsPayrollPolicy>(companyId);
    }

    public async Task<SpecializedOperationsKpiSummaryDto> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {

        var cadetReceipts = await _context.OperatorSchoolPayrollReceipts
            .Where(r => r.CompanyId == companyId)
            .ToListAsync(ct);

        var lasherReceipts = await _context.CargoLashingPayrollReceipts
            .Where(r => r.CompanyId == companyId)
            .ToListAsync(ct);

        var bonusCount = await _context.SpecializedProductivityBonusRules
            .CountAsync(b => b.CompanyId == companyId && b.IsActive, ct);

        var deductionCount = await _context.FleetGroupDeductionRules
            .CountAsync(d => d.CompanyId == companyId && d.IsActive, ct);

        var extraordinaryReceipts = await _context.ExtraordinaryPayrollReceiptRecords
            .Where(e => e.CompanyId == companyId)
            .ToListAsync(ct);

        return new SpecializedOperationsKpiSummaryDto(
            ActiveCadetsCount: cadetReceipts.Select(r => r.OperatorId).Distinct().Count(),
            CadetsDisbursedAmountMonth: cadetReceipts.Sum(r => r.NetPayment),
            ActiveLashersCount: lasherReceipts.Select(r => r.WorkerId).Distinct().Count(),
            LashingsDisbursedAmountMonth: lasherReceipts.Sum(r => r.NetPayment),
            ActiveBonusRulesCount: bonusCount,
            ActiveFleetDeductionsCount: deductionCount,
            PendingExtraordinaryReceiptsCount: extraordinaryReceipts.Count(e => e.Status == "PENDING_AUTHORIZATION"),
            TotalExtraordinaryDisbursedMonth: extraordinaryReceipts.Where(e => e.Status == "AUTHORIZED" || e.Status == "PAID").Sum(e => e.NetAmount)
        );
    }

    private sealed class FallbackSpecializedOperationsPolicyProvider : ITenantPolicyProvider
    {
        private readonly VortexDbContext _dbContext;
        private readonly ISpecializedOperationsPayrollPolicy[] _policies =
        [
            new SpecializedOperationsPayrollSpecializedPolicy(),
            new SpecializedOperationsPayrollStandardPolicy()
        ];

        public FallbackSpecializedOperationsPolicyProvider(VortexDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
        {
            if (typeof(TPolicy) == typeof(ISpecializedOperationsPayrollPolicy))
            {
                bool isSpecialized = TenantPolicyProvider.ResolveIsStrictFromDb<ISpecializedOperationsPayrollPolicy>(_dbContext, companyId);
                var match = TenantPolicyDefaults.ResolveFromCollection(_policies, companyId, p => p.CompanyId, isSpecialized) ?? _policies.Last();
                return (TPolicy)(object)match;
            }
            throw new NotSupportedException($"No fallback policy for {typeof(TPolicy).Name}");
        }
    }
}
