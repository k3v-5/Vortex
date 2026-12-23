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

public partial class FreightBillingService
{
    public async Task<Result<CanceledInvoicesReportResultLegacyDto>> QueryCanceledInvoicesReportLegacyAsync(
        int companyId,
        int? invoiceId = null,
        string? customerName = null,
        string? folio = null,
        string? serie = null,
        string? modifiedByUser = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? cancellationMessage = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CanceledInvoicesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.FreightInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && (x.Status == FreightInvoiceStatus.Cancelled || x.Status == FreightInvoiceStatus.CancellationRequested));

        if (invoiceId is > 0)
            query = query.Where(x => x.Id == invoiceId.Value);

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var term = customerName.Trim();
            query = query.Where(x => x.CustomerName.Contains(term) || x.CustomerRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(x => x.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(x => x.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(modifiedByUser))
        {
            var term = modifiedByUser.Trim();
            query = query.Where(x => (x.CancelledByUser != null && x.CancelledByUser.Contains(term)) || x.CreatedBy.Contains(term));
        }

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => (x.CancelledAtUtc ?? x.CreatedAtUtc) >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(x => (x.CancelledAtUtc ?? x.CreatedAtUtc) <= end);
        }

        var rows = await query
            .OrderByDescending(x => x.CancelledAtUtc ?? x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var invoiceIds = rows.Select(r => r.Id).ToList();
        var paidByInvoice = invoiceIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await (
                from p in _context.CustomerPaymentApplicationItemRecords.AsNoTracking()
                join a in _context.CustomerPaymentApplicationRecords.AsNoTracking() on p.AplicacionId equals a.Id
                where !a.IsDeleted && a.CompanyId == companyId && invoiceIds.Contains(p.FacturaId)
                group p by p.FacturaId into g
                select new { InvoiceId = g.Key, Paid = g.Sum(x => x.ImpPagado) }
            ).ToDictionaryAsync(x => x.InvoiceId, x => x.Paid, ct);

        var items = rows.Select(x =>
        {
            paidByInvoice.TryGetValue(x.Id, out var paid);
            var reasonText = x.CancellationReasonCode?.ToString() ?? x.Status.ToString();
            return new CanceledInvoiceReportItemLegacyDto(
                x.Id,
                x.Serie,
                x.Folio,
                x.CustomerId,
                x.CustomerName,
                x.CreatedAtUtc,
                x.TimbradoAtUtc,
                x.CancelledAtUtc,
                x.CancelledByUser ?? x.UpdatedBy ?? x.CreatedBy,
                x.Subtotal,
                x.VatAmount,
                x.RetentionVatAmount,
                x.TotalAmount,
                paid,
                Math.Max(0m, x.TotalAmount - paid),
                x.Status.ToString(),
                reasonText,
                x.FiscalUuid ?? string.Empty);
        }).ToList();

        if (!string.IsNullOrWhiteSpace(cancellationMessage))
        {
            var msgTerm = cancellationMessage.Trim();
            items = items.Where(i => i.CancellationReason.Contains(msgTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return Result<CanceledInvoicesReportResultLegacyDto>.Success(
            new CanceledInvoicesReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalAmount),
                items));
    }

    public async Task<Result<InvoiceCancellationActionResultLegacyDto>> RefreshCanceledInvoiceSatStatusLegacyAsync(
        RefreshCanceledInvoiceSatStatusLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new RefreshCanceledInvoiceSatStatusLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<InvoiceCancellationActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.FreightInvoices
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.InvoiceId, ct);
        if (invoice == null)
            return Result<InvoiceCancellationActionResultLegacyDto>.Failure("Factura no encontrada.", "NOT_FOUND");

        var upper = request.SatStatus.Trim().ToUpperInvariant();
        invoice.Status = upper switch
        {
            "CANCELADO" or "CANCELLED" => FreightInvoiceStatus.Cancelled,
            "VIGENTE" or "STAMPED" => FreightInvoiceStatus.Stamped,
            _ => FreightInvoiceStatus.CancellationRequested
        };
        if (invoice.Status == FreightInvoiceStatus.Cancelled && !invoice.CancelledAtUtc.HasValue)
            invoice.CancelledAtUtc = DateTime.UtcNow;

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<InvoiceCancellationActionResultLegacyDto>.Success(
            new InvoiceCancellationActionResultLegacyDto(invoice.Id, invoice.Status.ToString(), "Estatus Actualizado."));
    }

    public async Task<Result<InvoiceCancellationActionResultLegacyDto>> SendInvoiceCancellationWithPaymentGuardLegacyAsync(
        SendInvoiceCancellationLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SendInvoiceCancellationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<InvoiceCancellationActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.FreightInvoices
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.InvoiceId, ct);
        if (invoice == null)
            return Result<InvoiceCancellationActionResultLegacyDto>.Failure("Factura no encontrada.", "NOT_FOUND");

        // Legacy guard (brwReporteFacturaCanceladas.aspx.cs L140-201): stp_ValidaCancelacionFactura
        var hasPayments = await (
            from p in _context.CustomerPaymentApplicationItemRecords.AsNoTracking()
            join a in _context.CustomerPaymentApplicationRecords.AsNoTracking() on p.AplicacionId equals a.Id
            where !a.IsDeleted && a.CompanyId == request.CompanyId && p.FacturaId == invoice.Id
            select p.Id
        ).AnyAsync(ct);

        if (hasPayments)
        {
            return Result<InvoiceCancellationActionResultLegacyDto>.Failure(
                "No es posible cancelar la factura por que ya tiene Pagos Realizados.",
                "HAS_PAYMENTS");
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var wasStamped = !string.IsNullOrWhiteSpace(invoice.FiscalUuid);

        invoice.Status = FreightInvoiceStatus.Cancelled;
        invoice.CancelledAtUtc = nowUtc;
        invoice.CancelledByUser = actor;
        invoice.CancellationReasonCode = FreightInvoiceCancellationReason.Motivo02_ErroresSinRelacion;
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);

        var msg = wasStamped ? "Cancelación de Timbrado SAT Realizado." : "Cancelación Realizada.";
        return Result<InvoiceCancellationActionResultLegacyDto>.Success(
            new InvoiceCancellationActionResultLegacyDto(invoice.Id, invoice.Status.ToString(), msg));
    }
}
