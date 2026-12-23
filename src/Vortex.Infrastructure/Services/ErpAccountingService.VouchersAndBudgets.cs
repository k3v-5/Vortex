using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Accounting.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class ErpAccountingService
{
    public async Task<IReadOnlyList<InProcessAccountingVoucherDto>> GetInProcessVouchersAsync(int companyId)
    {
        return await _context.InProcessAccountingVouchers
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .OrderByDescending(e => e.VoucherDateUtc)
            .Select(e => new InProcessAccountingVoucherDto(
                e.Id, e.CompanyId, e.VoucherFolio, e.VoucherType, e.PeriodId,
                e.VoucherDateUtc, e.ConceptDescription, e.TotalDebitMxn, e.TotalCreditMxn,
                e.IsBalanced, e.Status, e.CreatedBy, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<InProcessAccountingVoucherDto> CreateInProcessVoucherAsync(CreateInProcessVoucherRequest request, int companyId)
    {
        var isBalanced = Math.Abs(request.TotalDebitMxn - request.TotalCreditMxn) < 0.01m;
        var voucher = new InProcessAccountingVoucher
        {
            CompanyId = companyId,
            VoucherFolio = request.VoucherFolio,
            VoucherType = request.VoucherType,
            PeriodId = request.PeriodId,
            VoucherDateUtc = request.VoucherDateUtc,
            ConceptDescription = request.ConceptDescription,
            TotalDebitMxn = request.TotalDebitMxn,
            TotalCreditMxn = request.TotalCreditMxn,
            IsBalanced = isBalanced,
            Status = "EN_PROCESO",
            CreatedBy = request.CreatedBy
        };
        _context.InProcessAccountingVouchers.Add(voucher);
        await _context.SaveChangesAsync();

        return new InProcessAccountingVoucherDto(
            voucher.Id, voucher.CompanyId, voucher.VoucherFolio, voucher.VoucherType,
            voucher.PeriodId, voucher.VoucherDateUtc, voucher.ConceptDescription,
            voucher.TotalDebitMxn, voucher.TotalCreditMxn, voucher.IsBalanced,
            voucher.Status, voucher.CreatedBy, voucher.CreatedAtUtc);
    }

    public async Task<InProcessAccountingVoucherDto> PostAccountingVoucherAsync(PostAccountingVoucherRequest request, int companyId)
    {
        var voucher = await _context.InProcessAccountingVouchers.FirstOrDefaultAsync(e => e.Id == request.VoucherId && e.CompanyId == companyId)
            ?? throw new InvalidOperationException($"La póliza {request.VoucherId} no existe.");

        var policy = _policyProvider.GetPolicy<IErpAccountingPolicy>(companyId);
        if (policy.RequiresVoucherBalancedCheckBeforePosting() && !voucher.IsBalanced)
        {
            throw new InvalidOperationException($"La póliza {voucher.VoucherFolio} no está cuadrada (Débito: ${voucher.TotalDebitMxn:N2} vs Crédito: ${voucher.TotalCreditMxn:N2}). No se puede afectar contabilidad.");
        }

        voucher.Status = "APLICADA";
        await _context.SaveChangesAsync();

        return new InProcessAccountingVoucherDto(
            voucher.Id, voucher.CompanyId, voucher.VoucherFolio, voucher.VoucherType,
            voucher.PeriodId, voucher.VoucherDateUtc, voucher.ConceptDescription,
            voucher.TotalDebitMxn, voucher.TotalCreditMxn, voucher.IsBalanced,
            voucher.Status, voucher.CreatedBy, voucher.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<CorporateBudgetPlanningDto>> GetCorporateBudgetsAsync(int companyId)
    {
        return await _context.CorporateBudgetPlannings
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .OrderBy(e => e.AccountCode)
            .Select(e => new CorporateBudgetPlanningDto(
                e.Id, e.CompanyId, e.FiscalYear, e.AccountId, e.AccountCode,
                e.CostCenterCode, e.AllocatedBudgetMxn, e.ExecutedBudgetMxn,
                e.RemainingBudgetMxn, e.VariancePercentage, e.Notes, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<CorporateBudgetPlanningDto> CreateCorporateBudgetAsync(CreateCorporateBudgetRequest request, int companyId)
    {
        var budget = new CorporateBudgetPlanning
        {
            CompanyId = companyId,
            FiscalYear = request.FiscalYear,
            AccountId = request.AccountId,
            AccountCode = request.AccountCode,
            CostCenterCode = request.CostCenterCode,
            AllocatedBudgetMxn = request.AllocatedBudgetMxn,
            ExecutedBudgetMxn = 0,
            RemainingBudgetMxn = request.AllocatedBudgetMxn,
            VariancePercentage = 0,
            Notes = request.Notes
        };
        _context.CorporateBudgetPlannings.Add(budget);
        await _context.SaveChangesAsync();

        return new CorporateBudgetPlanningDto(
            budget.Id, budget.CompanyId, budget.FiscalYear, budget.AccountId,
            budget.AccountCode, budget.CostCenterCode, budget.AllocatedBudgetMxn,
            budget.ExecutedBudgetMxn, budget.RemainingBudgetMxn, budget.VariancePercentage,
            budget.Notes, budget.CreatedAtUtc);
    }
}
