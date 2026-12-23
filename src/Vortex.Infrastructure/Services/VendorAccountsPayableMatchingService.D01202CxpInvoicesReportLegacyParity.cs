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

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<CxpInvoicesReportResultLegacyDto>> QueryCxpInvoicesReportLegacyAsync(
        int companyId,
        string? status = null,
        int? invoiceId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? serie = null,
        string? folio = null,
        string? fiscalUuid = null,
        int? beneficiaryId = null,
        string? vendorName = null,
        string? conceptName = null,
        string? referenceNote = null,
        DateTime? dueStartDateUtc = null,
        DateTime? dueEndDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CxpInvoicesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteFacturasCXP2.aspx.cs L38-40): 1st day of month 60d ago .. Today
        var nowUtc = DateTime.UtcNow;
        var defaultBase = nowUtc.AddDays(-60);
        var defaultStart = new DateTime(defaultBase.Year, defaultBase.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var start = DateTime.SpecifyKind((startDateUtc ?? defaultStart).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.ReceptionDate >= start
                && x.ReceptionDate <= end);

        if (invoiceId is > 0)
            query = query.Where(x => x.Id == invoiceId.Value);

        if (beneficiaryId is > 0)
            query = query.Where(x => x.BeneficiaryId == beneficiaryId.Value);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(x => x.InvoiceSeries.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(x => x.InvoiceFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(fiscalUuid))
        {
            var term = fiscalUuid.Trim();
            query = query.Where(x => x.UuidFiscal != null && x.UuidFiscal.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(vendorName))
        {
            var term = vendorName.Trim();
            query = query.Where(x => x.VendorName.Contains(term) || x.VendorRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(conceptName))
        {
            var term = conceptName.Trim();
            query = query.Where(x => x.ExpenseConceptName != null && x.ExpenseConceptName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(referenceNote))
        {
            var term = referenceNote.Trim();
            query = query.Where(x => x.Notes != null && x.Notes.Contains(term));
        }

        if (dueStartDateUtc.HasValue)
        {
            var ds = DateTime.SpecifyKind(dueStartDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.DueDate >= ds);
        }

        if (dueEndDateUtc.HasValue)
        {
            var de = DateTime.SpecifyKind(
                dueEndDateUtc.Value.TimeOfDay == TimeSpan.Zero ? dueEndDateUtc.Value.Date.AddDays(1).AddTicks(-1) : dueEndDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(x => x.DueDate <= de);
        }

        var rows = await query
            .OrderByDescending(x => x.ReceptionDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var items = rows.Select(MapToCxpReportDto).ToList();

        return Result<CxpInvoicesReportResultLegacyDto>.Success(
            new CxpInvoicesReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.TotalAmount),
                items.Sum(i => i.PaidAmount),
                items.Sum(i => i.CurrentBalance),
                items));
    }

    public async Task<Result<CxpInvoiceReportItemLegacyDto>> DecideVendorSubmittedCxpInvoiceLegacyAsync(
        DecideVendorSubmittedCxpInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new DecideVendorSubmittedCxpInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CxpInvoiceReportItemLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        // Legacy validation (brwReporteFacturasCXP2.aspx.cs L490-494): Tentative date required on approval
        if (request.IsApproved && !request.TentativePaymentDateUtc.HasValue)
        {
            return Result<CxpInvoiceReportItemLegacyDto>.Failure(
                "¡Es necesario seleccionar una Fecha tentativa de Pago!",
                "TENTATIVE_DATE_REQUIRED");
        }

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.InvoiceId, ct);
        if (invoice == null)
            return Result<CxpInvoiceReportItemLegacyDto>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        if (request.IsApproved)
        {
            invoice.Status = "APPROVED";
            invoice.DueDate = DateTime.SpecifyKind(request.TentativePaymentDateUtc!.Value, DateTimeKind.Utc);
            invoice.ApprovalDate = nowUtc;
            invoice.AuthorizedBy = actor;
        }
        else
        {
            invoice.Status = "REJECTED";
        }

        invoice.ApprovalNotes = string.IsNullOrWhiteSpace(request.Comment) ? string.Empty : request.Comment.Trim();
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<CxpInvoiceReportItemLegacyDto>.Success(MapToCxpReportDto(invoice));
    }

    public async Task<Result<CxpInvoiceReportItemLegacyDto>> ScheduleCxpInvoicePaymentLegacyAsync(
        ScheduleCxpPaymentWithAdvanceLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new ScheduleCxpPaymentWithAdvanceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CxpInvoiceReportItemLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.InvoiceId, ct);
        if (invoice == null)
            return Result<CxpInvoiceReportItemLegacyDto>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

        if (request.PaymentAmount > invoice.CurrentBalance)
        {
            return Result<CxpInvoiceReportItemLegacyDto>.Failure(
                "El importe a programar supera el saldo pendiente de la factura.",
                "EXCEEDS_BALANCE");
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        _dbContext.VendorPayablePaymentApplications.Add(new VendorPayablePaymentApplication
        {
            CompanyId = request.CompanyId,
            VendorPayableInvoiceId = invoice.Id,
            PaymentReference = string.IsNullOrWhiteSpace(request.PaymentReference) ? $"PROG-{invoice.Id}-{nowUtc:yyyyMMdd}" : request.PaymentReference.Trim(),
            PaymentDate = nowUtc,
            AppliedAmount = request.PaymentAmount,
            ExchangeRate = invoice.ExchangeRate,
            AppliedAmountMxn = decimal.Round(request.PaymentAmount * invoice.ExchangeRate, 2, MidpointRounding.AwayFromZero),
            PaymentType = request.AdvanceDepositId is > 0 ? "ADVANCE_OFFSET" : "SCHEDULED_TRANSFER",
            BankLayoutId = request.AdvanceDepositId,
            Status = "APPLIED",
            AppliedBy = actor,
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        });

        invoice.PaidAmount += request.PaymentAmount;
        invoice.CurrentBalance = Math.Max(0m, invoice.CurrentBalance - request.PaymentAmount);
        invoice.PaymentDate = nowUtc;
        invoice.Status = invoice.CurrentBalance == 0m ? "PAID" : "PARTIALLY_PAID";
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CxpInvoiceReportItemLegacyDto>.Success(MapToCxpReportDto(invoice));
    }

    public async Task<Result<GenerateCxpContraReceiptResultLegacyDto>> GenerateCxpBatchContraReceiptLegacyAsync(
        GenerateCxpContraReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new GenerateCxpContraReceiptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<GenerateCxpContraReceiptResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var ids = request.InvoiceIds.Where(id => id > 0).Distinct().ToList();
        var invoices = await _dbContext.VendorPayableInvoices
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && ids.Contains(x.Id))
            .ToListAsync(ct);

        if (invoices.Count == 0)
            return Result<GenerateCxpContraReceiptResultLegacyDto>.Failure("No se encontraron facturas CXP válidas.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var first = invoices[0];

        var cr = new VendorContraReceipt
        {
            CompanyId = request.CompanyId,
            ContraReceiptFolio = $"CRCXP-{nowUtc:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            VendorId = first.BeneficiaryId,
            VendorRfc = first.VendorRfc,
            VendorBusinessName = first.VendorName,
            ReceptionDateUtc = nowUtc,
            ScheduledPaymentDateUtc = invoices.Max(i => i.DueDate),
            Status = ContraReceiptStatus.PendingReview,
            Currency = first.Currency,
            ExchangeRate = first.ExchangeRate,
            SubtotalAmount = invoices.Sum(i => i.Subtotal),
            VatTransferred16Amount = invoices.Sum(i => i.TaxIva),
            VatRetainedAmount = invoices.Sum(i => i.TaxRetIva),
            IsrRetainedAmount = invoices.Sum(i => i.TaxRetIsr),
            TotalAmount = invoices.Sum(i => i.TotalAmount),
            TotalPaidAmount = invoices.Sum(i => i.PaidAmount),
            BalanceRemainingAmount = invoices.Sum(i => i.CurrentBalance),
            ReceivedByEmployeeName = actor,
            CreatedAtUtc = nowUtc,
            CreatedBy = actor,
            Invoices = invoices.Select(inv => new VendorContraReceiptInvoiceItem
            {
                VendorPayableInvoiceId = inv.Id,
                InvoiceSeries = inv.InvoiceSeries,
                InvoiceFolio = inv.InvoiceFolio,
                SatUuid = inv.UuidFiscal ?? string.Empty,
                InvoiceDateUtc = inv.IssueDate,
                DueDateUtc = inv.DueDate,
                Subtotal = inv.Subtotal,
                VatAmount = inv.TaxIva,
                VatRetainedAmount = inv.TaxRetIva,
                IsrRetainedAmount = inv.TaxRetIsr,
                TotalAmount = inv.TotalAmount,
                AmountPaid = inv.PaidAmount,
                PendingBalance = inv.CurrentBalance,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            }).ToList()
        };

        _dbContext.VendorContraReceipts.Add(cr);
        await _dbContext.SaveChangesAsync(ct);

        return Result<GenerateCxpContraReceiptResultLegacyDto>.Success(
            new GenerateCxpContraReceiptResultLegacyDto(
                cr.Id,
                cr.ContraReceiptFolio,
                invoices.Count,
                cr.TotalAmount,
                $"Contra-recibo CXP {cr.ContraReceiptFolio} generado."));
    }

    public async Task<Result<CxpInvoiceCommentsResultLegacyDto>> AddCxpInvoiceCommentLegacyAsync(
        AddCxpInvoiceCommentLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new AddCxpInvoiceCommentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CxpInvoiceCommentsResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.InvoiceId, ct);
        if (invoice == null)
            return Result<CxpInvoiceCommentsResultLegacyDto>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var line = $"[{nowUtc:yyyy-MM-dd HH:mm}] {actor}: {request.Comment.Trim()}";
        invoice.Notes = string.IsNullOrWhiteSpace(invoice.Notes) ? line : $"{invoice.Notes}\n{line}";
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<CxpInvoiceCommentsResultLegacyDto>.Success(
            new CxpInvoiceCommentsResultLegacyDto(invoice.Id, ParseComments(invoice.Notes)));
    }

    public async Task<Result<CxpInvoiceCommentsResultLegacyDto>> ListCxpInvoiceCommentsLegacyAsync(
        int companyId,
        int invoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || invoiceId <= 0)
            return Result<CxpInvoiceCommentsResultLegacyDto>.Failure("CompanyId y InvoiceId son obligatorios.", "VALIDATION_ERROR");

        var invoice = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == invoiceId, ct);
        if (invoice == null)
            return Result<CxpInvoiceCommentsResultLegacyDto>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

        return Result<CxpInvoiceCommentsResultLegacyDto>.Success(
            new CxpInvoiceCommentsResultLegacyDto(invoice.Id, ParseComments(invoice.Notes)));
    }

    private static IReadOnlyList<string> ParseComments(string? notes) =>
        string.IsNullOrWhiteSpace(notes)
            ? Array.Empty<string>()
            : notes.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static CxpInvoiceReportItemLegacyDto MapToCxpReportDto(VendorPayableInvoice x) => new(
        x.Id,
        x.BeneficiaryId,
        x.VendorRfc,
        x.VendorName,
        x.InvoiceSeries,
        x.InvoiceFolio,
        x.UuidFiscal ?? string.Empty,
        x.IssueDate,
        x.DueDate,
        x.ReceptionDate,
        x.ApprovalDate,
        x.PaymentDate,
        x.Currency,
        x.Subtotal,
        x.TaxIva,
        x.TaxRetIva,
        x.TotalAmount,
        x.PaidAmount,
        x.CurrentBalance,
        x.Status,
        x.ExpenseConceptName ?? string.Empty,
        x.HasXml,
        x.HasPdf,
        x.Notes ?? string.Empty,
        x.ApprovalNotes ?? string.Empty);
}
