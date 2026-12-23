using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedPayrollService : ISpecializedPayrollService
{
    private readonly VortexDbContext _dbContext;
    private readonly IEnumerable<ISpecializedPayrollPolicy> _policies;
    private readonly ITenantPolicyProvider? _policyProvider;

    public SpecializedPayrollService(
        VortexDbContext dbContext,
        IEnumerable<ISpecializedPayrollPolicy> policies,
        ITenantPolicyProvider? policyProvider = null)
    {
        _dbContext = dbContext;
        _policies = policies;
        _policyProvider = policyProvider;
    }

    private ISpecializedPayrollPolicy GetPolicy(int companyId)
    {
        var resolved = _policyProvider?.GetPolicy<ISpecializedPayrollPolicy>(companyId);
        if (resolved != null) return resolved;

        bool isSpecialized = TenantPolicyProvider.ResolveIsStrictFromDb<ISpecializedPayrollPolicy>(_dbContext, companyId);
        return TenantPolicyDefaults.ResolveFromCollection(_policies, companyId, p => p.CompanyId, isSpecialized)
               ?? _policies.FirstOrDefault()
               ?? new SpecializedPayrollDefaultPolicy();
    }

    public async Task<Result<SpecializedPayrollKpiSummaryDto>> GetDashboardKpiSummaryAsync(int companyId)
    {

        var bonusList = await _dbContext.YearEndBonusCalculationRecords
            .Where(b => b.FiscalYear == 2026)
            .ToListAsync();

        var ptuList = await _dbContext.PtuProfitSharingCalculationRecords
            .Where(p => p.FiscalYear == 2025)
            .ToListAsync();

        var alimonies = await _dbContext.EmployeeCourtOrderedAlimonyRecords
            .Where(a => a.Status == "ACTIVO")
            .ToListAsync();

        var fonacot = await _dbContext.EmployeeFonacotCreditRecords
            .Where(f => f.Status == "VIGENTE")
            .ToListAsync();

        var stateTaxes = await _dbContext.StatePayrollTaxRateConfigurations
            .Where(s => s.Status == "ACTIVO")
            .ToListAsync();

        var provisions = await _dbContext.PayrollLaborLiabilityProvisionRules
            .Where(p => p.Status == "ACTIVO")
            .ToListAsync();

        var totalGrossBonus = bonusList.Sum(b => b.GrossBonusAmountFiscal);
        var totalNonFiscalBonus = bonusList.Sum(b => b.NonFiscalBonusAmount);
        var totalWithheldIsr = bonusList.Sum(b => b.WithheldIsrAmount);
        var totalDistributedPtu = ptuList.Sum(p => p.FinalCappedPtuAmount);
        var monthlyAlimony = alimonies.Sum(a => a.FixedDiscountAmount > 0 ? a.FixedDiscountAmount : 4500.00m);
        var monthlyFonacot = fonacot.Sum(f => f.MonthlyRetentionAmount);
        var monthlyStateTax = stateTaxes.Sum(s => s.MonthlyTaxPayable);
        var monthlyProvisions = provisions.Count * 185000.00m;

        var dto = new SpecializedPayrollKpiSummaryDto(
            TotalEmployeesEligibleForBonus: bonusList.Count,
            TotalGrossBonusFiscalAmount: totalGrossBonus,
            TotalNonFiscalBonusAmount: totalNonFiscalBonus,
            TotalWithheldIsrBonus: totalWithheldIsr,
            TotalEmployeesEligibleForPtu: ptuList.Count,
            TotalDistributedPtuAmount: totalDistributedPtu,
            ActiveAlimonyOrdersCount: alimonies.Count,
            MonthlyAlimonyWithholdingTotal: monthlyAlimony,
            ActiveFonacotCreditsCount: fonacot.Count,
            MonthlyFonacotWithholdingTotal: monthlyFonacot,
            MonthlyStateTaxTotalPayable: monthlyStateTax,
            MonthlyLaborProvisionReserveTotal: monthlyProvisions
        );

        return Result<SpecializedPayrollKpiSummaryDto>.Success(dto);
    }
}
