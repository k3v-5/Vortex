using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TripCashAdvanceService
{
    public async Task<Result<TravelExpenseAdvanceReportResultLegacyDto>> QueryTravelExpenseAdvancesReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? operatorSearch = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<TravelExpenseAdvanceReportResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var today = DateTime.UtcNow.Date;
        var effectiveStart = (!startDateUtc.HasValue || startDateUtc.Value.Year <= 1900) ? today : startDateUtc.Value.Date;
        var effectiveEnd = (!endDateUtc.HasValue || endDateUtc.Value.Year <= 1900) ? today : endDateUtc.Value.Date;

        var query = _dbContext.TripCashAdvanceDisbursements
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted
                        && a.CreatedAtUtc >= effectiveStart && a.CreatedAtUtc < effectiveEnd.AddDays(1));

        if (!string.IsNullOrWhiteSpace(operatorSearch))
        {
            var term = operatorSearch.Trim().ToUpperInvariant();
            query = query.Where(a => a.OperatorName.ToUpper().Contains(term) || a.TripReference.ToUpper().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var s = status.Trim().ToUpperInvariant();
            query = query.Where(a => a.Status.ToUpper() == s);
        }

        var rows = await query.OrderByDescending(a => a.CreatedAtUtc).ToListAsync(cancellationToken);

        var items = rows.Select(a =>
        {
            bool hasBank = !string.IsNullOrWhiteSpace(a.RecipientAccount);
            bool hasAcct = a.ConceptId > 0;
            string rowColor = (!hasBank || !hasAcct) ? "#FC9B9B" : "#FFFFFF";
            return new TravelExpenseAdvanceReportItemLegacyDto(
                a.Id, a.AdvanceNumber, a.AssignmentOrderId, a.TripReference, a.OperatorId, a.OperatorName,
                a.Amount, a.Currency, a.DisbursementMethod, a.RecipientAccount, a.RecipientBank,
                a.ConceptId, a.Status, hasBank, hasAcct, rowColor, a.CreatedAtUtc);
        }).ToList();

        return Result<TravelExpenseAdvanceReportResultLegacyDto>.Success(
            new TravelExpenseAdvanceReportResultLegacyDto(
                effectiveStart,
                effectiveEnd,
                items.Count,
                rows.Sum(a => a.Amount),
                items.Count(i => i.RowColorHex == "#FC9B9B"),
                items));
    }
}
