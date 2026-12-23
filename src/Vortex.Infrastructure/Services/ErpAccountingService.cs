using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Accounting.Dtos;
using Vortex.Application.Features.Accounting.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class ErpAccountingService : IErpAccountingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;

    public ErpAccountingService(VortexDbContext context, ITenantPolicyProvider policyProvider)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
    }

    public async Task<ErpAccountingKpisDto> GetKpisAsync(int companyId)
    {

        var sapCount = await _context.SapAccountConcepts.CountAsync(e => e.CompanyId == companyId);
        var openPeriods = await _context.ErpAccountingPeriods.CountAsync(e => e.CompanyId == companyId && !e.IsClosed);
        var inProcessVouchers = await _context.InProcessAccountingVouchers.CountAsync(e => e.CompanyId == companyId && e.Status == "EN_PROCESO");
        var voucherDebits = await _context.InProcessAccountingVouchers.Where(e => e.CompanyId == companyId).SumAsync(e => e.TotalDebitMxn);
        var voucherCredits = await _context.InProcessAccountingVouchers.Where(e => e.CompanyId == companyId).SumAsync(e => e.TotalCreditMxn);
        var budgetAllocated = await _context.CorporateBudgetPlannings.Where(e => e.CompanyId == companyId).SumAsync(e => e.AllocatedBudgetMxn);
        var budgetExecuted = await _context.CorporateBudgetPlannings.Where(e => e.CompanyId == companyId).SumAsync(e => e.ExecutedBudgetMxn);
        var pendingTransfers = await _context.InterAccountFundTransfers.CountAsync(e => e.CompanyId == companyId && e.Status == "PENDIENTE");
        var totalTransferred = await _context.InterAccountFundTransfers.Where(e => e.CompanyId == companyId && e.Status == "APLICADO").SumAsync(e => e.TransferAmountMxn);
        var closedCutoffs = await _context.FinancialBillingCutoffs.CountAsync(e => e.CompanyId == companyId && (e.Status == "CERRADO" || e.Status == "CONCILIADO"));
        var overdueBalance = await _context.LogisticsAgingBalanceItems.Where(e => e.CompanyId == companyId && e.DaysOverdue > 0).SumAsync(e => e.CurrentBalanceMxn);
        var activeCards = await _context.CorporateExpenseCards.CountAsync(e => e.CompanyId == companyId && e.Status == "ACTIVA");

        return new ErpAccountingKpisDto(
            sapCount,
            openPeriods,
            inProcessVouchers,
            voucherDebits,
            voucherCredits,
            budgetAllocated,
            budgetExecuted,
            pendingTransfers,
            totalTransferred,
            closedCutoffs,
            overdueBalance,
            activeCards
        );
    }
}
