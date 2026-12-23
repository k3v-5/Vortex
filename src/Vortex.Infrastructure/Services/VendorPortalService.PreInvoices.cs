using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class VendorPortalService
{
    public async Task<Result<VendorPreInvoiceSubmissionDto>> SubmitPreInvoiceAsync(SubmitPreInvoiceRequest request, CancellationToken ct = default)
    {
        var validation = await _preInvoiceValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<VendorPreInvoiceSubmissionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var uuidExists = await _context.VendorPreInvoiceSubmissions
            .AnyAsync(s => s.CompanyId == request.CompanyId && s.Uuid.ToLower() == request.Uuid.ToLower(), ct);

        if (uuidExists)
        {
            return Result<VendorPreInvoiceSubmissionDto>.Failure($"El Folio Fiscal (UUID) '{request.Uuid}' ya fue registrado previamente en otra factura.");
        }

        var docs = await _context.VendorComplianceDocuments
            .Where(d => d.CompanyId == request.CompanyId && d.VendorId == request.VendorId)
            .ToListAsync(ct);

        var policy = _policyProvider.GetPolicy<IVendorPortalPolicy>(request.CompanyId);

        bool hasValid32D = docs.Any(d => d.DocumentType == "OPINION_32D" && d.VerificationStatus == "VALIDO");
        bool hasCtpat = docs.Any(d => d.DocumentType == "CERTIFICADO_VTXSEC" && d.VerificationStatus == "VALIDO");
        bool hasSignedPod = !string.IsNullOrWhiteSpace(request.PodEvidenceUrl);

        decimal expectedTotal = request.Total;
        if (request.PurchaseOrderId.HasValue && request.PurchaseOrderId.Value > 0)
        {
            var po = await _context.PurchaseOrders
                .Include(p => p.Totals)
                .FirstOrDefaultAsync(p => p.Id == request.PurchaseOrderId.Value, ct);

            if (po?.Totals != null)
            {
                expectedTotal = po.Totals.Total;
            }
        }

        var matchResult = policy.EvaluatePreInvoiceMatch(request.Total, expectedTotal, hasValid32D, hasCtpat, hasSignedPod);

        var count = await _context.VendorPreInvoiceSubmissions.CountAsync(s => s.CompanyId == request.CompanyId, ct);
        var folio = $"PREINV-{DateTime.UtcNow:yyyyMMdd}-{count + 1:D4}";

        var submission = new VendorPreInvoiceSubmission
        {
            CompanyId = request.CompanyId,
            VendorId = request.VendorId,
            VendorPortalAccountId = request.VendorPortalAccountId,
            Folio = folio,
            PurchaseOrderId = request.PurchaseOrderId,
            AssignmentOrderId = request.AssignmentOrderId,
            Uuid = request.Uuid.Trim(),
            Serie = request.Serie.Trim(),
            FolioFactura = request.FolioFactura.Trim(),
            InvoiceDateUtc = request.InvoiceDateUtc,
            Subtotal = request.Subtotal,
            TaxAmount = request.TaxAmount,
            RetainedTaxAmount = request.RetainedTaxAmount,
            Total = request.Total,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            XmlContent = request.XmlContent,
            PdfUrl = request.PdfUrl.Trim(),
            PodEvidenceUrl = request.PodEvidenceUrl?.Trim(),
            Status = matchResult.IsApproved ? "PRE_VALIDADA" : "RECHAZADA",
            ValidationMessage = matchResult.Message,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PORTAL_VENDOR"
        };

        if (matchResult.IsApproved)
        {
            submission.VerifiedBy = "SISTEMA_AUTO_SAT";
            submission.VerifiedAtUtc = DateTime.UtcNow;
        }

        _context.VendorPreInvoiceSubmissions.Add(submission);
        await _context.SaveChangesAsync(ct);

        return Result<VendorPreInvoiceSubmissionDto>.Success(MapPreInvoice(submission));
    }

    public async Task<Result<VendorPreInvoiceSubmissionDto>> AuthorizePreInvoiceAsync(int submissionId, string authorizedBy, CancellationToken ct = default)
    {
        var submission = await _context.VendorPreInvoiceSubmissions
            .Include(s => s.Observations)
            .FirstOrDefaultAsync(s => s.Id == submissionId, ct);

        if (submission == null)
        {
            return Result<VendorPreInvoiceSubmissionDto>.Failure($"Pre-factura con ID {submissionId} no encontrada.");
        }

        if (submission.Status != "PRE_VALIDADA")
        {
            return Result<VendorPreInvoiceSubmissionDto>.Failure($"La pre-factura está en estatus '{submission.Status}'. Solo se pueden autorizar pre-facturas en estatus 'PRE_VALIDADA'.");
        }

        submission.Status = "APROBADA_CXP";
        submission.AuthorizedBy = authorizedBy.Trim();
        submission.AuthorizedAtUtc = DateTime.UtcNow;
        submission.UpdatedAtUtc = DateTime.UtcNow;
        submission.UpdatedBy = authorizedBy.Trim();

        await _context.SaveChangesAsync(ct);

        return Result<VendorPreInvoiceSubmissionDto>.Success(MapPreInvoice(submission));
    }

    public async Task<Result<VendorSubmissionObservationDto>> CreateObservationAsync(AddSubmissionObservationRequest request, CancellationToken ct = default)
    {
        var validation = await _observationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<VendorSubmissionObservationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var submission = await _context.VendorPreInvoiceSubmissions.FindAsync(new object[] { request.SubmissionId }, ct);
        if (submission == null)
        {
            return Result<VendorSubmissionObservationDto>.Failure($"Pre-factura con ID {request.SubmissionId} no encontrada.");
        }

        var obs = new VendorSubmissionObservation
        {
            CompanyId = submission.CompanyId,
            SubmissionId = request.SubmissionId,
            Subject = request.Subject.Trim(),
            Comment = request.Comment.Trim(),
            IsInternalOnly = request.IsInternalOnly,
            CreatedByRole = request.CreatedByRole.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.CreatedByRole
        };

        _context.VendorSubmissionObservations.Add(obs);
        await _context.SaveChangesAsync(ct);

        return Result<VendorSubmissionObservationDto>.Success(new VendorSubmissionObservationDto(
            obs.Id,
            obs.SubmissionId,
            obs.Subject,
            obs.Comment,
            obs.IsInternalOnly,
            obs.CreatedByRole,
            obs.CreatedAtUtc,
            obs.CreatedBy
        ));
    }

    public async Task<Result<IReadOnlyList<VendorPreInvoiceSubmissionDto>>> GetPreInvoicesAsync(int companyId, int? vendorId = null, CancellationToken ct = default)
    {
        var query = _context.VendorPreInvoiceSubmissions.Include(s => s.Observations).Where(s => s.CompanyId == companyId);
        if (vendorId.HasValue && vendorId.Value > 0)
        {
            query = query.Where(s => s.VendorId == vendorId.Value);
        }

        var list = await query.OrderByDescending(s => s.CreatedAtUtc).ToListAsync(ct);
        return Result<IReadOnlyList<VendorPreInvoiceSubmissionDto>>.Success(list.Select(MapPreInvoice).ToList());
    }

    private static VendorPreInvoiceSubmissionDto MapPreInvoice(VendorPreInvoiceSubmission s) =>
        new(s.Id, s.CompanyId, s.VendorId, s.Folio, s.PurchaseOrderId, s.AssignmentOrderId, s.Uuid, s.Serie, s.FolioFactura, s.InvoiceDateUtc, s.Subtotal, s.TaxAmount, s.RetainedTaxAmount, s.Total, s.Currency, s.PdfUrl, s.PodEvidenceUrl, s.Status, s.ValidationMessage, s.VerifiedBy, s.VerifiedAtUtc, s.AuthorizedBy, s.AuthorizedAtUtc,
            s.Observations?.Select(o => new VendorSubmissionObservationDto(o.Id, o.SubmissionId, o.Subject, o.Comment, o.IsInternalOnly, o.CreatedByRole, o.CreatedAtUtc, o.CreatedBy)).ToList() ?? new List<VendorSubmissionObservationDto>());
}
