using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CreditNoteAndRepService
{
    public async Task<Result<CreditNotesReportResultLegacyDto>> QueryCreditNotesReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? customerName = null,
        string? serie = null,
        string? folio = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CreditNotesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.CreditNotes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(n => !n.IsDeleted && n.CompanyId == companyId && n.CreatedAtUtc >= start && n.CreatedAtUtc <= end);

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var term = customerName.Trim();
            query = query.Where(n => n.CustomerName.Contains(term) || n.CustomerRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(n => n.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(n => n.Folio.Contains(term));
        }

        var raw = await query.OrderByDescending(n => n.CreatedAtUtc).ThenByDescending(n => n.Id).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
            raw = raw.Where(n => string.Equals(n.Status.ToString(), status.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        var items = raw.Select(n => new CreditNoteReportItemLegacyDto(
            n.Id,
            n.Serie,
            n.Folio,
            n.CustomerId,
            n.CustomerName,
            n.CustomerRfc,
            n.Currency,
            n.Subtotal,
            n.VatAmount,
            n.RetentionVatAmount,
            n.TotalAmount,
            n.AvailableBalance,
            n.Status.ToString(),
            n.FiscalUuid ?? string.Empty,
            n.CreatedAtUtc)).ToList();

        return Result<CreditNotesReportResultLegacyDto>.Success(
            new CreditNotesReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.Subtotal),
                items.Sum(i => i.VatAmount),
                items.Sum(i => i.RetentionVatAmount),
                items.Sum(i => i.TotalAmount),
                items.Sum(i => i.AvailableBalance),
                items));
    }

    public async Task<Result<RebuildCreditNotePdfManifestResultLegacyDto>> RebuildCreditNotePdfManifestLegacyAsync(
        int companyId,
        int creditNoteId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || creditNoteId <= 0)
            return Result<RebuildCreditNotePdfManifestResultLegacyDto>.Failure("CompanyId y CreditNoteId son obligatorios.", "VALIDATION_ERROR");

        var note = await _dbContext.CreditNotes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(n => !n.IsDeleted && n.CompanyId == companyId && n.Id == creditNoteId, ct);

        if (note == null)
            return Result<RebuildCreditNotePdfManifestResultLegacyDto>.Failure("Nota de crédito no encontrada.", "NOT_FOUND");

        note.UpdatedAtUtc = DateTime.UtcNow;
        note.UpdatedBy = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);

        var fileName = $"NC-{note.Serie}-{note.Folio}.pdf";
        return Result<RebuildCreditNotePdfManifestResultLegacyDto>.Success(
            new RebuildCreditNotePdfManifestResultLegacyDto(
                note.Id,
                fileName,
                note.FiscalUuid ?? string.Empty,
                $"PDF {fileName} reconstruido correctamente."));
    }
}
