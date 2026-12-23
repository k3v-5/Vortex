using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.AdvancedBilling.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedBillingService
{
    public async Task<Result<BillingCancellationRecordDto>> CancelInvoiceSatAsync(
        CancelInvoiceSatRequest request,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _context.BillingInvoiceMasters
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<BillingCancellationRecordDto>.Failure($"Factura {request.InvoiceId} no encontrada.");
        }

        if (invoice.Status == "CANCELADA")
        {
            return Result<BillingCancellationRecordDto>.Failure("La factura ya se encuentra cancelada.");
        }

        var policy = _policyProvider.GetPolicy<IAdvancedBillingPolicy>(CurrentCompanyId);
        var motiveCheck = policy.ValidateCancellationMotive(request.CancellationMotive, request.ReplacementUuid);
        if (!motiveCheck.IsValid)
        {
            return Result<BillingCancellationRecordDto>.Failure(motiveCheck.Reason);
        }

        var cancellation = new BillingCancellationRecord
        {
            CompanyId = CurrentCompanyId,
            InvoiceMasterId = invoice.Id,
            FiscalUuid = string.IsNullOrWhiteSpace(invoice.FiscalUuid) ? $"UUID-PRE-{invoice.Id}" : invoice.FiscalUuid,
            CancellationMotive = request.CancellationMotive,
            ReplacementUuid = request.ReplacementUuid,
            SatAcknowledgmentXml = $"<AcuseCancelacion UUID='{invoice.FiscalUuid}' Fecha='{DateTime.UtcNow:s}' Motivo='{request.CancellationMotive}' Estatus='Cancelado' />",
            CancellationStatus = "APROBADA_SAT",
            RequestedBy = request.RequestedBy,
            CancellationRequestedAtUtc = DateTime.UtcNow,
            CancellationConfirmedAtUtc = DateTime.UtcNow,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.RequestedBy
        };

        invoice.Status = "CANCELADA";
        invoice.PendingBalance = 0.0m;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = request.RequestedBy;

        _context.BillingCancellationRecords.Add(cancellation);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<BillingCancellationRecordDto>.Success(new BillingCancellationRecordDto(
            cancellation.Id,
            cancellation.CompanyId,
            cancellation.InvoiceMasterId,
            cancellation.FiscalUuid,
            cancellation.CancellationMotive,
            cancellation.ReplacementUuid,
            cancellation.SatAcknowledgmentXml,
            cancellation.CancellationStatus,
            cancellation.RequestedBy,
            cancellation.CancellationRequestedAtUtc,
            cancellation.CancellationConfirmedAtUtc,
            cancellation.Notes
        ));
    }

    public async Task<List<BillingCancellationRecordDto>> GetCancellationRecordsAsync(
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.BillingCancellationRecords.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.FiscalUuid.ToLower().Contains(term) ||
                c.RequestedBy.ToLower().Contains(term) ||
                (c.ReplacementUuid != null && c.ReplacementUuid.ToLower().Contains(term)));
        }

        var list = await query.OrderByDescending(c => c.CancellationRequestedAtUtc).ToListAsync(cancellationToken);

        return list.Select(c => new BillingCancellationRecordDto(
            c.Id,
            c.CompanyId,
            c.InvoiceMasterId,
            c.FiscalUuid,
            c.CancellationMotive,
            c.ReplacementUuid,
            c.SatAcknowledgmentXml,
            c.CancellationStatus,
            c.RequestedBy,
            c.CancellationRequestedAtUtc,
            c.CancellationConfirmedAtUtc,
            c.Notes
        )).ToList();
    }

    public async Task<List<BillingVaultDocumentDto>> GetVaultDocumentsAsync(
        string? docType = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.BillingVaultDocuments.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(docType))
        {
            query = query.Where(v => v.DocumentType == docType);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v =>
                v.FiscalUuid.ToLower().Contains(term) ||
                v.IssuerRfc.ToLower().Contains(term) ||
                v.ReceiverRfc.ToLower().Contains(term) ||
                v.FileName.ToLower().Contains(term));
        }

        var list = await query.OrderByDescending(v => v.IssueDateUtc).ToListAsync(cancellationToken);

        return list.Select(v => new BillingVaultDocumentDto(
            v.Id,
            v.CompanyId,
            v.DocumentType,
            v.FiscalUuid,
            v.IssuerRfc,
            v.ReceiverRfc,
            v.TotalAmount,
            v.FileName,
            v.StoragePath,
            v.HashSha256,
            v.IsValidXmlStructure,
            v.IssueDateUtc,
            v.CreatedAtUtc
        )).ToList();
    }

    public async Task<Result<BillingVaultDocumentDto>> UploadVaultDocumentAsync(
        UploadVaultDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        var exists = await _context.BillingVaultDocuments
            .AnyAsync(v => v.FiscalUuid == request.FiscalUuid, cancellationToken);

        if (exists)
        {
            return Result<BillingVaultDocumentDto>.Failure($"El documento fiscal con UUID {request.FiscalUuid} ya existe en la bóveda.");
        }

        var doc = new BillingVaultDocument
        {
            CompanyId = CurrentCompanyId,
            DocumentType = request.DocumentType.Trim().ToUpperInvariant(),
            FiscalUuid = request.FiscalUuid.Trim().ToUpperInvariant(),
            IssuerRfc = request.IssuerRfc.Trim().ToUpperInvariant(),
            ReceiverRfc = request.ReceiverRfc.Trim().ToUpperInvariant(),
            TotalAmount = request.TotalAmount,
            FileName = request.FileName.Trim(),
            StoragePath = request.StoragePath.Trim(),
            HashSha256 = request.HashSha256.Trim(),
            IsValidXmlStructure = true,
            IssueDateUtc = request.IssueDateUtc,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _context.BillingVaultDocuments.Add(doc);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<BillingVaultDocumentDto>.Success(new BillingVaultDocumentDto(
            doc.Id,
            doc.CompanyId,
            doc.DocumentType,
            doc.FiscalUuid,
            doc.IssuerRfc,
            doc.ReceiverRfc,
            doc.TotalAmount,
            doc.FileName,
            doc.StoragePath,
            doc.HashSha256,
            doc.IsValidXmlStructure,
            doc.IssueDateUtc,
            doc.CreatedAtUtc
        ));
    }
}
