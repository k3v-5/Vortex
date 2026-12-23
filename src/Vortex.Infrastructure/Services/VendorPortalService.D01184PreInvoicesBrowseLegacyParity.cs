using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class VendorPortalService
{
    public async Task<Result<IReadOnlyList<VendorPortalPreInvoiceBrowseItemLegacyDto>>> QueryVendorPortalPreInvoicesBrowseLegacyAsync(
        int companyId,
        int? vendorId = null,
        string? vendorName = null,
        string? folio = null,
        string? uuid = null,
        string? serie = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<VendorPortalPreInvoiceBrowseItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.VendorPreInvoiceSubmissions
            .AsNoTracking()
            .Include(s => s.VendorPortalAccount)
            .Where(s => s.CompanyId == companyId);

        if (vendorId.HasValue && vendorId.Value > 0)
            query = query.Where(s => s.VendorId == vendorId.Value);
        if (!string.IsNullOrWhiteSpace(vendorName))
            query = query.Where(s => s.VendorPortalAccount != null && (s.VendorPortalAccount.ContactName.ToUpper().Contains(vendorName.Trim().ToUpperInvariant()) || s.VendorPortalAccount.UserName.ToUpper().Contains(vendorName.Trim().ToUpperInvariant())));
        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(s => s.Folio.ToUpper().Contains(folio.Trim().ToUpperInvariant()) || s.FolioFactura.ToUpper().Contains(folio.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(uuid))
            query = query.Where(s => s.Uuid.ToUpper().Contains(uuid.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(serie))
            query = query.Where(s => s.Serie.ToUpper().Contains(serie.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(s => s.Status.ToUpper() == status.Trim().ToUpperInvariant());
        if (startDateUtc.HasValue)
            query = query.Where(s => s.InvoiceDateUtc >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(s => s.InvoiceDateUtc < endDateUtc.Value.Date.AddDays(1));

        var rows = await query.OrderByDescending(s => s.InvoiceDateUtc).ThenByDescending(s => s.Id).ToListAsync(ct);
        return Result<IReadOnlyList<VendorPortalPreInvoiceBrowseItemLegacyDto>>.Success(rows.Select(MapBrowseItem).ToList());
    }

    public async Task<Result<VendorPortalPreInvoiceBrowseItemLegacyDto>> ReviewVendorPreInvoiceLegacyAsync(
        ReviewVendorPreInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.SubmissionId <= 0)
            return Result<VendorPortalPreInvoiceBrowseItemLegacyDto>.Failure("CompanyId y SubmissionId son obligatorios.", "VALIDATION_ERROR");

        var submission = await _context.VendorPreInvoiceSubmissions
            .Include(s => s.VendorPortalAccount)
            .FirstOrDefaultAsync(s => s.Id == request.SubmissionId && s.CompanyId == request.CompanyId, ct);
        if (submission is null)
            return Result<VendorPortalPreInvoiceBrowseItemLegacyDto>.Failure($"Prefactura #{request.SubmissionId} no encontrada.", "NOT_FOUND");

        var action = request.Action?.Trim().ToUpperInvariant() ?? string.Empty;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;

        if (action == "RECHAZAR")
        {
            if (string.IsNullOrWhiteSpace(request.Reason))
                return Result<VendorPortalPreInvoiceBrowseItemLegacyDto>.Failure("Debe indicar motivo al rechazar.", "MISSING_REJECTION_REASON");
            submission.Status = "RECHAZADA";
            submission.ValidationMessage = request.Reason.Trim();
            submission.UpdatedBy = actor;
            submission.UpdatedAtUtc = now;
        }
        else if (action == "PRE_VALIDAR")
        {
            submission.Status = "PRE_VALIDADA";
            submission.VerifiedBy = actor;
            submission.VerifiedAtUtc = now;
            submission.UpdatedBy = actor;
            submission.UpdatedAtUtc = now;
        }
        else if (action == "AUTORIZAR")
        {
            if (submission.Status != "PRE_VALIDADA")
                return Result<VendorPortalPreInvoiceBrowseItemLegacyDto>.Failure("Solo prefacturas en estatus PRE_VALIDADA pueden autorizarse.", "INVALID_STATUS_TRANSITION");
            submission.Status = "APROBADA_CXP";
            submission.AuthorizedBy = actor;
            submission.AuthorizedAtUtc = now;
            submission.UpdatedBy = actor;
            submission.UpdatedAtUtc = now;
        }
        else
        {
            return Result<VendorPortalPreInvoiceBrowseItemLegacyDto>.Failure("Acción inválida. Use PRE_VALIDAR, AUTORIZAR o RECHAZAR.", "VALIDATION_ERROR");
        }

        await _context.SaveChangesAsync(ct);
        return Result<VendorPortalPreInvoiceBrowseItemLegacyDto>.Success(MapBrowseItem(submission));
    }

    private static VendorPortalPreInvoiceBrowseItemLegacyDto MapBrowseItem(Domain.Entities.VendorPreInvoiceSubmission s) => new(
        s.Id, s.CompanyId, s.VendorId, s.VendorPortalAccount?.ContactName ?? s.VendorPortalAccount?.UserName ?? string.Empty,
        s.Folio, s.Uuid, s.Serie, s.FolioFactura, s.InvoiceDateUtc,
        s.Subtotal, s.TaxAmount, s.RetainedTaxAmount, s.Total, s.Currency,
        s.Status, s.VerifiedBy, s.AuthorizedBy);
}
