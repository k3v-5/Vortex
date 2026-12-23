using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<List<VendorInvoiceReceiptVoucherLegacyDto>>> ListVendorInvoiceReceiptVouchersLegacyAsync(
        int companyId,
        string? beneficiaryName = null,
        string? receiptFolio = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<VendorInvoiceReceiptVoucherLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.VendorInvoiceReceiptVoucherRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(beneficiaryName))
            query = query.Where(x => x.BeneficiaryName.Contains(beneficiaryName.Trim()));

        if (!string.IsNullOrWhiteSpace(receiptFolio))
            query = query.Where(x => x.ReceiptFolio.Contains(receiptFolio.Trim()));

        if (startDateUtc.HasValue)
            query = query.Where(x => x.IssueDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.IssueDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.IssueDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<VendorInvoiceReceiptVoucherLegacyDto>>.Success(rows.Select(MapVendorReceiptVoucherDto).ToList());
    }

    public async Task<Result<VendorInvoiceReceiptVoucherLegacyDto>> UpsertVendorInvoiceReceiptVoucherLegacyAsync(
        UpsertVendorInvoiceReceiptVoucherLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertVendorInvoiceReceiptVoucherLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VendorInvoiceReceiptVoucherLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.ReceiptFolio.Trim().ToUpperInvariant();
        var template = string.IsNullOrWhiteSpace(request.PdfTemplateCode) ? "DEFAULT" : request.PdfTemplateCode.Trim().ToUpperInvariant();
        var total = request.Subtotal + request.IvaAmount - request.RetentionAmount;
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.VendorInvoiceReceiptVoucherRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ReceiptFolio == folio, ct);

        if (entity == null)
        {
            entity = new VendorInvoiceReceiptVoucherRecord
            {
                CompanyId = request.CompanyId,
                ReceiptFolio = folio,
                BeneficiaryName = request.BeneficiaryName.Trim(),
                TerminalCode = request.TerminalCode?.Trim() ?? string.Empty,
                IssueDateUtc = request.IssueDateUtc,
                DueDateUtc = request.DueDateUtc,
                PdfTemplateCode = template,
                InvoiceCount = request.InvoiceCount,
                Subtotal = request.Subtotal,
                IvaAmount = request.IvaAmount,
                RetentionAmount = request.RetentionAmount,
                TotalAmount = total,
                Status = "EMITIDO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.VendorInvoiceReceiptVoucherRecords.Add(entity);
        }
        else
        {
            entity.BeneficiaryName = request.BeneficiaryName.Trim();
            entity.TerminalCode = request.TerminalCode?.Trim() ?? string.Empty;
            entity.IssueDateUtc = request.IssueDateUtc;
            entity.DueDateUtc = request.DueDateUtc;
            entity.PdfTemplateCode = template;
            entity.InvoiceCount = request.InvoiceCount;
            entity.Subtotal = request.Subtotal;
            entity.IvaAmount = request.IvaAmount;
            entity.RetentionAmount = request.RetentionAmount;
            entity.TotalAmount = total;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<VendorInvoiceReceiptVoucherLegacyDto>.Success(MapVendorReceiptVoucherDto(entity));
    }

    private static VendorInvoiceReceiptVoucherLegacyDto MapVendorReceiptVoucherDto(VendorInvoiceReceiptVoucherRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.ReceiptFolio,
            x.BeneficiaryName,
            x.TerminalCode,
            x.IssueDateUtc,
            x.DueDateUtc,
            x.PdfTemplateCode,
            x.InvoiceCount,
            x.Subtotal,
            x.IvaAmount,
            x.RetentionAmount,
            x.TotalAmount,
            x.Status,
            $"ContraRecibo{x.ReceiptFolio}.pdf",
            x.EmailSentUtc);
}
