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
    public async Task<Result<PettyCashClearanceReportResultLegacyDto>> QueryPettyCashClearanceReportLegacyAsync(
        int companyId,
        string? applicantName = null,
        string? conceptName = null,
        string? voucherType = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PettyCashClearanceReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.PettyCashVoucherClearanceRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.MovementDateUtc >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(x => x.MovementDateUtc <= end);
        }

        if (!string.IsNullOrWhiteSpace(applicantName))
        {
            var term = applicantName.Trim();
            query = query.Where(x => x.ApplicantName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(conceptName))
        {
            var term = conceptName.Trim();
            query = query.Where(x => x.ConceptName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(voucherType))
        {
            var term = voucherType.Trim();
            query = query.Where(x =>
                x.PayrollAdjustmentType.Contains(term) ||
                x.ClearanceActionNote.Contains(term) ||
                x.Status.Contains(term));
        }

        var items = await query
            .OrderByDescending(x => x.MovementDateUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new PettyCashClearanceReportItemLegacyDto(
                x.Id,
                x.MovementFolio,
                x.PettyCashBoxId,
                x.PettyCashBoxName,
                x.ApplicantName,
                x.ConceptName,
                x.RequestedAmount,
                x.VerifiedAmount,
                x.RequestedAmount - x.VerifiedAmount,
                x.MovementDateUtc,
                x.Status,
                x.PayrollAdjustmentType,
                x.PolicyNumber,
                x.ClearanceActionNote))
            .ToListAsync(ct);

        return Result<PettyCashClearanceReportResultLegacyDto>.Success(
            new PettyCashClearanceReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.RequestedAmount),
                items.Sum(i => i.VerifiedAmount),
                items.Sum(i => i.PendingBalance),
                items));
    }
}
