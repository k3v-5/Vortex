using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<CustomerEvidenceReportResultLegacyDto>> QueryCustomerEvidencesReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? tripFolio = null,
        string? tractorNumber = null,
        string? driverName = null,
        string? dossierFolio = null,
        bool? isReleasedForBilling = null,
        string? attachmentTypeCode = null,
        string? attachmentTypeName = null,
        string? clientName = null,
        string? notesOrOrderRef = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CustomerEvidenceReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default range (brwReporteEvidenciasCliente.aspx.cs L27-28): 1st day of month .. Today+1
        var nowUtc = DateTime.UtcNow;
        var defaultStart = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var defaultEnd = nowUtc.Date.AddDays(1);
        var start = DateTime.SpecifyKind((startDateUtc ?? defaultStart).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? defaultEnd;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _context.TripAttachmentDossierLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.CreatedAtUtc >= start
                && x.CreatedAtUtc <= end);

        if (!string.IsNullOrWhiteSpace(tripFolio))
        {
            var term = tripFolio.Trim();
            query = query.Where(x => x.TripFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(tractorNumber))
        {
            var term = tractorNumber.Trim();
            query = query.Where(x => x.TractorNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(driverName))
        {
            var term = driverName.Trim();
            query = query.Where(x => x.DriverName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(dossierFolio))
        {
            var term = dossierFolio.Trim();
            query = query.Where(x => x.DossierFolio.Contains(term));
        }

        if (isReleasedForBilling.HasValue)
            query = query.Where(x => x.IsReleasedForBilling == isReleasedForBilling.Value);

        if (!string.IsNullOrWhiteSpace(attachmentTypeCode))
        {
            var term = attachmentTypeCode.Trim();
            query = query.Where(x => x.AttachmentTypeCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(attachmentTypeName))
        {
            var term = attachmentTypeName.Trim();
            query = query.Where(x => x.AttachmentTypeName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var term = clientName.Trim();
            query = query.Where(x => x.ClientName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(notesOrOrderRef))
        {
            var term = notesOrOrderRef.Trim();
            query = query.Where(x => x.DocumentNotes != null && x.DocumentNotes.Contains(term));
        }

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new CustomerEvidenceReportItemLegacyDto(
                x.Id,
                x.DossierFolio,
                x.TripFolio,
                x.ClientName,
                x.DriverName,
                x.TractorNumber,
                x.AttachmentTypeCode,
                x.AttachmentTypeName,
                x.UploadedDocumentsCount,
                x.ValidatedDocumentsCount,
                x.IsReleasedForBilling,
                x.Status,
                x.CreatedAtUtc,
                x.DocumentNotes ?? string.Empty))
            .ToListAsync(ct);

        return Result<CustomerEvidenceReportResultLegacyDto>.Success(
            new CustomerEvidenceReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Count(i => i.IsReleasedForBilling),
                items.Sum(i => i.UploadedDocumentsCount),
                items));
    }
}
