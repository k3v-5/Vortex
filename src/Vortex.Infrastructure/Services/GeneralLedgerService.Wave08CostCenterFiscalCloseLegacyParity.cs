using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<IReadOnlyList<CostCenterItemWave08Dto>>> GetCostCentersWave08Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.CostCenters
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Code.Contains(search) || c.Name.Contains(search));

        var items = await query
            .OrderBy(c => c.Code)
            .Select(c => new CostCenterItemWave08Dto(c.Id, c.Code, c.Name, c.CostType, c.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CostCenterItemWave08Dto>>.Success(items);
    }

    public async Task<Result<string>> AssignCostCenterToJournalItemWave08Async(
        int companyId, CostCenterAssignmentWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var item = await _dbContext.AccountingJournalEntryItems
            .Include(i => i.JournalEntry)
            .FirstOrDefaultAsync(i => i.Id == request.JournalEntryItemId && !i.IsDeleted, ct);
        if (item == null || item.JournalEntry?.CompanyId != companyId)
            return Result<string>.Failure("Partida contable no encontrada.", "JOURNAL_ITEM_NOT_FOUND");

        item.CostCenterCode = request.CostCenterCode.Trim();
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Centro de costo {item.CostCenterCode} asignado.");
    }

    public async Task<Result<FiscalYearCloseWave08Response>> UpdateFiscalYearClosePeriodWave08Async(
        int companyId, FiscalYearCloseWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var period = await _dbContext.AccountingFiscalPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FiscalYear == request.FiscalYear
                && p.FiscalMonth == request.FiscalMonth && !p.IsDeleted, ct);

        var now = DateTime.UtcNow;
        var target = string.Equals(request.TargetStatus, "Cerrado", StringComparison.OrdinalIgnoreCase) ? "Cerrado" : "Abierto";

        if (period == null)
        {
            period = new AccountingFiscalPeriod
            {
                CompanyId = companyId,
                FiscalYear = request.FiscalYear,
                FiscalMonth = request.FiscalMonth,
                PeriodStatus = target,
                CreatedAtUtc = now,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
            };
            _dbContext.AccountingFiscalPeriods.Add(period);
        }
        else
        {
            period.PeriodStatus = target;
            period.UpdatedAtUtc = now;
            period.UpdatedBy = user;
        }

        if (target == "Cerrado")
        {
            period.ClosedAtUtc = now;
            period.ClosedBy = user;
        }
        else
        {
            period.ReopenedAtUtc = now;
            period.ReopenedBy = user;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<FiscalYearCloseWave08Response>.Success(new FiscalYearCloseWave08Response(
            period.Id, period.FiscalYear, period.FiscalMonth, period.PeriodStatus,
            $"Periodo {period.FiscalYear}-{period.FiscalMonth:D2} actualizado a {period.PeriodStatus}."));
    }
}
