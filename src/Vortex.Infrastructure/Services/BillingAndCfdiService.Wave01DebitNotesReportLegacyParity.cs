using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService
{
    public async Task<Result<DebitNotesReportResultLegacyDto>> QueryDebitNotesReportLegacyAsync(
        int companyId,
        long? documentId = null,
        string? customerNameOrRfc = null,
        string? serie = null,
        string? folio = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        bool includeMxn = true,
        bool includeUsd = true,
        string? statusFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DebitNotesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.CfdiBillingDocuments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted
                     && d.CompanyId == companyId
                     && d.FechaEmision >= start
                     && d.FechaEmision <= end
                     && (d.TipoComprobante == "ND" || d.Serie.Contains("NCAR") || d.Serie == "ND"));

        if (documentId is > 0)
            query = query.Where(d => d.Id == documentId.Value);

        if (!string.IsNullOrWhiteSpace(customerNameOrRfc))
        {
            var term = customerNameOrRfc.Trim();
            query = query.Where(d => d.RazonSocialReceptor.Contains(term) || d.RfcReceptor.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(d => d.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(d => d.Folio.Contains(term));
        }

        if (includeMxn && !includeUsd)
            query = query.Where(d => d.Moneda == "MXN");
        else if (!includeMxn && includeUsd)
            query = query.Where(d => d.Moneda == "USD");

        if (!string.IsNullOrWhiteSpace(statusFilter) && !string.Equals(statusFilter, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = statusFilter.Trim().ToUpperInvariant();
            query = query.Where(d => d.EstadoTimbrado.ToUpper() == st);
        }

        var items = await query
            .OrderByDescending(d => d.FechaEmision)
            .ThenByDescending(d => d.Id)
            .Select(d => new DebitNoteReportItemLegacyDto(
                d.Id,
                d.Serie,
                d.Folio,
                d.TipoComprobante,
                d.UuidSat ?? string.Empty,
                d.RfcReceptor,
                d.RazonSocialReceptor,
                d.Moneda,
                d.Subtotal,
                d.Total,
                d.EstadoTimbrado,
                d.FechaEmision))
            .ToListAsync(ct);

        return Result<DebitNotesReportResultLegacyDto>.Success(
            new DebitNotesReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.Subtotal),
                items.Sum(i => i.Total),
                items));
    }

    public async Task<Result<DebitNotePolicyRecoveryResultLegacyDto>> RecoverCancelledDebitNotePolicyLegacyAsync(
        RecoverCancelledDebitNotePolicyLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new RecoverCancelledDebitNotePolicyLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<DebitNotePolicyRecoveryResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var doc = await _dbContext.CfdiBillingDocuments
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == request.CompanyId && d.Id == request.DocumentId, ct);

        if (doc == null)
            return Result<DebitNotePolicyRecoveryResultLegacyDto>.Failure("Nota de cargo no encontrada.", "NOT_FOUND");

        var period = await _dbContext.GeneralLedgerPeriods
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted
                                   && p.CompanyId == request.CompanyId
                                   && p.FiscalYear == doc.FechaEmision.Year
                                   && p.FiscalMonth == doc.FechaEmision.Month, ct);

        // Legacy validation (brwReporteNotasCargo.aspx.cs): block when accounting period is Closed
        if (period != null && period.Status == GeneralLedgerPeriodStatus.Closed)
            return Result<DebitNotePolicyRecoveryResultLegacyDto>.Failure(
                "El registro no fue Reactivado! verifique los periodos contables ",
                "ACCOUNTING_PERIOD_CLOSED");

        doc.EstadoTimbrado = "TimbradoSAT";
        doc.UpdatedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<DebitNotePolicyRecoveryResultLegacyDto>.Success(
            new DebitNotePolicyRecoveryResultLegacyDto(doc.Id, doc.EstadoTimbrado, "Póliza de nota de cargo reactivada."));
    }
}
