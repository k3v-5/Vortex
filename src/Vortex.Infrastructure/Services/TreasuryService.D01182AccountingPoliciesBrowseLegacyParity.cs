using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<AccountingPolicyBrowseSummaryLegacyDto>> QueryAccountingPoliciesBrowseLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        int? periodNumber = null,
        string? voucherType = null,
        string? status = null,
        string? sourceModule = null,
        bool onlyUnbalanced = false,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingPolicyBrowseSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.JournalVouchers.AsNoTracking().Where(v => v.CompanyId == companyId);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(v => v.FiscalYear == fiscalYear.Value);
        if (periodNumber.HasValue && periodNumber.Value > 0)
            query = query.Where(v => v.PeriodNumber == periodNumber.Value);
        if (!string.IsNullOrWhiteSpace(voucherType) && !string.Equals(voucherType.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(v => v.VoucherType.ToUpper() == voucherType.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(v => v.Status.ToUpper() == status.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(sourceModule))
            query = query.Where(v => v.SourceModule.ToUpper().Contains(sourceModule.Trim().ToUpperInvariant()));
        if (onlyUnbalanced)
            query = query.Where(v => !v.IsBalanced || v.TotalDebits != v.TotalCredits);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(v =>
                v.Concept.ToUpper().Contains(term) ||
                v.Series.ToUpper().Contains(term) ||
                (v.Beneficiary != null && v.Beneficiary.ToUpper().Contains(term)) ||
                v.Folio.ToString().Contains(term));
        }

        var rows = await query
            .OrderByDescending(v => v.FiscalYear)
            .ThenByDescending(v => v.PeriodNumber)
            .ThenByDescending(v => v.Folio)
            .ToListAsync(ct);

        var items = rows.Select(v => new AccountingPolicyBrowseItemLegacyDto(
            v.Id, v.FiscalYear, v.PeriodNumber, v.VoucherType, v.Series, v.Folio,
            v.Concept, v.VoucherDateUtc, v.TotalDebits, v.TotalCredits,
            v.IsBalanced && Math.Abs(v.TotalDebits - v.TotalCredits) < 0.005m,
            v.Status, v.Beneficiary, v.SourceModule)).ToList();

        int balanced = items.Count(i => i.IsBalanced);
        int unbalanced = items.Count - balanced;

        return Result<AccountingPolicyBrowseSummaryLegacyDto>.Success(new AccountingPolicyBrowseSummaryLegacyDto(
            items.Count, balanced, unbalanced,
            items.Sum(i => i.TotalDebits), items.Sum(i => i.TotalCredits), items));
    }
}
