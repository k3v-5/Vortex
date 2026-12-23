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
    public async Task<IReadOnlyList<SapAccountConceptDto>> GetSapConceptsAsync(int companyId)
    {
        return await _context.SapAccountConcepts
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .OrderBy(e => e.ConceptCode)
            .Select(e => new SapAccountConceptDto(
                e.Id, e.CompanyId, e.ConceptCode, e.ConceptName, e.SapAccountCode,
                e.AccountType, e.CostCenterSapCode, e.TaxIndicatorSap, e.IsActive,
                e.Description, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<SapAccountConceptDto> CreateSapConceptAsync(CreateSapAccountConceptRequest request, int companyId)
    {
        var concept = new SapAccountConcept
        {
            CompanyId = companyId,
            ConceptCode = request.ConceptCode,
            ConceptName = request.ConceptName,
            SapAccountCode = request.SapAccountCode,
            AccountType = request.AccountType,
            CostCenterSapCode = request.CostCenterSapCode,
            TaxIndicatorSap = request.TaxIndicatorSap,
            IsActive = true,
            Description = request.Description
        };
        _context.SapAccountConcepts.Add(concept);
        await _context.SaveChangesAsync();

        return new SapAccountConceptDto(
            concept.Id, concept.CompanyId, concept.ConceptCode, concept.ConceptName,
            concept.SapAccountCode, concept.AccountType, concept.CostCenterSapCode,
            concept.TaxIndicatorSap, concept.IsActive, concept.Description, concept.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<AccountingPeriodDto>> GetAccountingPeriodsAsync(int companyId)
    {
        return await _context.ErpAccountingPeriods
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .OrderByDescending(e => e.FiscalYear)
            .ThenByDescending(e => e.PeriodMonth)
            .Select(e => new AccountingPeriodDto(
                e.Id, e.CompanyId, e.FiscalYear, e.PeriodMonth, e.PeriodName,
                e.StartDateUtc, e.EndDateUtc, e.IsClosed, e.AllowAdjustmentEntries,
                e.ClosedBy, e.ClosedDateUtc, e.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task<AccountingPeriodDto> CreateAccountingPeriodAsync(CreateAccountingPeriodRequest request, int companyId)
    {
        var period = new ErpAccountingPeriod
        {
            CompanyId = companyId,
            FiscalYear = request.FiscalYear,
            PeriodMonth = request.PeriodMonth,
            PeriodName = request.PeriodName,
            StartDateUtc = request.StartDateUtc,
            EndDateUtc = request.EndDateUtc,
            IsClosed = false,
            AllowAdjustmentEntries = request.AllowAdjustmentEntries
        };
        _context.ErpAccountingPeriods.Add(period);
        await _context.SaveChangesAsync();

        return new AccountingPeriodDto(
            period.Id, period.CompanyId, period.FiscalYear, period.PeriodMonth,
            period.PeriodName, period.StartDateUtc, period.EndDateUtc, period.IsClosed,
            period.AllowAdjustmentEntries, period.ClosedBy, period.ClosedDateUtc, period.CreatedAtUtc);
    }

    public async Task<AccountingPeriodDto> CloseAccountingPeriodAsync(CloseAccountingPeriodRequest request, int companyId)
    {
        var period = await _context.ErpAccountingPeriods.FirstOrDefaultAsync(e => e.Id == request.PeriodId && e.CompanyId == companyId)
            ?? throw new InvalidOperationException($"El período contable {request.PeriodId} no existe.");

        var policy = _policyProvider.GetPolicy<IErpAccountingPolicy>(companyId);
        var unbalancedCount = await _context.InProcessAccountingVouchers
            .CountAsync(v => v.CompanyId == companyId && v.PeriodId == period.Id && !v.IsBalanced && v.Status != "CANCELADA");

        if (!policy.CanClosePeriodWithUnbalancedVouchers(unbalancedCount))
        {
            throw new InvalidOperationException($"No se puede cerrar el período {period.PeriodName}: existen {unbalancedCount} póliza(s) descuadradas.");
        }

        period.IsClosed = true;
        period.ClosedBy = request.ClosedBy;
        period.ClosedDateUtc = DateTime.UtcNow;
        period.AllowAdjustmentEntries = false;

        await _context.SaveChangesAsync();

        return new AccountingPeriodDto(
            period.Id, period.CompanyId, period.FiscalYear, period.PeriodMonth,
            period.PeriodName, period.StartDateUtc, period.EndDateUtc, period.IsClosed,
            period.AllowAdjustmentEntries, period.ClosedBy, period.ClosedDateUtc, period.CreatedAtUtc);
    }
}
