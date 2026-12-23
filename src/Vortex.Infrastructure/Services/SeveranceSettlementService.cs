using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SeveranceSettlementService : ISeveranceSettlementService
{
    private readonly VortexDbContext _context;
    private readonly IEnumerable<ISeveranceSettlementPolicy> _policies;
    private readonly ITenantPolicyProvider? _policyProvider;

    public SeveranceSettlementService(
        VortexDbContext context,
        IEnumerable<ISeveranceSettlementPolicy> policies,
        ITenantPolicyProvider? policyProvider = null)
    {
        _context = context;
        _policies = policies;
        _policyProvider = policyProvider;
    }

    private ISeveranceSettlementPolicy GetPolicy(int companyId)
    {
        var resolved = _policyProvider?.GetPolicy<ISeveranceSettlementPolicy>(companyId);
        if (resolved != null) return resolved;

        bool isSpecialized = TenantPolicyProvider.ResolveIsStrictFromDb<ISeveranceSettlementPolicy>(_context, companyId);
        return TenantPolicyDefaults.ResolveFromCollection(_policies, companyId, p => p.CompanyId, isSpecialized)
               ?? new SeveranceSettlementDefaultPolicy();
    }

    public async Task<SeveranceKpiSummaryDto> GetKpiSummaryAsync(int companyId)
    {
        var settlements = await _context.PayrollSeveranceSettlements
            .Where(s => s.CompanyId == companyId)
            .ToListAsync();

        var pendingReqs = await _context.EmployeeTerminationRequests
            .CountAsync(r => r.CompanyId == companyId && r.Status == "PendingSettlement");

        return new SeveranceKpiSummaryDto(
            TotalSettlementsCalculated: settlements.Count,
            TotalSettlementsAuthorized: settlements.Count(s => s.SettlementStatus == "Authorized" || s.SettlementStatus == "Disbursed" || s.SettlementStatus == "Stamped"),
            TotalSettlementsDisbursed: settlements.Count(s => s.SettlementStatus == "Disbursed"),
            TotalSettlementsStamped: settlements.Count(s => s.IsStampedCfdi),
            TotalDisbursedFiscalAmount: settlements.Where(s => s.SettlementStatus == "Disbursed").Sum(s => s.NetFiscalPayable),
            TotalDisbursedNonFiscalAmount: settlements.Where(s => s.SettlementStatus == "Disbursed").Sum(s => s.NetNonFiscalPayable),
            TotalRetainedIsrAmount: settlements.Sum(s => s.IsrOrdinaryRetained + s.IsrSeveranceRetained),
            PendingTerminationRequestsCount: pendingReqs
        );
    }
}
